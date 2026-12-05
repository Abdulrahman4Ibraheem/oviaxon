namespace OVIAXON.Infrastructure.Cloud.Google
{
    /// <summary>
    /// Exception thrown when GoogleCloud SecretReference Manager configuration is invalid.
    /// </summary>
    public sealed class GoogleSecretManagerConfigurationException : Exception
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public GoogleSecretManagerConfigurationException(string message) : base(message) { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public GoogleSecretManagerConfigurationException(string message, Exception innerException) : base(message, innerException) { }

    }

}