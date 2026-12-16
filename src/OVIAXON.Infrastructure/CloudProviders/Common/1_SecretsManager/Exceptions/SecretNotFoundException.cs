
namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="message"></param>
    /// <param name="innerException"></param>
    /// <param name="providerName"></param>
    /// <param name="providerErrorCode"></param>
    /// <param name="resource"></param>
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
