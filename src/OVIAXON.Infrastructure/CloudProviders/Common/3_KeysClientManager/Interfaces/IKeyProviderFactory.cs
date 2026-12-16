// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    internal interface IKeyProviderFactory
    {
        IKeysClient<TKeyName> GetProvider<TKeyName>(
            SecretProviderKind kind) where TKeyName : struct, IKeysCloudResourceName;

    }

}
