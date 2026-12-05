
namespace OVIAXON.Infrastructure.Cloud
{

    public class SecretNotFoundException(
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
