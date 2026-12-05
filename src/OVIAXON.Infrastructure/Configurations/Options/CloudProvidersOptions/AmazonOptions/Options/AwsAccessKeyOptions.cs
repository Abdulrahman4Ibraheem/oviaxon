namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsAccessKeyOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.AccessKey;
        public bool Enabled { get; init; }
        public string? AccessKeyId { get; init; }
        public SecretReferenceOptions AccessKeySecretReference { get; init; } = new();
        public SecretReferenceOptions SessionTokenSecretReference { get; init; } = new();

    }

}
