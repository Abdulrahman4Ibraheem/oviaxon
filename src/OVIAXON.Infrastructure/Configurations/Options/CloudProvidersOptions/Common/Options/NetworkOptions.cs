namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class NetworkOptions
    {
        public const string SectionName = "NetworkOptions";
        public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(10);
        public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(100);
        public ProxyOptions Proxy { get; init; } = new();
        public bool EnableCertificateRevocationCheck { get; init; } = true;

    }

}