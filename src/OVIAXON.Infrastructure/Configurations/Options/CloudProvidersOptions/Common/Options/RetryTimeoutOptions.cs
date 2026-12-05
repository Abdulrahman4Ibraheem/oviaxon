namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal sealed class RetryTimeoutOptions
    {
        // Timeout for one logical attempt, when supported.
        public TimeSpan? PerAttemptTimeout { get; init; }

        // Maximum duration for the entire operation, including retries.
        public TimeSpan? TotalTimeout { get; init; }
    }
}