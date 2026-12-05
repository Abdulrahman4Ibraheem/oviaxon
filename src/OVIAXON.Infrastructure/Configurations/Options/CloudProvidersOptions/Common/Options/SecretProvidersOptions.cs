using OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class SecretProvidersOptions
    {
        public const string SectionName = "SecretProviders";
        /// <summary>المزود الافتراضي عند عدم تحديد ترتيب Fallback.</summary>
        public SecretProviderKind DefaultProvider { get; set; } = SecretProviderKind.None;
        public bool Enabled { get; init; } = true;
        public bool ValidateOnStartup { get; init; } = true;
        public CachingOptions Caching { get; set; } = new();
        public RetryOptions Retry { get; set; } = new();
        public EndpointOptions Endpoint { get; set; } = new();
        public DiagnosticsOptions Diagnostics { get; set; } = new();
        public TimeoutOptions Timeout { get; init; } = new();
        public SecurityOptions Security { get; set; } = new();
        public ProxyOptions Proxy { get; init; } = new();
        public FallbackOptions Fallback { get; set; } = new();
        public AzureKeyVaultSecretsManagerOptions? AzureKeyVault;
        public AwsSecretsManagerClient? AwsSecretsManager;
        public GoogleSecretsManagerClient? GoogleSecretManager;
        public HashiCorpVaultOptions HashiCorpVault { get; set; } = new();
        public KubernetesOptions Kubernetes { get; set; } = new();

    }

}