namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class SecurityOptions
    {
        public const string SectionName = "SecurityOptions";
        public bool FailOnPlainTextSecrets { get; init; } = true;
        public bool AllowSecretValuesInConfiguration { get; init; }
        public bool RequireHttpsEndpoints { get; init; } = true;
        public bool DisableInteractiveCredentialsInProduction { get; init; } = true;
        public bool DisableStaticCredentialsInProduction { get; init; } = true;
        public bool ValidateCredentialFilePermissions { get; init; } = true;
        public bool RedactSecretsInLogs { get; init; } = true;
    }

}