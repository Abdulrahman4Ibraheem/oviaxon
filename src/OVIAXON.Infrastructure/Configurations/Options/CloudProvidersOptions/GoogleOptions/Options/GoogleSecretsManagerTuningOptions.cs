using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{
    internal sealed class GoogleSecretsManagerTuningOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SecretsManagerTuningOptions";

        public int MaxBatchSize { get; set; } = 1000;
        public int MaxBatchConcurrency { get; set; } = 16;
        public int MaxRegionalClients { get; set; } = 16;
        public bool VerifyPayloadChecksum { get; set; } = true;
        public int UpdateConflictRetries { get; set; } = 3;
        public TimeSpan CleanupTimeout { get; set; } = TimeSpan.FromSeconds(15);

        /// <summary>Replication targets for NEW global secrets. Distinct from failover Regions.</summary>
        public string[]? ReplicationLocations { get; set; }

    }
}
