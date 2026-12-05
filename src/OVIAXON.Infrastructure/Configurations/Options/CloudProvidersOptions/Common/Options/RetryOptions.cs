namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class RetryOptions
    {
        public const string SectionName = "RetryOptions";
        public CloudRetryMode Mode { get; init; } = CloudRetryMode.Exponential;
        public bool Enabled { get; init; } = true;
        public TimeSpan BaseDelay { get; init; } = TimeSpan.FromSeconds(0.8);
        public TimeSpan MaxDelay { get; init; } = TimeSpan.FromSeconds(15);
        public TimeSpan NetworkTimeout { get; init; } = TimeSpan.FromSeconds(100);
        public int MaxRetries { get; init; } = 3;
        public bool UseExponentialBackoff { get; init; } = true;
        public bool UseCircuitBreaker { get; init; } = true;
        public int ExceptionsAllowedBeforeBreaking { get; init; } = 5;
        public TimeSpan DurationOfBreak { get; init; } = TimeSpan.FromSeconds(30);
        public double BackoffFactor { get; init; } = 2.0;
        public double JitterFactor { get; init; } = 0.1;
        public bool LogRetries { get; init; } = true;
        public bool UseJitter { get; init; } = true;

    }

}