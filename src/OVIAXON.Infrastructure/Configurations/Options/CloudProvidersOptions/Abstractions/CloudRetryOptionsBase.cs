using OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    
    internal abstract class CloudRetryOptionsBase
    {
        public bool Enabled { get; set; } = true;
        public int MaxRetryCount { get; set; } = 3;
        public TimeSpan InitialDelay { get; set; } = TimeSpan.FromMilliseconds(100);
        public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(20);
        public double BackoffMultiplier { get; set; } = 2.0;
        public double JitterFactor { get; set; } = 0.1;
        public bool UseJitter { get; set; } = true;
        public bool LogRetries { get; set; } = true;
        public bool OverrideServiceDefaults { get; set; }

    }

    internal abstract class CloudRetryOptionsBase
    {
        // Master switch for the application-level retry policy.
        public bool Enabled { get; init; } = true;

        // Number of retries AFTER the original attempt.
        public int MaxRetries { get; init; } = 3;

        public RetryBackoffOptions Backoff { get; init; } = new();

        public RetryTimeoutOptions Timeouts { get; init; } = new();

        public RetryConditionOptions Conditions { get; init; } = new();

        public RetryAfterOptions RetryAfter { get; init; } = new();

        public RetryDiagnosticsOptions Diagnostics { get; init; } = new();

    }


}
