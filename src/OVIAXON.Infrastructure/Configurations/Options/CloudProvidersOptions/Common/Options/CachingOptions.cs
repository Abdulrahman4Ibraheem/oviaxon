namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class CachingOptions
    {
        public const string SectionName = "Caching";
        public bool Enabled { get; set; } = true;
        public TimeSpan Duration { get; set; } = TimeSpan.FromMinutes(5);
        public TimeSpan SlidingExpiration { get; set; } = TimeSpan.FromMinutes(2);
        public bool CacheNullValues { get; set; } = false;
        public TimeSpan NullValueExpiration { get; set; } = TimeSpan.FromSeconds(30);
        public bool EncryptCache { get; set; } = true; // يتطلب IDataProtector
        public int? SizeLimit { get; init; }

    }

}