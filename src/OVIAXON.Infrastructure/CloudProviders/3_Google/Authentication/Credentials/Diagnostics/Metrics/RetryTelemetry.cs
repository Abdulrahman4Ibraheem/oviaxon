// ==================================================================================================
// File: GoogleCredentialFactory.cs
// Description: Enterprise-grade credential factory for GoogleCloud Cloud.
//              Converts validated domain options into GoogleCredential instances.
//              Uses protocol constants, enforces security policies, and handles all credential types.
// VersionId: 3.0.0
// ==================================================================================================


// =================================================================================================
// OVIAXON.Domain.Secrets.Credentials.Google — Enterprise Edition
// GoogleCredentialFactory — Production-Grade, Zero-Trust, Defense-in-Depth
//
// Design Principles:
//   • Single Responsibility — each collaborator has one job
//   • Fail-Fast — misconfiguration throws immediately, never silently degrades
//   • Defense-in-Depth — multiple layers of validation
//   • Timeout Hierarchy — Root → Authentication → Service override
//   • Cancellation-Aware — every async path honors CancellationToken
//   • Observability — structured logging with no secrets leaked
//   • Testability — injectable collaborators (no external I/O)
//   • Zero-Trust — validate every input, never trust configuration
// =================================================================================================

namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class RetryTelemetry
    {
        public const string SourceName = "OVIAXON.GoogleCredentialRetry";

        public static readonly ActivitySource ActivitySource = new(SourceName);
        public static readonly Meter Meter = new(SourceName);

        public static readonly Counter<long> AttemptsCounter = Meter.CreateCounter<long>("credential.retry.attempts");
        public static readonly Counter<long> SuccessCounter = Meter.CreateCounter<long>("credential.retry.recovered");
        public static readonly Counter<long> FailureCounter = Meter.CreateCounter<long>("credential.retry.exhausted");
        public static readonly Histogram<double> AttemptDuration = Meter.CreateHistogram<double>("credential.retry.attempt.duration", "ms");
        public static readonly Histogram<double> BackoffDelay = Meter.CreateHistogram<double>("credential.retry.backoff.delay", "ms");
    }

}

