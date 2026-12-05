
namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsSsoProfileOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.SsoProfile;
        public bool Enabled { get; init; }
        public string? ProfileName { get; init; }
        public string? StartUrl { get; init; }
        public string? Region { get; init; }
        public string? AccountId { get; init; }
        public string? RoleName { get; init; }
    }

}
