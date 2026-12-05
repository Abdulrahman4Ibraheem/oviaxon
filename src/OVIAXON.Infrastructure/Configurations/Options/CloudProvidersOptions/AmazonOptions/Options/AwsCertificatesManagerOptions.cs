using OVIAXON.Domain.Secrets.Options.Aws;
using Serilog.Configuration;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsCertificatesManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.CertificatesManager;
        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "acm.amazonaws.com",
                "acm.us-east-1.amazonaws.com",
                "acm.eu-west-1.amazonaws.com"
            };
        public string? CertificateArn { get; init; }
        public bool Optional { get; init; }
        public CachingOptions CachingOptions { get; init; } = new();
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }

}
