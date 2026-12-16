using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{
    internal sealed class GoogleSecretsManagerTuningOptions : OptionsNodeBase
    {
        
        public override string SectionKeyName => "SecretsManagerTuningOptions";

        /// <summary>Verify CRC32C of every payload read. Keep true unless profiling proves otherwise.</summary>
        public bool VerifyPayloadChecksum { get; set; } = true;

        /// <summary>Optimistic-concurrency retries for read-modify-write metadata updates without a caller ETag.</summary>
        public int MaxConflictRetries { get; set; } = 3;

        /// <summary>Deadline for the compensating delete when CreateSecretAsync fails half-way.</summary>
        public TimeSpan CleanupTimeout { get; set; } = TimeSpan.FromSeconds(15);

        /// <summary>User-managed replica locations for NEW global secrets. Null/empty = automatic. Distinct from failover regions.</summary>
        public string[]? ReplicationLocations { get; set; }

        /// <summary>
        /// true: cached secrets are returned as private copies and their buffers zeroed on eviction
        /// (more allocations; see ISecretCache). false: shared read-only buffers, fastest path.
        /// </summary>
        public bool WipeCachedSecretsOnEviction { get; set; }
    }

}
