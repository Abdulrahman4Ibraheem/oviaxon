using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Cross-Cutting — RetryOptions / ResilienceOptions / TimeoutsOptions
    // ==============================================================================================

    internal sealed class AwsRetryOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Retry;
        public bool Enabled { get; init; } = true;
        public AwsRequestRetryMode Mode { get; init; } = AwsRequestRetryMode.Standard;
        public int? MaxErrorRetry { get; init; }
        public bool ThrottleRetries { get; init; } = true;
        public bool OverrideServiceDefaults { get; init; }
        public TimeSpan InitialBackoff { get; init; } = TimeSpan.FromMilliseconds(100);
        public TimeSpan MaxBackoff { get; init; } = TimeSpan.FromSeconds(20);
        public double BackoffFactor { get; init; } = 2.0;
        public double JitterFactor { get; init; } = 0.1;
        public bool UseJitter { get; init; } = true;
        public bool LogRetries { get; init; } = true;
    }
}