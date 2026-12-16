
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal sealed class GoogleSecretCache : ISecretCache, IDisposable
    {
        public const string MeterName = "OVIAXON.Infrastructure.Cloud.Google.SecretCache";
        public const int MaxRefreshBackoffShift = 5; // ×32

        // ───────────────────────── الأنواع الداخلية ─────────────────────────

        /// <summary>
        /// حالة غير قابلة للتعديل: القيمة وأوقاتها معاً، فلا توجد حالة نصف منشورة.
        /// _refs يبدأ بـ 1 (ملكية الكاش أو المستعير الوحيد). يُصفَّر المخزن (في وضع Wipe) عند وصوله إلى 0.
        /// </summary>
        private sealed class Snapshot : ISecretLeaseOwner
        {
            private int _refs = 1;
            private readonly bool _wipe;

            public readonly byte[] Value;
            public readonly long FreshUntil;
            public readonly long StaleUntil;
            public readonly bool IsPrivate; // غير منشورة: يملكها المستعير الوحيد

            public Snapshot(byte[] value, long freshUntil, long staleUntil, bool wipe, bool isPrivate = false)
            {
                Value = value;
                FreshUntil = freshUntil;
                StaleUntil = staleUntil;
                _wipe = wipe;
                IsPrivate = isPrivate;
            }

            ReadOnlySpan<byte> ISecretLeaseOwner.Span => Value;

            public bool TryAcquire()
            {
                var r = Volatile.Read(ref _refs);
                while (r > 0)
                {
                    var seen = Interlocked.CompareExchange(ref _refs, r + 1, r);
                    if (seen == r)
                        return true;
                    r = seen;
                }
                return false; // أُخلي العنصر ولا مراجع: لا يجوز إحياؤه
            }

            public void Release()
            {
                if (Interlocked.Decrement(ref _refs) == 0 && _wipe)
                    CryptographicOperations.ZeroMemory(Value);
            }

            /// <summary>يُنادى مرة واحدة بالضبط لكل Snapshot منشورة (يضمنه Exchange على Entry.Current).</summary>
            public void Retire() => Release();
        }

        private sealed class Entry
        {
            public Snapshot? Current;                         // Volatile / Interlocked
            public TaskCompletionSource<Snapshot>? Loading;   // Interlocked
            public int Refreshing;                            // 0/1
            public int Removed;                               // 0/1
            public int RefreshFailures;                       // لحساب backoff المتزايد
            public long NextRefreshAt;                        // backoff للتحديث الخلفي
            public long FailUntil;                            // negative cache
            public Exception? LastError;
        }

        /// <summary>عدّاد موزّع على الأنوية لتفادي تنازع سطر الذاكرة.</summary>
        private sealed class StripedCounter
        {
            private const int Stride = 8; // 8 × long = 64 بايت
            private readonly long[] _cells;
            private readonly uint _stripes = (uint)Environment.ProcessorCount;

            public StripedCounter() => _cells = new long[((int)_stripes + 1) * Stride];

            public void Increment()
                => Interlocked.Increment(
                    ref _cells[(int)((uint)Thread.GetCurrentProcessorId() % _stripes) * Stride + Stride]);

            public long Sum()
            {
                long sum = 0;
                for (var i = Stride; i < _cells.Length; i += Stride)
                    sum += Volatile.Read(ref _cells[i]);
                return sum;
            }
        }

        // ───────────────────────── الحقول ─────────────────────────

        private readonly GoogleSecretsClientManager _inner;
        private readonly long _freshMs;
        private readonly long _staleMs;
        private readonly long _refreshBackoffMs;
        private readonly long _failureMs;
        private readonly double _jitter;
        private readonly TimeSpan _loadTimeout;
        private readonly TimeSpan _sweepEvery;
        private readonly int _maxEntries;
        private readonly int _warmParallelism;
        private readonly bool _wipe;
        private readonly bool _trackHot;

        private readonly ConcurrentDictionary<SecretId, Entry> _map = new();
        private readonly CancellationTokenSource _lifetime = new();
        private readonly CancellationToken _lifetimeToken;
        private readonly Meter _meter;

        private readonly StripedCounter _hits = new(), _staleHits = new(), _misses = new(),
            _loads = new(), _loadFailures = new(), _refreshes = new(),
            _refreshFailures = new(), _evictions = new(), _bypasses = new();

        private int _count;
        private int _disposed;

        public GoogleSecretCache(
            GoogleSecretsClientManager inner,
            GoogleSecretCacheOptions options,
            IMeterFactory? meterFactory = null)
        {
            ArgumentNullException.ThrowIfNull(inner);
            ArgumentNullException.ThrowIfNull(options);
            options.Validate();

            _inner = inner;
            _freshMs = (long)options.FreshFor.TotalMilliseconds;
            _staleMs = (long)(options.FreshFor + options.StaleFor).TotalMilliseconds;
            _refreshBackoffMs = (long)options.RefreshBackoff.TotalMilliseconds;
            _failureMs = (long)options.FailureBackoff.TotalMilliseconds;
            _jitter = options.JitterRatio;
            _loadTimeout = options.LoadTimeout;
            _sweepEvery = options.SweepInterval;
            _maxEntries = options.MaxEntries;
            _warmParallelism = options.WarmUpParallelism;
            _wipe = options.WipeOnEvict;
            _trackHot = options.TrackHotPathStatistics;
            _lifetimeToken = _lifetime.Token;

            _meter = meterFactory?.Create(new MeterOptions(MeterName)) ?? new Meter(MeterName);
            _meter.CreateObservableCounter("oviaxon.secrets.cache.hits",
                () => _hits.Sum() + _staleHits.Sum(), description: "Reads served from memory.");
            _meter.CreateObservableCounter("oviaxon.secrets.cache.misses",
                () => _misses.Sum(), description: "Reads that needed a load.");
            _meter.CreateObservableCounter("oviaxon.secrets.cache.loads",
                () => _loads.Sum(), description: "Loads started against the provider.");
            _meter.CreateObservableCounter("oviaxon.secrets.cache.load_failures",
                () => _loadFailures.Sum(), description: "Failed loads.");
            _meter.CreateObservableCounter("oviaxon.secrets.cache.evictions",
                () => _evictions.Sum(), description: "Entries removed from the cache.");
            _meter.CreateObservableGauge("oviaxon.secrets.cache.entries",
                () => Volatile.Read(ref _count), description: "Entries currently cached.");

            _ = SweepLoopAsync(_lifetimeToken);
        }

        // ───────────────────────── المسار الساخن ─────────────────────────

        /// <summary>null = يلزم تحميل. بلا ألوكيشن ولا lock ولا await.</summary>
        private Snapshot? TryGetUsable(SecretId id)
        {
            if (_map.TryGetValue(id, out var e) && Volatile.Read(ref e.Current) is { } s)
            {
                var now = Environment.TickCount64;
                if (now < s.FreshUntil)
                {
                    if (_trackHot)
                        _hits.Increment();
                    return s;
                }

                if (now < s.StaleUntil)
                {
                    if (_trackHot)
                        _staleHits.Increment();

                    if (now >= Volatile.Read(ref e.NextRefreshAt)
                        && Interlocked.CompareExchange(ref e.Refreshing, 1, 0) == 0)
                        _ = RefreshCoreAsync(id, e);

                    return s;
                }
            }
            return null;
        }

        public bool TryGet(SecretId secretId, out ReadOnlyMemory<byte> value)
        {
            var s = TryGetUsable(secretId);
            if (s is null)
            {
                value = default;
                return false;
            }

            if (!_wipe)
            {
                value = s.Value;
                return true;
            }

            if (s.TryAcquire())
            {
                try { value = s.Value.AsSpan().ToArray(); return true; }
                finally { s.Release(); }
            }

            value = default;
            return false;
        }

        public ValueTask<ReadOnlyMemory<byte>> GetAsync(SecretId secretId, CancellationToken cancellationToken = default)
        {
            if (_wipe)
                return GetCopyAsync(secretId, cancellationToken);

            var s = TryGetUsable(secretId);
            if (s is not null)
                return new ValueTask<ReadOnlyMemory<byte>>(new ReadOnlyMemory<byte>(s.Value));

            return GetSharedAsync(secretId, cancellationToken);
        }

        private async ValueTask<ReadOnlyMemory<byte>> GetSharedAsync(SecretId id, CancellationToken ct)
            => (await GetSnapshotAsync(id, force: false, ct).ConfigureAwait(false)).Value;

        private async ValueTask<ReadOnlyMemory<byte>> GetCopyAsync(SecretId id, CancellationToken ct)
        {
            using var lease = await LeaseAsync(id, ct).ConfigureAwait(false);
            return lease.Span.ToArray();
        }

        public ValueTask<SecretCacheLease> LeaseAsync(SecretId secretId, CancellationToken cancellationToken = default)
        {
            var s = TryGetUsable(secretId);
            if (s is not null && s.TryAcquire())
                return new ValueTask<SecretCacheLease>(new SecretCacheLease(s));

            return LeaseSlowAsync(secretId, cancellationToken);
        }

        private async ValueTask<SecretCacheLease> LeaseSlowAsync(SecretId id, CancellationToken ct)
        {
            for (var attempt = 0; attempt < 3; attempt++)
            {
                var s = await GetSnapshotAsync(id, force: false, ct).ConfigureAwait(false);
                if (s.IsPrivate || s.TryAcquire())
                    return new SecretCacheLease(s);
                // أُخلي بين التحميل والاستعارة (invalidate متزامن): أعد المحاولة
            }

            // لا حلقة لا نهائية: نسخة خاصة غير منشورة يملكها المستعير وحده
            return new SecretCacheLease(await LoadUnpublishedAsync(id, ct).ConfigureAwait(false));
        }

        // ───────────────────────── المسار البارد ─────────────────────────

        private async ValueTask<Snapshot> GetSnapshotAsync(SecretId id, bool force, CancellationToken ct)
        {
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
            ct.ThrowIfCancellationRequested();

            if (!force)
                _misses.Increment();

            // تحقق وتوحيد الصيغة قبل إنشاء أي Entry: يمنع التلويث وتكرار المفتاح لسر واحد
            if (!_inner.Canonicalize(id).Equals(id))
                throw new ArgumentException(
                    "Use the canonical full resource name (projects/{p}[/locations/{l}]/secrets/{s}).", nameof(id));

            if (!TryGetOrCreate(id, out var e))
            {
                _bypasses.Increment(); // الكاش ممتلئ: نتجاوزه (بلا single-flight لهذا المفتاح)
                return await LoadUnpublishedAsync(id, ct).ConfigureAwait(false);
            }

            if (!force)
            {
                var failUntil = Volatile.Read(ref e.FailUntil);
                if (failUntil != 0
                    && Environment.TickCount64 < failUntil
                    && Volatile.Read(ref e.LastError) is { } err)
                    ExceptionDispatchInfo.Throw(err); // negative cache: لا نزعج Google
            }

            var tcs = new TaskCompletionSource<Snapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
            var existing = Interlocked.CompareExchange(ref e.Loading, tcs, null);

            if (existing is not null)
            {
                tcs = existing; // تابع: ننتظر القائد
            }
            else if (!force
                     && Volatile.Read(ref e.Current) is { } c
                     && Environment.TickCount64 < c.FreshUntil)
            {
                // القائد السابق أنهى للتو: لا داعي لتحميل ثانٍ
                Volatile.Write(ref e.Loading, null);
                tcs.TrySetResult(c);
            }
            else
            {
                _ = RunLoadAsync(id, e, tcs); // نحن القائد
            }

            // WaitAsync: إلغاء هذا المستدعي لا يُلغي التحميل المشترك
            return await tcs.Task.WaitAsync(ct).ConfigureAwait(false);
        }

        private bool TryGetOrCreate(SecretId id, out Entry e)
        {
            while (true)
            {
                if (_map.TryGetValue(id, out e!))
                    return true;

                if (Volatile.Read(ref _count) >= _maxEntries)
                    return false;

                var created = new Entry();
                if (_map.TryAdd(id, created))
                {
                    Interlocked.Increment(ref _count);
                    e = created;
                    return true;
                }
                // سباق مع إضافة/إزالة متزامنة: أعد المحاولة
            }
        }

        private async Task RunLoadAsync(SecretId id, Entry e, TaskCompletionSource<Snapshot> tcs)
        {
            try
            {
                _loads.Increment();
                var bytes = await FetchAsync(id).ConfigureAwait(false);
                var snap = Publish(e, bytes);
                Volatile.Write(ref e.Loading, null); // قبل إعلام المنتظرين
                tcs.TrySetResult(snap);
            }
            catch (Exception ex)
            {
                _loadFailures.Increment();

                if (_failureMs > 0 && !_lifetimeToken.IsCancellationRequested)
                {
                    Volatile.Write(ref e.LastError, ex);
                    Volatile.Write(ref e.FailUntil, Environment.TickCount64 + _failureMs);
                }
                else if (Volatile.Read(ref e.Current) is null)
                {
                    Remove(id, e);
                }

                Volatile.Write(ref e.Loading, null);
                tcs.TrySetException(ex);
                _ = tcs.Task.Exception; // يُعلَّم ملاحَظاً حتى لو ألغى كل المنتظرين
            }
        }

        private async Task RefreshCoreAsync(SecretId id, Entry e)
        {
            try
            {
                _refreshes.Increment();
                Publish(e, await FetchAsync(id).ConfigureAwait(false));
                Volatile.Write(ref e.RefreshFailures, 0);
            }
            catch
            {
                _refreshFailures.Increment();

                // نبقي القيمة القديمة حتى StaleUntil، وbackoff يتضاعف مع كل فشل متتالٍ
                var n = Math.Min(Interlocked.Increment(ref e.RefreshFailures), MaxRefreshBackoffShift + 1);
                Volatile.Write(ref e.NextRefreshAt,
                    Environment.TickCount64 + (_refreshBackoffMs << (n - 1)));
            }
            finally
            {
                Volatile.Write(ref e.Refreshing, 0);
            }
        }

        private async ValueTask<Snapshot> LoadUnpublishedAsync(SecretId id, CancellationToken ct)
        {
            var bytes = await FetchAsync(id, ct).ConfigureAwait(false);
            return new Snapshot(bytes, 0, 0, _wipe, isPrivate: true);
        }

        /// <summary>
        /// يقرأ عبر مسار الـ Lease في الـ Manager (مخزن مُعار يُمسح)، وينسخ مرة واحدة بالحجم الدقيق.
        /// </summary>
        private async Task<byte[]> FetchAsync(SecretId id, CancellationToken callerToken = default)
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(_lifetimeToken, callerToken);
            cts.CancelAfter(_loadTimeout);

            try
            {
                using var lease = await _inner.GetSecretValueLeaseAsync(id, null, cts.Token).ConfigureAwait(false);
                return lease.Span.ToArray();
            }
            catch (OperationCanceledException)
                when (!_lifetimeToken.IsCancellationRequested && !callerToken.IsCancellationRequested)
            {
                throw new TimeoutException($"Loading the secret timed out after {_loadTimeout}.");
            }
        }

        private Snapshot Publish(Entry e, byte[] bytes)
        {
            var now = Environment.TickCount64;
            var fresh = _freshMs;
            if (_jitter > 0d)
                fresh -= (long)(fresh * _jitter * Random.Shared.NextDouble());

            var snap = new Snapshot(bytes, now + fresh, now + Math.Max(_staleMs, fresh), _wipe);

            // كتابة مرجع واحد: لا حالة نصف منشورة، والقديم يُسحَب مرة واحدة بالضبط
            Interlocked.Exchange(ref e.Current, snap)?.Retire();
            Volatile.Write(ref e.FailUntil, 0);
            Volatile.Write(ref e.LastError, null);

            // أُزيل العنصر أثناء التحميل (invalidate/sweep): لا نترك نسخة يتيمة غير ممسوحة
            if (Volatile.Read(ref e.Removed) != 0)
                Interlocked.Exchange(ref e.Current, null)?.Retire();

            return snap;
        }

        // ───────────────────────── التحميل المسبق والإجباري ─────────────────────────

        /// <summary>يحمّل ثم يتخلص من أي نسخة خاصة (كاش ممتلئ) فوراً: لا مالك لها.</summary>
        private async ValueTask EnsureLoadedAsync(SecretId id, bool force, CancellationToken ct)
        {
            var s = await GetSnapshotAsync(id, force, ct).ConfigureAwait(false);
            if (s.IsPrivate)
                s.Release();
        }

        public ValueTask RefreshAsync(SecretId secretId, CancellationToken cancellationToken = default)
            => EnsureLoadedAsync(secretId, force: true, cancellationToken);

        public ValueTask WarmUpAsync(IEnumerable<SecretId> secretIds, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(secretIds);

            return new ValueTask(Parallel.ForEachAsync(
                secretIds,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = _warmParallelism,
                    CancellationToken = cancellationToken
                },
                async (id, token) =>
                {
                    if (_map.TryGetValue(id, out var en) && Volatile.Read(ref en.Current) is not null)
                        return; // موجود: لا miss وهمي

                    await EnsureLoadedAsync(id, force: false, token).ConfigureAwait(false);
                }));
        }

        // ───────────────────────── الإخلاء والإغلاق ─────────────────────────

        private void Remove(SecretId id, Entry e)
        {
            if (!_map.TryRemove(new KeyValuePair<SecretId, Entry>(id, e)))
                return;

            Interlocked.Decrement(ref _count);
            _evictions.Increment();
            Volatile.Write(ref e.Removed, 1);                // قبل Exchange: يرتبط بفحص Publish
            Volatile.Write(ref e.LastError, null);
            Interlocked.Exchange(ref e.Current, null)?.Retire();
        }

        public bool Invalidate(SecretId secretId)
        {
            if (_map.TryGetValue(secretId, out var e))
            {
                Remove(secretId, e);
                return true;
            }

            // صيغة مختصرة؟ حوّلها إلى الكاملة وجرّب مرة ثانية
            SecretId canonical;
            try { canonical = _inner.Canonicalize(secretId); }
            catch (ArgumentException) { return false; }

            if (canonical.Equals(secretId) || !_map.TryGetValue(canonical, out e))
                return false;

            Remove(canonical, e);
            return true;
        }

        public void Clear()
        {
            foreach (var (id, e) in _map)
                Remove(id, e);
        }

        private async Task SweepLoopAsync(CancellationToken token)
        {
            using var timer = new PeriodicTimer(_sweepEvery);
            try
            {
                while (await timer.WaitForNextTickAsync(token).ConfigureAwait(false))
                {
                    try { SweepOnce(); }
                    catch (Exception) when (!token.IsCancellationRequested)
                    {
                        // خطأ عابر لا يوقف المنظّف
                    }
                }
            }
            catch (OperationCanceledException) { }
        }

        private void SweepOnce()
        {
            var now = Environment.TickCount64;
            foreach (var (id, e) in _map)
            {
                if (Volatile.Read(ref e.Loading) is not null || Volatile.Read(ref e.Refreshing) != 0)
                    continue;

                var s = Volatile.Read(ref e.Current);
                if (s is not null)
                {
                    if (now >= s.StaleUntil)
                        Remove(id, e); // يُحرَّر المرجع (ويُصفَّر في وضع Wipe) بعد انتهاء الصلاحية
                }
                else
                {
                    // لا قيمة: لا نلمس Entry أُنشئ للتو (FailUntil == 0)؛ فقط الفاشل المنتهي
                    var f = Volatile.Read(ref e.FailUntil);
                    if (f != 0 && now >= f)
                        Remove(id, e);
                }
            }
        }

        public SecretCacheStatistics GetStatistics() => new(
            _hits.Sum(), _staleHits.Sum(), _misses.Sum(), _loads.Sum(), _loadFailures.Sum(),
            _refreshes.Sum(), _refreshFailures.Sum(), _evictions.Sum(), _bypasses.Sum(),
            Volatile.Read(ref _count));

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return;

            _lifetime.Cancel();   // يوقف الـ sweep والتحميلات الجارية
            Clear();
            _lifetime.Dispose();  // آمن: أُلغي أولاً، والـ Token المحفوظ ما زال صالحاً للقراءة
            _meter.Dispose();
        }

    }
    
}


