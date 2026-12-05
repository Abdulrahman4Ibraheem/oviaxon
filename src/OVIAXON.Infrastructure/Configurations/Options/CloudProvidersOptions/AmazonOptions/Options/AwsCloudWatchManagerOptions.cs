using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsCloudWatchManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":CloudWatchManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "logs.amazonaws.com", "monitoring.amazonaws.com" };

        public string? DefaultLogGroup { get; init; }
        public int LogRetentionDays { get; init; } = 30;
        public string? KmsKeyId { get; init; }
        public bool EnableMetricAlarms { get; init; } = true;
        public bool EnableCompositeAlarms { get; init; }
        public bool EnableAnomalyDetection { get; init; }
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}