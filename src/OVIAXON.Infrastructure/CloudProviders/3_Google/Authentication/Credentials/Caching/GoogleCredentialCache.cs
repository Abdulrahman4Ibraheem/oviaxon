
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed class GoogleCredentialCache : IGoogleCredentialCache
    {
        
        private readonly ConcurrentDictionary<string, CacheEntry> _entryCache = new(StringComparer.Ordinal);
        private readonly IOptionsMonitor<GoogleCredentialCacheOptions> _optionsMonitor;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<GoogleCredentialCache> _logger;
        private readonly Timer _cleanupTimer;
        private int _entryCount;
        private int _disposed;

        public GoogleCredentialCache(
            IOptionsMonitor<GoogleCredentialCacheOptions> optionsMonitor,
            TimeProvider timeProvider,
            ILogger<GoogleCredentialCache> logger)
        {
            ArgumentNullException.ThrowIfNull(optionsMonitor);
            ArgumentNullException.ThrowIfNull(timeProvider);
            ArgumentNullException.ThrowIfNull(logger);

            _optionsMonitor = optionsMonitor;
            _timeProvider = timeProvider;
            _logger = logger;

            var opts = _optionsMonitor.CurrentValue;
            if (opts.CleanupInterval <= TimeSpan.Zero)
                throw new InvalidOperationException("CleanupInterval must be positive.");
            if (opts.MaxEntries <= 0)
                throw new InvalidOperationException("MaxEntries must be positive.");

            _cleanupTimer = new Timer(
                callback: static state => ((GoogleCredentialCache)state!).RunCleanup(),
                state: this,
                dueTime: opts.CleanupInterval,
                period: opts.CleanupInterval);
        }


        public async Task<GoogleCredential> GetOrCreateAsync(
            string cacheKey,
            Func<CancellationToken, Task<GoogleCredential>> factory,
            CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(cacheKey);
            ArgumentNullException.ThrowIfNull(factory);
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
            cancellationToken.ThrowIfCancellationRequested();

            var opts = _optionsMonitor.CurrentValue;
            var count = Volatile.Read(ref _entryCount);

            if (count >= opts.MaxEntries)
            {
                EvictOldest(count - opts.MaxEntries + 1);
            }

            // Fast path: hit → no allocation.
            if (!_entryCache.TryGetValue(cacheKey, out var entry))
            {
                var newEntry = new CacheEntry(
                    cacheKey: cacheKey,
                    owner: this,
                    factory: factory,
                    createdAt: _timeProvider.GetUtcNow());

                entry = _entryCache.GetOrAdd(cacheKey, newEntry);

                if (ReferenceEquals(entry, newEntry))
                {
                    Interlocked.Increment(ref _entryCount);
                }
            }

            entry.Touch(_timeProvider.GetUtcNow());

            var sharedTask = entry.Lazy.Value;

            // WaitAsync honors caller cancellation WITHOUT poisoning the shared task.
            // If the caller cancels, only the wait is aborted — the shared task continues.
            return await sharedTask.WaitAsync(cancellationToken).ConfigureAwait(false);
        }


        /// <summary>
        /// Shared factory. Uses CancellationToken.None internally — one caller's
        /// cancellation must NEVER poison the cached task for others.
        /// </summary>
        private async Task<GoogleCredential> CreateSharedAsync(
            CacheEntry self,
            Func<CancellationToken, Task<GoogleCredential>> factory)
        {
            try
            {
                var credential = await factory(CancellationToken.None).ConfigureAwait(false);
                GoogleCredentialCacheLog.Created(_logger, self.CacheKey);
                return credential;
            }
            catch
            {
                // Atomic removal: only remove if the dictionary still maps
                // CacheKey → this exact instance. Prevents deleting a successful
                // replacement entry created by a concurrent caller.
                // حذف ذري: فقط إن كان الـ entry الحالي هو نفسه الفاشل.
                if (_entryCache.TryRemove(new KeyValuePair<string, CacheEntry>(self.CacheKey, self)))
                {
                    Interlocked.Decrement(ref _entryCount);
                }
                GoogleCredentialCacheLog.CreationFailed(_logger, self.CacheKey);
                throw;
            }
        }

        private void RunCleanup()
        {
            if (Volatile.Read(ref _disposed) != 0)
                return;

            try
            {
                var opts = _optionsMonitor.CurrentValue;
                var now = _timeProvider.GetUtcNow();
                var idle = opts.IdleExpiration;
                var max = opts.AbsoluteExpiration;
                var evicted = 0;

                foreach (var (key, entry) in _entryCache)
                {
                    var reason = ClassifyEviction(entry, now, idle, max);
                    if (reason is null) 
                        continue;

                    if (_entryCache.TryRemove(key, out _))
                    {
                        Interlocked.Decrement(ref _entryCount);
                        evicted++;
                        GoogleCredentialCacheLog.Evicted(_logger, key, reason);
                    }
                }

                if (evicted > 0)
                    GoogleCredentialCacheLog.CleanupCompleted(_logger, evicted, _entryCache.Count);
            }
            catch (Exception ex)
            {
                GoogleCredentialCacheLog.CleanupFailed(_logger, ex);
            }
        }

        private static string? ClassifyEviction(
            CacheEntry entry, DateTimeOffset now, TimeSpan? idle, TimeSpan? max)
        {
            if (entry.Lazy.IsValueCreated && entry.Lazy.Value.IsFaulted)
                return "faulted";
            if (max is TimeSpan abs && (now - entry.CreatedUtc) > abs)
                return "expired";
            if (idle is TimeSpan idl && (now - entry.LastAccessedUtc) > idl)
                return "idle";
            return null;
        }

        private void EvictOldest(int count)
        {
            if (count <= 0)
                return;

            var victims = _entryCache
                .OrderBy(static kvp => kvp.Value.LastAccessedUtc)
                .Take(count)
                .Select(static kvp => kvp.Key)
                .ToArray();

            foreach (var key in victims)
            {
                if (_entryCache.TryRemove(key, out _))
                {
                    Interlocked.Decrement(ref _entryCount);
                    GoogleCredentialCacheLog.Evicted(_logger, key, "capacity");
                }
            }
        }

        public void Invalidate(string cacheKey)
        {
            if (string.IsNullOrEmpty(cacheKey))
                return;
            if (_entryCache.TryRemove(cacheKey, out _))
            {
                Interlocked.Decrement(ref _entryCount);
                GoogleCredentialCacheLog.Evicted(_logger, cacheKey, "explicit");
            }
        }

        public void InvalidateAll()
        {
            _entryCache.Clear();
            Interlocked.Exchange(ref _entryCount, 0);
            GoogleCredentialCacheLog.CleanupCompleted(_logger, 0, 0);
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return;

            // Wait for in-flight cleanup before tearing down.
            using var waitHandle = new ManualResetEvent(false);
            if (_cleanupTimer.Dispose(waitHandle))
                waitHandle.WaitOne(TimeSpan.FromSeconds(5));

            _entryCache.Clear();
            Interlocked.Exchange(ref _entryCount, 0);
        }

        private sealed class CacheEntry
        {
            private long _lastAccessedTicks;

            public CacheEntry(
                string cacheKey,
                GoogleCredentialCache owner,
                Func<CancellationToken, Task<GoogleCredential>> factory,
                DateTimeOffset createdAt)
            {
                CacheKey = cacheKey;
                CreatedUtc = createdAt;
                _lastAccessedTicks = createdAt.UtcTicks;

                Lazy = new Lazy<Task<GoogleCredential>>(
                    () => owner.CreateSharedAsync(this, factory),
                    LazyThreadSafetyMode.ExecutionAndPublication);
            }

            public string CacheKey { get; }
            public Lazy<Task<GoogleCredential>> Lazy { get; }
            public DateTimeOffset CreatedUtc { get; }

            public DateTimeOffset LastAccessedUtc =>
                new(Interlocked.Read(ref _lastAccessedTicks), TimeSpan.Zero);

            public void Touch(DateTimeOffset now) =>
                Interlocked.Exchange(ref _lastAccessedTicks, now.UtcTicks);
        }

    }


}
