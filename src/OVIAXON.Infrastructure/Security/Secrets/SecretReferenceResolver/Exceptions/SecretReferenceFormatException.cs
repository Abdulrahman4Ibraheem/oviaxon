namespace OVIAXON.Infrastructure.Security.Secrets
{

    public sealed class SecretReferenceFormatException : Exception
    {
        public SecretReferenceFormatException(string message) : base(message) { }
    }

}
