#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    internal sealed class AzureTelemetryOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Telemetry;
        public bool EnableMetrics { get; init; } = true;
        public bool EnableTracing { get; init; } = true;
        public bool EnableLogging { get; init; } = true;
        public AzureSamplingStrategy SamplingStrategy { get; init; } = AzureSamplingStrategy.ParentBased;
        public double SamplingRatio { get; init; } = 0.1;
        public string? ServiceName { get; init; }
        public string? ServiceVersion { get; init; }
        public IReadOnlyDictionary<string, string> ResourceAttributes { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    

        public override string SectionKeyName => "TelemetryOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
