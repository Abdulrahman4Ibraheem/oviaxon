namespace OVIAXON.Infrastructure.Security.Secrets
{

    public sealed class SecretResolutionException : Exception
    {
        public SecretResolutionException(string message) : base(message) { }

        public SecretResolutionException(string message, Exception innerException)
            : base(message, innerException) { }
    }

}
