namespace OVIAXON.Infrastructure.Cloud.Google
{

    /// <summary>
    /// 
    /// </summary>
    public sealed class GoogleSecretCacheOptions
    {
        /// <summary>Entries younger than this are served with zero I/O.</summary>
        public TimeSpan FreshFor { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>Extra window after FreshFor in which the old value is served while refreshing.</summary>
        public TimeSpan StaleFor { get; set; } = TimeSpan.FromMinutes(5);

        /// <summary>
        /// 
        /// </summary>
        public int MaxEntries { get; set; } = 4096;

        /// <summary>
        /// 
        /// </summary>
        public TimeSpan SweepInterval { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// 
        /// </summary>
        public TimeSpan LoadTimeout { get; set; } = TimeSpan.FromSeconds(15);

        /// <summary>Pause between failed BACKGROUND refresh attempts (protects Google during an outage).</summary>
        public TimeSpan RefreshBackoff { get; set; } = TimeSpan.FromSeconds(5);

        /// <summary>
        /// A failed FIRST load is remembered this long and rethrown without calling Google again.
        /// Zero disables negative caching.
        /// </summary>
        public TimeSpan FailureBackoff { get; set; } = TimeSpan.FromSeconds(2);

        /// <summary>0..0.5: shortens each entry's freshness by a random fraction so entries do not expire together.</summary>
        public double JitterRatio { get; set; } = 0.1;

        /// <summary>See ISecretCache remarks: wipe mode makes GetAsync copy and lets leases be zeroed.</summary>
        public bool WipeOnEvict { get; set; }


        /// <summary>
        /// يعدّ الإصابات على المسار الساخن (عدّاد موزّع على الأنوية، كلفته نانوثوانٍ).
        /// أوقفه إن أظهر القياس أنه يهمّ. المقاييس الأخرى (loads/failures/evictions) تبقى دقيقة.
        /// </summary>
        public bool TrackHotPathStatistics { get; set; } = true;

        /// <summary>
        /// 
        /// </summary>
        public int WarmUpParallelism { get; set; } = 8;

        /// <summary>
        /// 
        /// </summary>
        public void Validate()
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(FreshFor, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfLessThan(StaleFor, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfLessThan(MaxEntries, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(MaxEntries, 1_000_000);
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(SweepInterval, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(LoadTimeout, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfLessThan(RefreshBackoff, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfLessThan(FailureBackoff, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfLessThan(JitterRatio, 0d);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(JitterRatio, 0.5d);
            ArgumentOutOfRangeException.ThrowIfLessThan(WarmUpParallelism, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(WarmUpParallelism, 64);
        }
    }


}
