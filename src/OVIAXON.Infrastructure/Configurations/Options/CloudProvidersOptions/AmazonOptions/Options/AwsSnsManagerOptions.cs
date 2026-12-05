using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Category 8 — Events / Notifications
    // ==============================================================================================

    internal sealed class AwsSnsManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":SnsManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "sns.amazonaws.com", "sns.us-east-1.amazonaws.com", "sns.eu-west-1.amazonaws.com" };

        public string? DefaultTopicArn { get; init; }
        public string? DefaultTopicName { get; init; }
        public bool UseFifoTopic { get; init; }
        public bool EnableContentBasedDeduplication { get; init; }
        public string? KmsMasterKeyId { get; init; }
        public bool EnableRawMessageDelivery { get; init; }
        public IReadOnlyList<string> DefaultSubscriptionProtocols { get; init; } = Array.Empty<string>();
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}