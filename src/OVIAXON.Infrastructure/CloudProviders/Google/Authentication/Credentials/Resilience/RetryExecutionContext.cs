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

    internal sealed record RetryExecutionContext
    {
        /// <summary>Retry policy configuration snapshot.</summary>
        public required GoogleRetryOptions RetryOptions { get; init; }

        /// <summary>Absolute deadline for the entire operation (all attempts combined).</summary>
        public required DateTimeOffset Deadline { get; init; }

        /// <summary>Time source (testable).</summary>
        public required TimeProvider TimeProvider { get; init; }


        public static RetryExecutionContext From(
            GoogleRetryOptions retryOptions,
            TimeSpan credentialAcquisitionTimeout,
            TimeProvider timeProvider)
        {
            ArgumentNullException.ThrowIfNull(retryOptions);
            ArgumentNullException.ThrowIfNull(timeProvider);

            if (credentialAcquisitionTimeout <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(
                    nameof(credentialAcquisitionTimeout),
                    "CredentialAcquisitionTimeout must be positive.");

            return new RetryExecutionContext
            {
                RetryOptions = retryOptions,
                Deadline = timeProvider.GetUtcNow() + credentialAcquisitionTimeout,
                TimeProvider = timeProvider,
            };
        }


        /// <summary>Remaining time until <see cref="Deadline"/>.</summary>
        public TimeSpan RemainingTime =>
            Deadline - TimeProvider.GetUtcNow();
    }


}
