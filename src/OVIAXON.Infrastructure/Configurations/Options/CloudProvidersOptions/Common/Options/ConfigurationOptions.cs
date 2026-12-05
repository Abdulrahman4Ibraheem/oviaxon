using OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions;
using OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions;
using OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class ConfigurationOptions
    {
        public SecretProviderKind DefaultProvider { get; set; } = SecretProviderKind.Configuration;
        public FallbackOptions Fallback { get; set; } = new FallbackOptions();
        public AzureKeyVaultManagerOptions AzureKeyVault { get; set; } = new AzureKeyVaultManagerOptions();
        public AwsSecretsManagerOptions AwsSecretsManager { get; set; } = new AwsSecretsManagerOptions();
        public GoogleSecretsManagerOptions GoogleSecretManager { get; set; } = new GoogleSecretsManagerOptions();
        public HashiCorpVaultOptions HashiCorpVault { get; set; } = new HashiCorpVaultOptions();
        public KubernetesOptions Kubernetes { get; set; } = new KubernetesOptions();

    }

}