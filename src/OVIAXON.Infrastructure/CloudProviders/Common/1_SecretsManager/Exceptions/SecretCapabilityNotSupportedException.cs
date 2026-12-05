
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed class SecretCapabilityNotSupportedException(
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
