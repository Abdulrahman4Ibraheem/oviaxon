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

    internal static partial class RetryLog
    {
        [LoggerMessage(EventId = 4001, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
            Message = "Transient credential failure. Retrying in {DelayMs:F0}ms (attempt {Attempt}/{Max}). Reason={Reason}")]
        public static partial void TransientRetry(ILogger logger, Exception ex, double delayMs, int attempt, int max, string reason);

        [LoggerMessage(EventId = 4002, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
            Message = "Server Retry-After={RetryAfterSec:F1}s honored (attempt {Attempt}/{Max}).")]
        public static partial void RetryAfterHonored(ILogger logger, double retryAfterSec, int attempt, int max);

        [LoggerMessage(EventId = 4003, Level = Microsoft.Extensions.Logging.LogLevel.Information,
            Message = "Credential acquired after {Attempts} retries.")]
        public static partial void Recovered(ILogger logger, int attempts);

        [LoggerMessage(EventId = 4004, Level = Microsoft.Extensions.Logging.LogLevel.Error,
            Message = "Retry deadline exhausted after {Attempts} attempts ({ElapsedMs:F0}ms elapsed).")]
        public static partial void DeadlineExhausted(ILogger logger, int attempts, double elapsedMs);
    }


}
