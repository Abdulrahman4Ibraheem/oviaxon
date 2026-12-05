
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>Base type for every failure surfaced by a secrets manager.</summary>
    public class SecretProviderException : Exception
    {
        public SecretProviderException(
            string message,
            Exception? innerException = null,
            string? providerName = null,
            string? providerErrorCode = null,
            string? resource = null,
            bool isTransient = false,
            TimeSpan? retryAfter = null)
            : base(message, innerException)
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
