namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class TimeoutOptions
    {
        public const string SectionName = "Timeout";
        public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(100);
        public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(10);
        public TimeSpan ReadTimeout { get; init; } = TimeSpan.FromSeconds(100);
    }

}