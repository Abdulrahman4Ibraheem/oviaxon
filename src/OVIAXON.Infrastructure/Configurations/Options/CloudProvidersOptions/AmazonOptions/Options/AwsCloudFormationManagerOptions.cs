using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Category 11 — Resource Control / IaC
    // ==============================================================================================

    internal sealed class AwsCloudFormationManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":CloudFormationManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "cloudformation.amazonaws.com", "cloudformation.us-east-1.amazonaws.com" };

        public string? DefaultStackName { get; init; }
        public IReadOnlyList<string> RequiredStacks { get; init; } = Array.Empty<string>();
        public bool EnableTerminationProtection { get; init; } = true;
        public bool EnableRollbackOnFailure { get; init; } = true;
        public int TimeoutMinutes { get; init; } = 30;
        public IReadOnlyDictionary<string, string> DefaultParameters { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyDictionary<string, string> DefaultTags { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}