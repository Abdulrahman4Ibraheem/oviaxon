// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// استثناء خاص بمزودات الأسرار.
    /// </summary>
    internal class SecretProviderException : Exception
    {
        public SecretProviderException(string message, Exception? inner = null)
            : base(message, inner) { }
    }


}
