// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// أنواع مزودات الأسرار المدعومة.
    /// </summary>
    internal enum SecretProviderKind
    {
        None = 0,
        Configuration,
        Environment,
        File,
        Azure,
        Amazon,
        Google,
        HashiCorpVault,
        Kubernetes
    }

}
