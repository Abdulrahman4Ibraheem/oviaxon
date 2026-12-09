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

        private readonly Func<CancellationToken, Task<GoogleCredential>> _credentialSupplier;
        private readonly string? _quotaProjectId;
        private readonly string? _universeDomain;
        private readonly string? _customEndpoint; // validated, normalized "host:port"
        private readonly FrozenSet<string>? _allowedLocations; // null = all allowed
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
            ArgumentOutOfRangeException.ThrowIfLessThan(settings.MaxRegionalClients, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(settings.MaxRegionalClients, MaxAllowedRegionalClients);

            _credentialSupplier = credentialSupplier;
            _quotaProjectId = settings.QuotaProjectId;
            _universeDomain = settings.UniverseDomain;
            if (settings.CustomEndpoint is not null)
            {
                if (!GoogleSecretsEndpoints.TryNormalizeCustomEndpoint(settings.CustomEndpoint, out _customEndpoint, out _, out var error))
                    throw new ArgumentException(error, nameof(settings));
            }
            _allowedLocations = settings.AllowedLocations is { Count: > 0 } a ? a.ToFrozenSet(StringComparer.Ordinal) : null;
            _customEndpoint = ValidateCustomEndpoint(settings); // fail-fast, once
            _maxClients = settings.MaxRegionalClients + 1; // +1 for the global endpoint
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

            locationId = GoogleSecretsEndpoints.NormalizeLocation(locationId); // "global" => null
            // With a custom endpoint the location does not change the target, so share one client.
            var key = _customEndpoint is null ? locationId ?? string.Empty : string.Empty;

            if (_clients.TryGetValue(key, out var entry) && entry.IsValueCreated && entry.Value.IsCompletedSuccessfully)
                return new ValueTask<SecretManagerServiceClient>(entry.Value.Result);

            if (locationId is not null)
            {
                if (!GoogleResourceNameValidators.IsValidLocationId(locationId))
                    throw new ArgumentException("Invalid location id.", nameof(locationId));
                if (_allowedLocations is not null && !_allowedLocations.Contains(locationId))
                    throw new ArgumentException("Location is not allowed by configuration.", nameof(locationId));
            }
            
            return GetClientSlowAsync(key, locationId, cancellationToken);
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
                return await entry.Value.WaitAsync(cancellationToken).ConfigureAwait(false);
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
                    // Regional endpoint: secretmanager.{location}.rep.{universe}
                    var domain = _universeDomain ?? "googleapis.com";
                    builder.Endpoint = $"secretmanager.{locationId}.rep.{domain}:443";
                }

                return await builder.BuildAsync(cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!lifetimeToken.IsCancellationRequested && cts.IsCancellationRequested)
            {
                throw new TimeoutException($"Creating the Secret Manager client timed out after {CreationTimeout}.");
            }
        }

        
        private static string? ValidateCustomEndpoint(GoogleSecretsClientManagerSettings settings)
        {
            if (settings.CustomEndpoint is null)
                return null;
            
            if (!settings.AllowCustomEndpoint)
                throw new InvalidOperationException("Custom endpoints are not allowed by configuration.");

            var raw = settings.CustomEndpoint;
            if (raw.Contains("://", StringComparison.Ordinal) ||
                !Uri.TryCreate("https://" + raw, UriKind.Absolute, out var uri) ||
                string.IsNullOrEmpty(uri.Host))
                throw new ArgumentException("Custom endpoint must be in 'host[:port]' form.", nameof(settings));

            var allowed = new HashSet<string>(settings.AllowedCustomHosts, StringComparer.OrdinalIgnoreCase);
            if (!allowed.Contains(uri.Host))
                throw new InvalidOperationException($"Custom endpoint host '{uri.Host}' is not in the allowed list.");

            return $"{uri.Host}:{uri.Port}";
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

            try
            {
                // Observe in-flight creations so none fault unobserved; never hang on a stuck one.
                await Task.WhenAll(pending.Select(static t => t.ContinueWith(
                        static _ => { }, TaskScheduler.Default)))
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



