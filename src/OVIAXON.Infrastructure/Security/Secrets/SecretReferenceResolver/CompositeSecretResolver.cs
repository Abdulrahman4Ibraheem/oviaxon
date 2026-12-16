using Amazon.Auth.AccessControlPolicy;
using System.Buffers.Text;

namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// Composite enterprise secret resolver. Each provider is injected independently,
    /// so it stays testable and decoupled from the credential factory.
    ///
    /// Design notes:
    ///  - Scheme policy (enabled/disabled) is evaluated case-insensitively and
    ///    *before* provider lookup, so configuration is never leaked or bypassed.
    ///  - Single-flight per cache key uses a fixed set of striped locks: no per-key
    ///    allocation, no memory growth, no lock-removal races.
    ///  - Cache keys are SHA-256 hashes of an unambiguous, length-prefixed canonical
    ///    form of the reference, so parameter values (which could hold credentials)
    ///    never sit in cache keys and key collisions are not possible by construction.
    ///  - Cached entries always have an absolute expiry, so rotated secrets are
    ///    eventually picked up. Missing secrets (null) are intentionally not cached.
    /// </summary>
    

    internal sealed partial class CompositeSecretResolver : ISecretResolver, ISecretCacheInvalidator, IDisposable
    {
        /// <summary>Keyed-DI name of the dedicated, size-limited cache used only by this resolver.</summary>
        public const string CacheServiceKey = "secrets-cache";

        // انقل هذه القيمة إلى SecretResolverOptions إن أردت جعلها قابلة للضبط.
        private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(30);

        private const int StackAllocThreshold = 1024;

        // Single-flight: one in-progress load per cache key. No semaphores => nothing to dispose.
        private readonly ConcurrentDictionary<string, Task<string?>> _inflight = new(StringComparer.Ordinal);

        // Cancelled on Dispose so that waiting callers are released instead of hanging.
        // A CTS without timers/wait-handles holds no unmanaged resources, so it is intentionally not disposed
        // (CTS.Dispose, like SemaphoreSlim.Dispose, must not race with other operations).
        private readonly CancellationTokenSource _shutdown = new();


        private readonly Dictionary<string, ISecretReferenceProvider> _providers;
        private readonly SecretResolverOptions _options;
        private readonly IMemoryCache _cache;
        private readonly ILogger<CompositeSecretResolver> _logger;
        private readonly MemoryCacheEntryOptions? _cacheEntryOptions;
        private int _disposed;

        public CompositeSecretResolver(
            IEnumerable<ISecretReferenceProvider> providers,
            IOptions<SecretResolverOptions> options,
            [FromKeyedServices(CacheServiceKey)] IMemoryCache cache,
            ILogger<CompositeSecretResolver> logger)
        {
            ArgumentNullException.ThrowIfNull(providers);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(cache);
            ArgumentNullException.ThrowIfNull(logger);

            _options = options.Value;
            _options.Validate();
            _cache = cache;
            _logger = logger;
            _cacheEntryOptions = _options.EnableCache ? BuildCacheEntryOptions(_options) : null;

            var dictionary = new Dictionary<string, ISecretReferenceProvider>(StringComparer.OrdinalIgnoreCase);

            foreach (var provider in providers)
            {
                ArgumentNullException.ThrowIfNull(provider);
                ArgumentException.ThrowIfNullOrWhiteSpace(provider.Scheme);

                if (!dictionary.TryAdd(provider.Scheme, provider))
                    throw new InvalidOperationException(
                        $"Multiple secret providers were registered for scheme '{provider.Scheme}'.");
            }

            _providers = dictionary;
        }

        // ───────────────────────── public API ─────────────────────────

        public async ValueTask<string> ResolveRequiredAsync(
            string reference,
            CancellationToken cancellationToken = default)
        {
            var value = await ResolveAsync(reference, cancellationToken).ConfigureAwait(false);

            if (string.IsNullOrEmpty(value))
                throw new SecretResolutionException(
                    $"The secret reference '{SanitizeReferenceForLog(reference)}' resolved to a null or empty value.");

            return value;
        }

        public async ValueTask<string?> ResolveAsync(
            string reference,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrWhiteSpace(reference);

            var parsed = SecretReferenceParser.Parse(reference, _options.MaxReferenceLength);
            var scheme = parsed.Scheme;

            // Policy first, lookup second.
            if (IsSchemeDisabled(scheme))
                throw new SecretResolutionException(
                    $"Secret reference scheme '{SecretLogSanitizer.Sanitize(scheme, 32)}' is disabled by configuration.");

            if (!_providers.TryGetValue(scheme, out var provider))
                throw new SecretResolutionException(
                    $"No secret provider is registered for scheme '{SecretLogSanitizer.Sanitize(scheme, 32)}'.");

            var cacheKey = BuildCacheKey(parsed);

            // Hot path: completes synchronously => with ValueTask there is no Task allocation.
            if (_cacheEntryOptions is not null && _cache.TryGetValue<string>(cacheKey, out var cached))
            {
                LogCacheHit(provider.Scheme);
                return cached;
            }

            var flight = GetOrStartFlight(cacheKey, parsed, provider);

            // The shared load is NOT bound to this caller's token (so one impatient caller cannot fail the others);
            // each caller only abandons its own wait when its own token is cancelled.
            return await flight.WaitAsync(cancellationToken).ConfigureAwait(false);
        }

        public void Invalidate(string reference)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrWhiteSpace(reference);

            var parsed = SecretReferenceParser.Parse(reference, _options.MaxReferenceLength);
            _cache.Remove(BuildCacheKey(parsed));
        }

        // ───────────────────────── single-flight ─────────────────────────

        private Task<string?> GetOrStartFlight(
            string cacheKey,
            SecretReference parsed,
            ISecretReferenceProvider provider)
        {
            if (_inflight.TryGetValue(cacheKey, out var existing))
                return existing;

            var tcs = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);

            existing = _inflight.GetOrAdd(cacheKey, tcs.Task);
            if (!ReferenceEquals(existing, tcs.Task))
                return existing; // lost the race: follow the winner

            _ = RunLoadAsync(cacheKey, parsed, provider, tcs);
            return tcs.Task;
        }

        // Never throws: every outcome is delivered through the TaskCompletionSource.
        private async Task RunLoadAsync(
            string cacheKey,
            SecretReference parsed,
            ISecretReferenceProvider provider,
            TaskCompletionSource<string?> tcs)
        {
            try
            {
                // Another flight may have populated the cache just before we registered ours.
                if (_cacheEntryOptions is not null && _cache.TryGetValue<string>(cacheKey, out var cached))
                {
                    tcs.TrySetResult(cached);
                    return;
                }

                using var cts = CancellationTokenSource.CreateLinkedTokenSource(_shutdown.Token);
                cts.CancelAfter(LoadTimeout);

                var value = await LoadAsync(cacheKey, parsed, provider, cts.Token).ConfigureAwait(false);
                tcs.TrySetResult(value);
            }
            catch (OperationCanceledException) when (_shutdown.IsCancellationRequested)
            {
                tcs.TrySetException(new ObjectDisposedException(nameof(CompositeSecretResolver)));
            }
            catch (OperationCanceledException ex)
            {
                tcs.TrySetException(new SecretResolutionException(
                    $"Resolving secret '{SanitizeForLog(parsed)}' timed out after {LoadTimeout}.", ex));
            }
            catch (Exception ex)
            {
                tcs.TrySetException(ex);
            }
            finally
            {
                // Remove only our own entry; faulted flights are never kept, so the next caller retries.
                _inflight.TryRemove(new KeyValuePair<string, Task<string?>>(cacheKey, tcs.Task));

                // Mark the exception as observed even if every waiter has already left.
                _ = tcs.Task.Exception;
            }
        }

        private async Task<string?> LoadAsync(
            string cacheKey,
            SecretReference parsed,
            ISecretReferenceProvider provider,
            CancellationToken cancellationToken)
        {
            var scheme = parsed.Scheme;

            if (_options.EnableMetadataLogging)
                LogResolving(provider.Scheme);

            string? value;

            try
            {
                value = await provider.ResolveAsync(parsed, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SecretReferenceFormatException)
            {
                throw;
            }
            catch (SecretResolutionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new SecretResolutionException(
                    $"Failed to resolve secret reference '{SanitizeForLog(parsed)}' using provider '{SecretLogSanitizer.Sanitize(scheme, 32)}'.",
                    ex);
            }

            // Missing secrets are not cached.
            if (value is null)
                return null;

            if (value.Length > _options.MaxSecretLength)
                throw new SecretResolutionException(
                    $"Resolved secret from provider '{SecretLogSanitizer.Sanitize(scheme, 32)}' exceeds the configured maximum secret length.");

            // Strip trailing newlines only; spaces may be part of the secret.
            if (_options.TrimTrailingNewlines)
                value = value.TrimEnd('\r', '\n');

            if (_cacheEntryOptions is not null)
                _cache.Set(cacheKey, value, _cacheEntryOptions);

            return value;
        }

        // ───────────────────────── helpers ─────────────────────────

        private static MemoryCacheEntryOptions? BuildCacheEntryOptions(SecretResolverOptions options)
        {
            var absolute = options.AbsoluteCacheDuration;
            var sliding = options.CacheDuration;

            // Nothing positive configured: do not cache at all.
            if (absolute <= TimeSpan.Zero && sliding <= TimeSpan.Zero)
                return null;

            // An entry must never live forever, otherwise secret rotation is never observed.
            if (absolute <= TimeSpan.Zero)
                absolute = sliding;

            var entry = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = absolute,
                Size = 1 // counted against MemoryCacheOptions.SizeLimit of the dedicated cache
            };

            if (sliding > TimeSpan.Zero && sliding < absolute)
                entry.SlidingExpiration = sliding;

            return entry;
        }

        private bool IsSchemeDisabled(string scheme) =>
            (scheme.Equals(SecretReferenceSchemes.Environment, StringComparison.OrdinalIgnoreCase)
                && !_options.AllowEnvironmentReferences) ||
            (scheme.Equals(SecretReferenceSchemes.File, StringComparison.OrdinalIgnoreCase)
                && !_options.AllowFileReferences);

        private void ThrowIfDisposed() =>
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) == 1, this);

        [LoggerMessage(EventId = 2001, Level = Microsoft.Extensions.Logging.LogLevel.Debug,
            Message = "Secret reference resolved from cache using provider {Scheme}.")]
        private partial void LogCacheHit(string scheme);

        [LoggerMessage(EventId = 2002, Level = Microsoft.Extensions.Logging.LogLevel.Information,
            Message = "Resolving secret using provider {Scheme}.")]
        private partial void LogResolving(string scheme);

        // ───────────────────────── cache key (alloc-light) ─────────────────────────

        /// <summary>
        /// Canonical form uses length prefixes ("len:value|") so no combination of resource/parameter text
        /// can imitate another reference. The canonical bytes are hashed so credentials accidentally placed in
        /// parameters never appear in cache keys. Returns a string: IMemoryCache compares keys with
        /// Equals/GetHashCode, and byte[] has reference equality (it would never hit).
        /// </summary>
        private static string BuildCacheKey(in SecretReference reference)
        {
            var parameters = reference.Parameters;
            KeyValuePair<string, string>[]? rentedPairs = null;
            byte[]? rentedBytes = null;
            var pairCount = 0;

            try
            {
                // Enumerate once (interface enumeration allocates), then sort in place.
                if (parameters.Count > 0)
                {
                    rentedPairs = ArrayPool<KeyValuePair<string, string>>.Shared.Rent(parameters.Count);

                    foreach (var pair in parameters)
                    {
                        if (pairCount == rentedPairs.Length)
                            break;

                        rentedPairs[pairCount++] = pair;
                    }

                    if (pairCount > 1)
                    {
                        rentedPairs.AsSpan(0, pairCount).Sort(static (a, b) =>
                        {
                            var c = string.Compare(a.Key, b.Key, StringComparison.OrdinalIgnoreCase);
                            return c != 0 ? c : string.CompareOrdinal(a.Value, b.Value);
                        });
                    }
                }

                var upperBound = PartUpperBound(reference.Scheme) + PartUpperBound(reference.Resource);
                for (var i = 0; i < pairCount; i++)
                    upperBound += PartUpperBound(rentedPairs![i].Key) + PartUpperBound(rentedPairs[i].Value);

                // Small keys (the normal case) live on the stack; only unusually large references rent from the pool.
                Span<byte> buffer = upperBound <= StackAllocThreshold
                    ? stackalloc byte[StackAllocThreshold]
                    : (rentedBytes = ArrayPool<byte>.Shared.Rent(upperBound));

                var writer = new CacheKeyWriter(buffer);
                writer.Append(reference.Scheme, lowerInvariant: true);
                writer.Append(reference.Resource, lowerInvariant: false);

                for (var i = 0; i < pairCount; i++)
                {
                    writer.Append(rentedPairs![i].Key, lowerInvariant: true);
                    writer.Append(rentedPairs[i].Value, lowerInvariant: false);
                }

                Span<byte> hash = stackalloc byte[SHA256.HashSizeInBytes];
                SHA256.HashData(writer.Written, hash);
                var key = Convert.ToHexString(hash);
                CryptographicOperations.ZeroMemory(buffer.Slice(0, writer.Written.Length));
                return key;
            }
            finally
            {
                if (rentedPairs is not null)
                    ArrayPool<KeyValuePair<string, string>>.Shared.Return(rentedPairs, clearArray: true);

                // clearArray: the canonical form may contain a credential someone put in a query parameter.
                if (rentedBytes is not null)
                    ArrayPool<byte>.Shared.Return(rentedBytes, clearArray: true);
            }

            // up to 10 digits + ':' + '|' = 12 bytes of framing, plus the UTF-8 worst case of the text.
            static int PartUpperBound(string? part) =>
                12 + Encoding.UTF8.GetMaxByteCount(part?.Length ?? 0);
        }

        private ref struct CacheKeyWriter
        {
            private readonly Span<byte> _buffer;
            private int _position;

            public CacheKeyWriter(Span<byte> buffer)
            {
                _buffer = buffer;
                _position = 0;
            }

            public readonly ReadOnlySpan<byte> Written => _buffer[.._position];

            public void Append(string? part, bool lowerInvariant)
            {
                part ??= string.Empty;

                // Returns the same instance (no allocation) when the text is already lower-case.
                if (lowerInvariant)
                    part = part.ToLowerInvariant();

                var byteCount = Encoding.UTF8.GetByteCount(part);

                Utf8Formatter.TryFormat(byteCount, _buffer[_position..], out var written);
                _position += written;

                _buffer[_position++] = (byte)':';
                _position += Encoding.UTF8.GetBytes(part, _buffer[_position..]);
                _buffer[_position++] = (byte)'|';
            }
        }

        // ───────────────────────── logging helpers ─────────────────────────

        private static string SanitizeReferenceForLog(string reference)
        {
            try
            {
                return SanitizeForLog(SecretReferenceParser.Parse(reference));
            }
            catch
            {
                return "<invalid-secret-reference>";
            }
        }

        private static string SanitizeForLog(in SecretReference parsed)
        {
            // Never log query/parameter values: a caller may have put a credential there.
            // For files, log only the file name, never the directory layout.
            var resource = parsed.Scheme.Equals(SecretReferenceSchemes.File, StringComparison.OrdinalIgnoreCase)
                ? SecretLogSanitizer.FileName(parsed.Resource)
                : SecretLogSanitizer.Sanitize(parsed.Resource);

            return $"{SecretLogSanitizer.Sanitize(parsed.Scheme, 32)}://{resource}";
        }

        // ───────────────────────── disposal ─────────────────────────

        /// <summary>
        /// There is deliberately nothing to dispose: no SemaphoreSlim is used any more, and the cache is owned
        /// (and disposed) by the DI container. Disposing only signals shutdown so that callers still waiting on an
        /// in-flight load are released with ObjectDisposedException instead of hanging.
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1)
                return;

            try
            {
                _shutdown.Cancel();
            }
            catch (AggregateException)
            {
                // A cancellation callback threw; shutdown must not fail because of it.
            }

        }

    }


}


