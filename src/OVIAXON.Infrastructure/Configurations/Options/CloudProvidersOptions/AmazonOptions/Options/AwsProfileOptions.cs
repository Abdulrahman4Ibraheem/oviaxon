namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsProfileOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Profile;
        public bool Enabled { get; init; }
        public string? ProfileName { get; init; }
        public string? ProfilesLocation { get; init; }
        public bool UseSharedCredentialsFile { get; init; } = true;
        public bool UseSharedConfigFile { get; init; } = true;
    }

}
