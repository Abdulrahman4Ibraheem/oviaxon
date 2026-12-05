namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class FallbackOptions
    {
        public const string SectionName = "Fallback";
        public bool Enabled { get; set; } = true;
        public List<SecretProviderKind> Order { get; set; } = new()
        {
            SecretProviderKind.Azure,
            SecretProviderKind.Amazon,
            SecretProviderKind.Google,
            SecretProviderKind.HashiCorpVault,
            SecretProviderKind.Kubernetes,
            SecretProviderKind.Environment
        };
    }

}