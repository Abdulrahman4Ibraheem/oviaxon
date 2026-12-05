using OVIAXON.Domain.Secrets.Options.Aws;
using Serilog.Configuration;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsKmsManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.KmsManager;
        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "kms.amazonaws.com",
                "kms.us-east-1.amazonaws.com",
                "kms.eu-west-1.amazonaws.com"
            };
        public string? KeyId { get; init; }
        public string? Alias { get; init; }
        public string? GrantToken { get; init; }
        public bool EnableKeyRotation { get; init; }
        public TimeSpan? KeyRotationPeriod { get; init; }
        public CachingOptions CachingOptions { get; init; } = new();
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }

}
