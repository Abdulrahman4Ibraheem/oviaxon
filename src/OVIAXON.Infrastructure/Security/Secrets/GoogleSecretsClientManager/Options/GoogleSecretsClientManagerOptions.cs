
namespace OVIAXON.Infrastructure.Cloud.Google
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class GoogleSecretsClientManagerOptions
    {
        /// <summary>Used when a SecretId is a bare secret id ("db-password") or a list call has no parent.</summary>
        public string? DefaultProjectId { get; set; }

        /// <summary>Optional default location (regional secrets). Null = global secrets.</summary>
        public string? DefaultLocationId { get; set; }

        /// <summary>Hard cap on simultaneous in-flight RPCs from this manager (protects quota and the thread pool).</summary>
        public int MaxConcurrentRequests { get; set; } = 32;

        /// <summary>Longest a call waits for a free slot before failing fast with SecretRateLimitException.</summary>
        public TimeSpan MaxQueueWait { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>Per-RPC deadline.</summary>
        public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>Deadline for the compensating delete when CreateSecretAsync fails half-way.</summary>
        public TimeSpan CleanupTimeout { get; set; } = TimeSpan.FromSeconds(15);

        /// <summary>How long DisposeAsync waits for in-flight operations to finish.</summary>
        public TimeSpan DisposeDrainTimeout { get; set; } = TimeSpan.FromSeconds(10);

        /// <summary>
        /// 
        /// </summary>
        public int MaxBatchSize { get; set; } = 1000;

        /// <summary>Upper bound on parallelism for one batch read (callers can only ask for less).</summary>
        public int MaxBatchConcurrency { get; set; } = 16;

        /// <summary>Maximum distinct regional endpoints this process may open.</summary>
        public int MaxRegionalClients { get; set; } = 16;

        /// <summary>Verify CRC32C of every payload read. Keep true unless profiling proves otherwise.</summary>
        public bool VerifyPayloadChecksum { get; set; } = true;

        /// <summary>Optimistic-concurrency retries for read-modify-write metadata updates without a caller ETag.</summary>
        public int UpdateConflictRetries { get; set; } = 3;

        /// <summary>User-managed replica locations for NEW global secrets. Null/empty = automatic replication.</summary>
        public string[]? ReplicationLocations { get; set; }

        internal bool TryValidate([NotNullWhen(false)] out string? error)
        {
            if (DefaultProjectId is not null && !GoogleResourceNameValidators.IsValidProjectId(DefaultProjectId))
                return Fail("DefaultProjectId is not a valid Google project id/number.", out error);
            if (DefaultLocationId is not null && !GoogleResourceNameValidators.IsValidLocationId(DefaultLocationId))
                return Fail("DefaultLocationId is not a valid location id.", out error);
            if (MaxConcurrentRequests is < 1 or > 1024)
                return Fail("MaxConcurrentRequests must be 1..1024.", out error);
            if (MaxQueueWait <= TimeSpan.Zero || MaxQueueWait > TimeSpan.FromMinutes(10))
                return Fail("MaxQueueWait must be > 0 and <= 10 minutes.", out error);
            if (RequestTimeout <= TimeSpan.Zero || RequestTimeout > TimeSpan.FromMinutes(10))
                return Fail("RequestTimeout must be > 0 and <= 10 minutes.", out error);
            if (CleanupTimeout <= TimeSpan.Zero || CleanupTimeout > TimeSpan.FromMinutes(10))
                return Fail("CleanupTimeout must be > 0 and <= 10 minutes.", out error);
            if (DisposeDrainTimeout <= TimeSpan.Zero || DisposeDrainTimeout > TimeSpan.FromMinutes(10))
                return Fail("DisposeDrainTimeout must be > 0 and <= 10 minutes.", out error);
            if (MaxBatchSize is < 1 or > 10_000)
                return Fail("MaxBatchSize must be 1..10000.", out error);
            if (MaxBatchConcurrency is < 1 or > 64)
                return Fail("MaxBatchConcurrency must be 1..64.", out error);
            if (MaxRegionalClients is < 1 or > 64)
                return Fail("MaxRegionalClients must be 1..64.", out error);
            if (UpdateConflictRetries is < 0 or > 10)
                return Fail("UpdateConflictRetries must be 0..10.", out error);

            if (ReplicationLocations is { Length: > 0 } locations)
            {
                if (locations.Length > 50)
                    return Fail("ReplicationLocations may contain at most 50 entries.", out error);

                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var location in locations)
                {
                    if (location is null || !GoogleResourceNameValidators.IsValidLocationId(location) || !seen.Add(location))
                        return Fail("ReplicationLocations contains an invalid or duplicate location.", out error);
                }
            }

            error = null;
            return true;

            static bool Fail(string message, out string? target)
            {
                target = message;
                return false;
            }

        }

    }

}

