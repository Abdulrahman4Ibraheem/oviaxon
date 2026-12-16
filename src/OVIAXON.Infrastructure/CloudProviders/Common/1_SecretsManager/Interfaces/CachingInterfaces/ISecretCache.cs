using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// Provider-agnostic, in-process cache of the LATEST enabled version of secrets.
    /// <para>
    /// Semantics: fresh hits never touch the network; stale entries are served while one background
    /// refresh runs (stale-while-revalidate); concurrent misses for one secret share a single load
    /// (single-flight). Secret rotation, disabling or destruction becomes visible only after the
    /// entry's freshness window ends, or after see cref="Invalidate" / see cref="RefreshAsync".
    /// Specific versions and aliases are NOT cached: use the secrets manager directly for those.
    /// </para>
    /// <para>
    /// Memory: a returned <see cref="ReadOnlyMemory{T}"/> is SHARED and READ-ONLY by contract: never
    /// mutate it. Use <see cref="LeaseAsync"/> when the secret must be wiped after use.
    /// </para>
    /// </summary>
    public interface ISecretCache
    {

        
        /// <summary>
        /// Synchronous, allocation-free (unless wipe mode is on) read of a cached entry that is fresh
        /// or inside its stale window. Never performs I/O; a stale hit triggers a background refresh.
        /// Returns <c>false</c> on a miss. Misses through this method are not counted in statistics.
        /// </summary>
        bool TryGet(SecretId secretId, out ReadOnlyMemory<byte> value);

        /// <summary>
        /// Returns the secret, loading it on a miss. In wipe mode the result is a private copy.
        /// </summary>
        /// <exception cref="OperationCanceledException">The caller's token was cancelled (the shared load continues).</exception>
        /// <exception cref="ObjectDisposedException">The cache has been disposed.</exception>
        ValueTask<ReadOnlyMemory<byte>> GetAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Zero-copy read whose bytes are zeroed when the last holder disposes the lease and the entry
        /// has been evicted (wipe mode). Dispose exactly ONCE; never use the span after disposal.
        /// </summary>
        ValueTask<SecretCacheLease> LeaseAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);

        /// <summary>Forces a reload now, bypassing freshness and failure back-off (single-flight).</summary>
        ValueTask RefreshAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Preloads the given secrets with bounded parallelism. Fails fast: the first failure
        /// propagates. Intended for application start-up.
        /// </summary>
        ValueTask WarmUpAsync(
            IEnumerable<SecretId> secretIds,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Evicts one entry. Call after you write to the secret (add/disable/destroy version).
        /// Affects this process only. Returns <c>true</c> when an entry existed.
        /// </summary>
        bool Invalidate(SecretId secretId);

        /// <summary>Evicts everything (e.g. on suspected compromise).</summary>
        void Clear();

        /// <summary>Point-in-time counters (approximate under concurrency).</summary>
        SecretCacheStatistics GetStatistics();

    }
}
