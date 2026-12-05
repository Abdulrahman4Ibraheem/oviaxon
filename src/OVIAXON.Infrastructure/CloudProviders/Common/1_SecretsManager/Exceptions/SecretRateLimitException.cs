
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed class SecretRateLimitException(
    string message,
    Exception? innerException = null,
    string? providerName = null,
    string? providerErrorCode = null,
    string? resource = null,
    TimeSpan? retryAfter = null)
    : SecretProviderException(
        message,
        innerException,
        providerName, 
        providerErrorCode, 
        resource,
        isTransient: true,
        retryAfter: retryAfter);


}
