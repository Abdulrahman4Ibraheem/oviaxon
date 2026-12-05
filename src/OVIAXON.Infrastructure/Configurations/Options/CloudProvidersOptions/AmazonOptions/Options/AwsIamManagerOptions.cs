using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Category 9 — SecurityOptions / Identity / Tokens
    // ==============================================================================================

    internal sealed class AwsIamManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":IamManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "iam.amazonaws.com", "iam.us-east-1.amazonaws.com" };

        public IReadOnlyList<string> RequiredRoles { get; init; } = Array.Empty<string>();
        public IReadOnlyList<string> RequiredPolicies { get; init; } = Array.Empty<string>();
        public bool EnablePermissionBoundary { get; init; }
        public string? PermissionBoundaryArn { get; init; }
        public bool EnableAccessAnalyzer { get; init; } = true;
        public int MaxRoleSessionDurationSeconds { get; init; } = 3600;
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}