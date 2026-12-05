namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsAuthenticationOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Authentication;

        public AwsCredentialSource Source { get; init; } = AwsCredentialSource.DefaultChain;
        public TimeSpan? AcquisitionTimeout { get; init; }
        public bool CacheCredentials { get; init; } = true;
        public TimeSpan? RefreshAhead { get; init; } = TimeSpan.FromMinutes(5);

        public AwsAccessKeyOptions AccessKeyOptions { get; init; } = new();
        public AwsProfileOptions ProfileOptions { get; init; } = new();
        public AwsWebIdentityOptions WebIdentityOptions { get; init; } = new();
        public AwsRoleOptions RoleOptions { get; init; } = new();
        public AwsSsoProfileOptions SsoProfileOptions { get; init; } = new();
        public AwsProcessCredentialOptions ProcessOptions { get; init; } = new();
    }

}
