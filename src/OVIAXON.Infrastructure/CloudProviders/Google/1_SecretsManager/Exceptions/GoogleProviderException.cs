namespace OVIAXON.Infrastructure.Cloud.Google
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class GoogleProviderException : Exception
    {
        /// <summary>
        /// 
        /// </summary>
        public string? ResourceName { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="resourceName"></param>
        /// <param name="inner"></param>
        public GoogleProviderException(
            string message,
            string? resourceName = null,
            Exception? inner = null) : base(message, inner) { ResourceName = resourceName; }

    }

}