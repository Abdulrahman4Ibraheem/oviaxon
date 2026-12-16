using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Hits"></param>
    /// <param name="StaleHits"></param>
    /// <param name="Misses"></param>
    /// <param name="Loads"></param>
    /// <param name="LoadFailures"></param>
    /// <param name="Refreshes"></param>
    /// <param name="RefreshFailures"></param>
    /// <param name="Evictions"></param>
    /// <param name="Bypasses"></param>
    /// <param name="Entries"></param>
    public readonly record struct SecretCacheStatistics(
        long Hits,
        long StaleHits,
        long Misses,
        long Loads,
        long LoadFailures,
        long Refreshes,
        long RefreshFailures,
        long Evictions,
        long Bypasses,
        int Entries)
    {
        /// <summary>
        /// 
        /// </summary>
        public double HitRatio
        {
            get
            {
                var total = Hits + StaleHits + Misses;
                return total == 0 ? 0d : (double)(Hits + StaleHits) / total;
            }
        }
    }
}
