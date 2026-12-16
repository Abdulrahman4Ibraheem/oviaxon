
namespace OVIAXON.Infrastructure.Cloud.Google
{

    // NOTE: adjust the EventIds if they collide with ids already used in your project.
    internal static partial class GoogleCredentialFileReaderLog
    {
        [LoggerMessage(EventId = 5101, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
            Message = "Credential file rejected: {Reason} ({Path}).")]
        public static partial void Rejected(ILogger logger, GoogleCredentialFileFailure reason, string path);



        [LoggerMessage(EventId = 5102, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
            Message = "Owner-only permission check is NOT enforced on this platform ({Platform}).")]
        public static partial void OwnerOnlyNotEnforced(ILogger logger, string platform);



        [LoggerMessage(EventId = 5103, Level = Microsoft.Extensions.Logging.LogLevel.Debug,
            Message = "Credential file read successfully ({Bytes} bytes).")]
        public static partial void ReadSucceeded(ILogger logger, long bytes);

    }


}
