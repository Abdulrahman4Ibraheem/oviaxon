
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>The payload received does not match the checksum supplied by the provider.</summary>
    public sealed class SecretIntegrityException(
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
            resource,
            isTransient: true);


}
