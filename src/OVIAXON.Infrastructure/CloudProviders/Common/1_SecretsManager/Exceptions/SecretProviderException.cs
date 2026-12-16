// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// استثناء خاص بمزودات الأسرار.
    /// </summary>
    public class SecretProviderException : Exception
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public SecretProviderException(string message, Exception? inner = null) : base(message, inner)
        {

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        /// <param name="providerName"></param>
        /// <param name="providerErrorCode"></param>
        /// <param name="resource"></param>
        /// <param name="isTransient"></param>
        /// <param name="retryAfter"></param>
        public SecretProviderException(
            string message,
            Exception? innerException = null,
            string? providerName = null,
            string? providerErrorCode = null,
            string? resource = null,
            bool isTransient = false,
            TimeSpan? retryAfter = null) : base(message, innerException)
        {
            ProviderName = providerName;
            ProviderErrorCode = providerErrorCode;
            Resource = resource;
            IsTransient = isTransient;
            RetryAfter = retryAfter;
        }

        /// <summary>"Google", "Amazon" or "Azure" (null when not provider specific).</summary>
        public string? ProviderName { get; }

        /// <summary>Provider-native status/error code (e.g. gRPC status name).</summary>
        public string? ProviderErrorCode { get; }

        /// <summary>Resource identifier involved (an identifier, never a secret value).</summary>
        public string? Resource { get; }

        /// <summary>True when retrying the same call later may succeed.</summary>
        public bool IsTransient { get; }

        /// <summary>Server-suggested wait before retrying, if the provider supplied one.</summary>
        public TimeSpan? RetryAfter { get; }


    }


}
