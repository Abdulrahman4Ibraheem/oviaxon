namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class ProxyOptions
    {
        public const string SectionName = "ProxyOptions";
        public bool Enabled { get; init; }
        public string? Uri { get; init; }
        public string? Host { get; init; }
        public int? Port { get; init; }
        public string? Username { get; init; }
        public string? PasswordSecretReference { get; init; }
        public SecretReferenceOptions Password { get; init; } = new();
        public bool BypassLocalAddresses { get; init; } = true;

    }

}