namespace OVIAXON.Infrastructure.Security.Secrets
{

    internal static class SecretReferenceSchemes
    {
        public const string AwsSecretsManager = "aws-secretsmanager";
        public const string AzureKeyVault = "azure-keyvault";
        public const string GoogleSecretManager = "gcp-secretmanager";
        public const string Environment = "env";
        public const string File = "file";

    }

}
