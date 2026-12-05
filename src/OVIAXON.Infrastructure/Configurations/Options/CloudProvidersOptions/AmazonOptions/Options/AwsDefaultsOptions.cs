namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal sealed class AwsDefaultsOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Defaults;
        public string? Region { get; init; }
        public string? AccountId { get; init; }
        public string? ServiceUrl { get; init; }
        public TimeSpan? RequestTimeout { get; init; }
        public TimeSpan? CacheTtl { get; init; }
        public IReadOnlyDictionary<string, string> DefaultTags { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

}
