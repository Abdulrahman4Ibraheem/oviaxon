
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>Already exists, ETag mismatch, wrong state (disabled/destroyed version), aborted transaction.</summary>
    public sealed class SecretConflictException(
        string message,
        Exception? innerException = null,
        string? providerName = null,
        string? providerErrorCode = null,
        string? resource = null)
        : SecretProviderException(
            message,
            innerException,
            providerName,
            providerErrorCode, 
            resource);


}
