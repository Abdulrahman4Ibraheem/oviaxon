using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Secrets
{

    public sealed class SecretsCachingOptions
    {
        public TimeSpan SlidingExpiration { get; set; } = TimeSpan.FromMinutes(5);

        public TimeSpan AbsoluteExpiration { get; set; } = TimeSpan.FromMinutes(30);

        public TimeSpan NotFoundTtl { get; set; } = TimeSpan.FromSeconds(30);

        public bool CacheNotFound { get; set; } = false;
    }

}
