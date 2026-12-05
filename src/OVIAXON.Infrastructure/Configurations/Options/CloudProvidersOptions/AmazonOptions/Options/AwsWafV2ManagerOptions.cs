using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsWafV2ManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":WafV2ManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "wafv2.amazonaws.com", "wafv2.us-east-1.amazonaws.com" };

        public string? DefaultWebAclName { get; init; }
        public string? DefaultScope { get; init; }              // CLOUDFRONT | REGIONAL
        public bool EnableManagedRuleGroups { get; init; } = true;
        public bool EnableLogging { get; init; } = true;
        public string? LogDestinationArn { get; init; }
        public bool EnableRateLimiting { get; init; } = true;
        public int RateLimit { get; init; } = 2000;
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}