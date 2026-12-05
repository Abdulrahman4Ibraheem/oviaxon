namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal sealed class RetryAfterOptions
    {
        public bool RespectServerRetryAfter { get; init; } = true;

        // Optional application-level cap for server-requested delays.
        public TimeSpan? MaxRetryAfter { get; init; }
    }
}