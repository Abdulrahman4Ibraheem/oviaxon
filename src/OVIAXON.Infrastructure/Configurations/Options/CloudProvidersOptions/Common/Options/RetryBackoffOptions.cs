using OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal sealed class RetryBackoffOptions
    {
        public RetryBackoffType Type { get; init; }
            = RetryBackoffType.Exponential;

        public TimeSpan InitialDelay { get; init; }
            = TimeSpan.FromMilliseconds(100);

        public TimeSpan MaxDelay { get; init; }
            = TimeSpan.FromSeconds(30);

        public double Multiplier { get; init; } = 2.0;

        public RetryJitterMode JitterMode { get; init; }
            = RetryJitterMode.Full;
    }

}