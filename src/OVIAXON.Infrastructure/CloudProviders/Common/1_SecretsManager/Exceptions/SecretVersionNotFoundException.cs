
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed class SecretVersionNotFoundException(
    string message,
    Exception? innerException = null,
    string? providerName = null,
    string? providerErrorCode = null,
    string? resource = null)
    : SecretNotFoundException(
        message, 
        innerException,
        providerName,
        providerErrorCode, 
        resource);


}
