namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsWebIdentityOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.WebIdentity;
        public bool Enabled { get; init; }
        public string? TokenFilePath { get; init; }
        public string? RoleArn { get; init; }
        public string? RoleSessionName { get; init; }
        public int? DurationSeconds { get; init; }
        public string? SessionPolicyJson { get; init; }
        public IReadOnlyList<string> SessionPolicyArns { get; init; } = Array.Empty<string>();
        public bool RequireAbsoluteTokenFilePath { get; init; } = true;
        public bool ValidateTokenFileExists { get; init; } = true;
        public AwsCredentialFileSecurityOptions CredentialFileSecurityOptions { get; init; } = new();

    }
}
