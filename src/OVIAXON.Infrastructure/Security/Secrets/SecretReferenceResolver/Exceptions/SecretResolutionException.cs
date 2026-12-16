namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// 
    /// </summary>
    public sealed class SecretResolutionException : Exception
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public SecretResolutionException(string message) : base(message) { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public SecretResolutionException(string message, Exception innerException)
            : base(message, innerException) { }
    }

}
