
namespace OVIAXON.Infrastructure.Cloud.Google
{

    // =================================================================================================
    // Region: Logging (Source-Generated-Style)
    // =================================================================================================

    internal static class GoogleCredentialCacheLog
    {
        private static readonly Action<ILogger, string, Exception?> _created =
            LoggerMessage.Define<string>(
                Microsoft.Extensions.Logging.LogLevel.Debug, new EventId(2001, nameof(Created)),
                "Credential cached: {CacheKey}.");

        private static readonly Action<ILogger, string, Exception?> _creationFailed =
            LoggerMessage.Define<string>(
                Microsoft.Extensions.Logging.LogLevel.Warning, new EventId(2002, nameof(CreationFailed)),
                "Credential creation failed; entry evicted from cache: {CacheKey}.");

        private static readonly Action<ILogger, string, string, Exception?> _evicted =
            LoggerMessage.Define<string, string>(
                Microsoft.Extensions.Logging.LogLevel.Debug, new EventId(2003, nameof(Evicted)),
                "Credential evicted from cache: {CacheKey} (reason: {Reason}).");

        private static readonly Action<ILogger, int, int, Exception?> _cleanupCompleted =
            LoggerMessage.Define<int, int>(
                Microsoft.Extensions.Logging.LogLevel.Debug, new EventId(2004, nameof(CleanupCompleted)),
                "Cache cleanup evicted {EvictedCount} entries; {RemainingCount} remain.");

        private static readonly Action<ILogger, Exception?> _cleanupFailed =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Error, new EventId(2005, nameof(CleanupFailed)),
                "Cache cleanup cycle failed.");

        public static void Created(ILogger l, string k)
            => _created(l, k, null);
        public static void CreationFailed(ILogger l, string k)
            => _creationFailed(l, k, null);
        public static void Evicted(ILogger l, string k, string r) 
            => _evicted(l, k, r, null);
        public static void CleanupCompleted(ILogger l, int e, int r) 
            => _cleanupCompleted(l, e, r, null);
        public static void CleanupFailed(ILogger l, Exception ex) 
            => _cleanupFailed(l, ex);
    }

}
