namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal sealed class RetryConditionOptions
    {
        public bool RetryOnTransientNetworkErrors { get; init; } = true;

        public bool RetryOnTimeout { get; init; } = true;

        public bool RetryOnThrottling { get; init; } = true;

        // Unsafe operations should not be retried blindly.
        public bool OnlyRetryIdempotentOperations { get; init; } = true;

        public List<int> RetryableHttpStatusCodes { get; init; } = [];

        public List<string> RetryableGrpcStatusCodes { get; init; } = [];

        public List<string> RetryableProviderErrorCodes { get; init; } = [];

    }

}