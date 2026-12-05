
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// A multi-step operation failed half-way and the compensating step failed too.
    /// <see cref="SecretProviderException.Resource"/> names what must be repaired manually.
    /// </summary>
    public sealed class SecretProvisioningException(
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
