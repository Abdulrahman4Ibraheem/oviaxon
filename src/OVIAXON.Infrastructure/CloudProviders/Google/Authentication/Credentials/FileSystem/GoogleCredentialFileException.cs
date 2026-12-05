
namespace OVIAXON.Infrastructure.Cloud.Google
{
    /// <summary>
    /// Thrown when a credential file fails a security or validity check.
    /// Derives from <see cref="InvalidOperationException"/> so existing catch blocks keep working.
    /// </summary>
    internal sealed class GoogleCredentialFileException : InvalidOperationException
    {

        public GoogleCredentialFileFailure Reason { get; }

        public GoogleCredentialFileException(
            GoogleCredentialFileFailure reason,
            string message,
            Exception? innerException = null)
            : base(message, innerException)
        {
            Reason = reason;
        }

    }

}
