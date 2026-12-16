// ==================================================
// FILE: GoogleSecretsOptionsAndClientProvider.cs
// - GoogleSecretsClientManagerOptions (+ validator)
// - IGoogleSecretManagerClientFactory / GoogleSecretsClientManagerPool
//     * one SecretManagerServiceClient per endpoint (global + each regional endpoint)
//     * lock-free fast path (ConcurrentDictionary), lock only when a NEW endpoint is added
//     * creation is shared (Lazy<Task>) so concurrent callers never build duplicate clients/credentials
//     * a failed creation is evicted so the next call retries; caller cancellation never poisons the cache
// ==================================================

namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal sealed class GoogleSecretsClientManagerPool : IGoogleSecretManagerClientFactory
    {

        private const int MaxAllowedRegionalClients = 1024;
        private static readonly TimeSpan CreationTimeout = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan DisposeDrainTimeout = TimeSpan.FromSeconds(5);

        private SecretManagerServiceClient? _globalClient; // hot path: no lock, no allocation
        private readonly Func<CancellationToken, Task<GoogleCredential>> _credentialSupplier;
        private readonly string? _quotaProjectId;
        private readonly string? _universeDomain;
        private readonly string? _customEndpoint; // validated, normalized "host:port"
        private readonly FrozenSet<string> _allowedLocations;
        private readonly int _maxClients;

        private readonly ConcurrentDictionary<string, Lazy<Task<SecretManagerServiceClient>>> _clients =
            new(StringComparer.Ordinal);

        private readonly object _addLock = new();
        private readonly CancellationTokenSource _lifetime = new();
        private int _disposed;

        public GoogleSecretsClientManagerPool(
            Func<CancellationToken, Task<GoogleCredential>> credentialSupplier,
            GoogleSecretsClientManagerSettings settings)
        {

            ArgumentNullException.ThrowIfNull(credentialSupplier);
            ArgumentNullException.ThrowIfNull(settings);
            settings.ValidateEnabled();                        // مصدر الحقيقة الوحيد

            _credentialSupplier = credentialSupplier;
            _quotaProjectId = settings.QuotaProjectId;
            _universeDomain = settings.UniverseDomain;
            if (settings.CustomEndpoint is not null)
                GoogleSecretsEndpoints.TryNormalizeCustomEndpoint(
                    settings.CustomEndpoint, out _customEndpoint, out _, out _);   // تم التحقق مسبقاً
            _allowedLocations = settings.AllowedLocations.ToFrozenSet(StringComparer.Ordinal); // fail-closed
            _maxClients = settings.MaxRegionalClients + 1;

        }


        /// <summary>
        /// Returns a cached client for the given location (null = global endpoint).
        /// The hot path is synchronous and allocation-free.
        /// </summary>
        public ValueTask<SecretManagerServiceClient> GetClientAsync(
            string? locationId,
            CancellationToken cancellationToken)
        {
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

            locationId = GoogleSecretsEndpoints.NormalizeLocation(locationId);

            if (locationId is not null)
            {
                // الفحص لا يعتمد على حالة الكاش (عضوية مجموعة مجمّدة = صالح + مسموح)
                if (!_allowedLocations.Contains(locationId))
                    throw new ArgumentException("Location is not allowed by configuration.", nameof(locationId));
                if (_customEndpoint is not null)
                    locationId = null;                         // عميل واحد مشترك
            }

            if (locationId is null)
            {
                // مسار ساخن: قراءة حقل واحد، بدون hash ولا Lazy ولا Task
                if (Volatile.Read(ref _globalClient) is { } g)
                    return new ValueTask<SecretManagerServiceClient>(g);
                return GetClientSlowAsync(string.Empty, null, cancellationToken);
            }

            if (_clients.TryGetValue(locationId, out var entry) && entry.IsValueCreated && entry.Value.IsCompletedSuccessfully)
                return new ValueTask<SecretManagerServiceClient>(entry.Value.Result);

            return GetClientSlowAsync(locationId, locationId, cancellationToken);
        }



        private async ValueTask<SecretManagerServiceClient> GetClientSlowAsync(
            string key,
            string? locationId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var entry = GetOrAddEntry(key, locationId);

            try
            {
                // WaitAsync lets THIS caller cancel without cancelling the shared creation.
                var client = await entry.Value.WaitAsync(cancellationToken).ConfigureAwait(false);
                if (key.Length == 0)
                    Volatile.Write(ref _globalClient, client);
                return client;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw; // caller gave up; keep the shared creation
            }
            catch (OperationCanceledException) when (Volatile.Read(ref _disposed) != 0)
            {
                throw new ObjectDisposedException(nameof(GoogleSecretsClientManagerPool));
            }
            catch
            {
                // Creation failed (or timed out): evict exactly this entry so the next call retries.
                _clients.TryRemove(new KeyValuePair<string, Lazy<Task<SecretManagerServiceClient>>>(key, entry));
                throw;
            }
        }


        private Lazy<Task<SecretManagerServiceClient>> GetOrAddEntry(
            string key,
            string? locationId)
        {
            if (_clients.TryGetValue(key, out var existing))
                return existing;

            lock (_addLock)
            {
                ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

                if (_clients.TryGetValue(key, out existing))
                    return existing;

                if (_clients.Count >= _maxClients)
                    throw new InvalidOperationException("Too many distinct Secret Manager endpoints requested.");

                var lifetimeToken = _lifetime.Token; // captured while disposal is excluded
                var created = new Lazy<Task<SecretManagerServiceClient>>(
                    () => CreateClientAsync(locationId, lifetimeToken),
                    LazyThreadSafetyMode.ExecutionAndPublication);

                _clients[key] = created;
                return created;

            }

        }


        private async Task<SecretManagerServiceClient> CreateClientAsync(
            string? locationId,
            CancellationToken lifetimeToken)
        {
            lifetimeToken.ThrowIfCancellationRequested();

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(lifetimeToken);
            cts.CancelAfter(CreationTimeout);

            try
            {
                var credential = await _credentialSupplier(cts.Token).ConfigureAwait(false);

                var builder = new SecretManagerServiceClientBuilder { Credential = credential };

                if (_quotaProjectId is not null)
                    builder.QuotaProject = _quotaProjectId;

                if (_universeDomain is not null)
                    builder.UniverseDomain = _universeDomain;

                if (_customEndpoint is not null)
                {
                    builder.Endpoint = _customEndpoint;
                }
                else if (locationId is not null)
                {
                    builder.Endpoint = GoogleSecretsEndpoints.BuildRegionalEndpoint(locationId, _universeDomain);
                }


                return await builder.BuildAsync(cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!lifetimeToken.IsCancellationRequested && cts.IsCancellationRequested)
            {
                throw new TimeoutException($"Creating the Secret Manager client timed out after {CreationTimeout}.");
            }
        }

        
        /// <remarks>
        /// Does NOT call SecretManagerServiceClient.ShutdownDefaultChannelsAsync(): those channels are
        /// process-wide and may be shared with unrelated code.
        /// </remarks>

        public async ValueTask DisposeAsync()
        {

            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return;

            Task[] pending;
            lock (_addLock) // after this, no new entries can be added
            {
                pending = _clients.Values
                    .Where(l => l.IsValueCreated)
                    .Select(l => (Task)l.Value)
                    .ToArray();
                _clients.Clear();
            }

            _lifetime.Cancel();

            Volatile.Write(ref _globalClient, null);

            try
            {
                // Observe in-flight creations so none fault unobserved; never hang on a stuck one.
                await Task.WhenAll(pending.Select(static t => t.ContinueWith(
                    static x =>
                    {
                        _ = x.Exception;
                    },
                    CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default)))
                    .WaitAsync(DisposeDrainTimeout).ConfigureAwait(false);

                
                _lifetime.Dispose();
            }
            catch (TimeoutException)
            {
                // A creation ignored cancellation; abandon it (the CTS holds no unmanaged resources here).
            }


        }

    }

}



