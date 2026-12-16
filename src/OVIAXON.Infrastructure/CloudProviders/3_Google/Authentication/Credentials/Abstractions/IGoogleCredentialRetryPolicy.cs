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
    internal interface IGoogleCredentialRetryPolicy
    {
        
        /// <summary>
        /// Executes <paramref name="action"/> with retry logic driven by the supplied context.
        /// Throws <see cref="TimeoutException"/> if the deadline is exceeded before success.
        /// </summary>
        Task<T> ExecuteAsync<T>(
            Func<CancellationToken, Task<T>> action,
            RetryExecutionContext context,
            CancellationToken cancellationToken);

    }

}
