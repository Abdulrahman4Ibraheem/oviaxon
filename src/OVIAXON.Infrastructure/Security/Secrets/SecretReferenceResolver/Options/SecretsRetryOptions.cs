using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Security.Secrets
{

    public sealed class SecretsRetryOptions
    {
        [Range(0, 10)]
        public int RetryCount { get; set; } = 3;

        public TimeSpan BaseDelay { get; set; } = TimeSpan.FromMilliseconds(100);

        public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(10);

        public bool UseExponentialBackoff { get; set; } = true;

        /// <summary>نسبة عشوائية تُضاف لكل تأخير (0.0 إلى 1.0).</summary>
        [Range(0.0, 1.0)]
        public double JitterFactor { get; set; } = 0.2;
    }

}
