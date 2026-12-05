using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Category 10 — NetworkOptions / ComputeManagerOptions
    // ==============================================================================================

    internal sealed class AwsEc2ManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":Ec2ManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "ec2.amazonaws.com", "ec2.us-east-1.amazonaws.com" };

        public string? DefaultVpcId { get; init; }
        public string? DefaultSubnetId { get; init; }
        public string? DefaultSecurityGroupId { get; init; }
        public string? DefaultKeyPairName { get; init; }
        public string? DefaultInstanceType { get; init; }
        public string? DefaultImageId { get; init; }
        public bool EnableTerminationProtection { get; init; } = true;
        public bool EnableDetailedMonitoring { get; init; }
        public bool EnforceImdsV2 { get; init; } = true;
        public IReadOnlyList<string> AllowedInstanceTypes { get; init; } = Array.Empty<string>();
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}