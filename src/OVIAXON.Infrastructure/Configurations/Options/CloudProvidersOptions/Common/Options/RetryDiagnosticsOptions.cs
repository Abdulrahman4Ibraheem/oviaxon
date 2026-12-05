namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal sealed class RetryDiagnosticsOptions
    {
        public bool LogRetries { get; init; } = true;

        public bool EnableMetrics { get; init; } = true;
    }
}