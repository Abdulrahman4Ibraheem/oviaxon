
namespace OVIAXON.Infrastructure.Cloud.Google
{


    // =================================================================================================
    // Region: Collaborators — Retry Policy
    // =================================================================================================

    /// <summary>
    /// Immutable execution context carrying the outer temporal budget.
    /// Decouples <see cref="GoogleCredentialRetryPolicy"/> from options classes.
    /// </summary>


    internal static class GoogleCredentialFactoryTelemetry
    {
        public const string SourceName = "Infrastructure.Secrets.Credentials.GoogleCredentialFactory";

        public static readonly ActivitySource ActivitySource = new(SourceName);

        public static readonly Histogram<double> CreationDuration =
            MeterHolder.Meter.CreateHistogram<double>(
                "credential.factory.create.duration", "ms");

        public static readonly Counter<long> CreationCounter =
            MeterHolder.Meter.CreateCounter<long>("credential.factory.creations");

        public static readonly Counter<long> FailureCounter =
            MeterHolder.Meter.CreateCounter<long>("credential.factory.failures");
    }

}
