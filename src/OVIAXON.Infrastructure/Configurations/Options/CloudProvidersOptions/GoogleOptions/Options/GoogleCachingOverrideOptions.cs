#nullable enable



namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal sealed class GoogleCachingOverrideOptions : OptionsNodeBase
    {

        public override string SectionKeyName => "CachingOverrideOptions";

        public bool? Enabled { get; set; }
        public TimeSpan? DefaultTtl { get; set; }
        public TimeSpan? StaleTtl { get; set; }
        public TimeSpan? NegativeTtl { get; set; }
        public TimeSpan? AbsoluteExpiration { get; set; }
        public bool? SlidingExpiration { get; set; }
        public int? MaxEntries { get; set; }
    }

}
