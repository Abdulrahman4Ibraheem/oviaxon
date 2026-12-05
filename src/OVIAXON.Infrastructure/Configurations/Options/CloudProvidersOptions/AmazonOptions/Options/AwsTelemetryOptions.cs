using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsTelemetryOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Telemetry;
        public bool EnableMetrics { get; init; } = true;
        public bool EnableTracing { get; init; } = true;
        public bool EnableLogging { get; init; } = true;
        public AwsSamplingStrategy SamplingStrategy { get; init; } = AwsSamplingStrategy.ParentBased;
        public double SamplingRatio { get; init; } = 0.1;
        public string? ServiceName { get; init; }
        public string? ServiceVersion { get; init; }
        public IReadOnlyDictionary<string, string> ResourceAttributes { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }
}