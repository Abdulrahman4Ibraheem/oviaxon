// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    internal interface ICertificateProviderFactory
    {
        ICertificatesClient<TCertificateName> GetProvider<TCertificateName>(
            SecretProviderKind kind) where TCertificateName : struct, ICertificatesCloudResourceName;


    }

}
