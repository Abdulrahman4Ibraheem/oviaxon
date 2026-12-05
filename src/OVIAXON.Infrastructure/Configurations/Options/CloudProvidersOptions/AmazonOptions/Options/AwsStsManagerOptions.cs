
namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    // ==============================================================================================
    // Region: StsManagerOptions / ServicesManagers
    // ==============================================================================================

    internal sealed class AwsStsManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.StsManager;
        public bool Enabled { get; init; } = true;
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool UseRegionalEndpoint { get; init; } = true;
        public AwsStsRegionMode RegionMode { get; init; } = AwsStsRegionMode.Regional;
        public TimeSpan? Duration { get; init; }
        public int MaxRetries { get; init; } = 3;
    }

}
