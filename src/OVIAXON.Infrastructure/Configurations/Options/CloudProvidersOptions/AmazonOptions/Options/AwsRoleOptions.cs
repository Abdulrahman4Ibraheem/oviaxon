
namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsRoleOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Role;
        public bool Enabled { get; init; }
        public string? RoleArn { get; init; }
        public string? RoleSessionName { get; init; }
        public int? DurationSeconds { get; init; }
        public string? ExternalId { get; init; }
        public string? SourceProfile { get; init; }
        public string? SessionPolicyJson { get; init; }
        public IReadOnlyList<string> SessionPolicyArns { get; init; } = Array.Empty<string>();
        public string[] TagKeys { get; init; } = Array.Empty<string>();
        public string[] TransitiveTagKeys { get; init; } = Array.Empty<string>();
    }

}
