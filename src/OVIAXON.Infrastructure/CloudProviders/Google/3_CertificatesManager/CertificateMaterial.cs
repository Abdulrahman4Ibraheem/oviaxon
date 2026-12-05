
namespace OVIAXON.Infrastructure.Cloud.Google
{

    // =================================================================================================
    // CERTIFICATE MATERIAL / SECURITY HELPERS
    // =================================================================================================

    internal readonly record struct CertificateMaterial(
        string CertificateChainPem,
        string PrivateKeyPem);


}
