// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    internal interface ISecretsClientFactory
    {
        ISecretsClient<TSecretName> GetProvider<TSecretName>(
            SecretProviderKind kind) where TSecretName : struct, ISecretsCloudResourceName;

    }



}
