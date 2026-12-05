using OVIAXON.Domain.Secrets.Options.Aws;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsProcessCredentialOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Process;
        public bool Enabled { get; init; }
        public string? Command { get; init; }
        public TimeSpan? Timeout { get; init; } = TimeSpan.FromSeconds(30);
        public IReadOnlyDictionary<string, string> Environment { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

}
