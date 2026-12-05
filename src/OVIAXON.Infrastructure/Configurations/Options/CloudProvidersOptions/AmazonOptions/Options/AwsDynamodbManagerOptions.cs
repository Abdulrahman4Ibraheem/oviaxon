using OVIAXON.Domain.Secrets.Options.Aws;
using Serilog.Configuration;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    // ==============================================================================================
    // Region: Category 6 — NoSQL / Structured
    // ==============================================================================================

    internal sealed class AwsDynamodbManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":DynamodbManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "dynamodb.amazonaws.com", "dynamodb.us-east-1.amazonaws.com", "dynamodb.eu-west-1.amazonaws.com" };

        public string? TableName { get; init; }
        public IReadOnlyList<string> RequiredTables { get; init; } = Array.Empty<string>();
        public bool EnableAutoScaling { get; init; }
        public bool EnablePointInTimeRecovery { get; init; } = true;
        public bool EnableStreams { get; init; }
        public string? StreamViewType { get; init; }             // KEYS_ONLY, NEW_IMAGE, OLD_IMAGE, NEW_AND_OLD_IMAGES
        public bool UseConsistentRead { get; init; }
        public int? ProvisionedReadCapacity { get; init; }
        public int? ProvisionedWriteCapacity { get; init; }
        public bool UseOnDemandCapacity { get; init; } = true;
        public CachingOptions CachingOptions { get; init; } = new();
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }

}
