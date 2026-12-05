
namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsSsmManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.SsmManager;
        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "ssm.amazonaws.com",
                "ssm.us-east-1.amazonaws.com",
                "ssm.eu-west-1.amazonaws.com"
            };
        public string? ParameterPrefix { get; init; }
        public bool WithDecryption { get; init; } = true;
        public bool Optional { get; init; }
        public TimeSpan? ReloadInterval { get; init; }
        public CachingOptions CachingOptions { get; init; } = new();
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }

}
