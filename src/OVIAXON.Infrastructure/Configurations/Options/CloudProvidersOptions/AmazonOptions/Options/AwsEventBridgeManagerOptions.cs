using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsEventBridgeManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":EventBridgeManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "events.amazonaws.com", "events.us-east-1.amazonaws.com" };

        public string? DefaultEventBusName { get; init; } = "default";
        public string? Source { get; init; }
        public string? DetailType { get; init; }
        public bool EnableSchemaDiscovery { get; init; }
        public bool EnableArchive { get; init; }
        public TimeSpan? ArchiveRetention { get; init; }
        public bool EnableReplay { get; init; }
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}