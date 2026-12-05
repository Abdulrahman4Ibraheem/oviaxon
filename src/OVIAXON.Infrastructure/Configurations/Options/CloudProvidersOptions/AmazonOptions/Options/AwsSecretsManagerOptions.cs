
namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsSecretsManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.SecretsManager;
        public bool Enabled { get; init; } = true;
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "secretsmanager.amazonaws.com",
                "secretsmanager.us-east-1.amazonaws.com",
                "secretsmanager.eu-west-1.amazonaws.com",
                "secretsmanager.ap-southeast-1.amazonaws.com"
            };
        public string? SecretsPrefix { get; init; }
        public TimeSpan? ReloadInterval { get; init; }
        public bool Optional { get; init; }
        public CachingOptions CachingOptions { get; init; } = new();
        public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
        public int MaxRetryAttempts { get; init; } = 3;
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
        public AwsSecretRotationOptions SecretRotationOptions { get; init; } = new();
        public AwsMultiRegionOptions MultiRegionOptions { get; init; } = new();
        public AwsSignatureVersion SignatureVersion { get; init; } = AwsSignatureVersion.V4;
    }

}
