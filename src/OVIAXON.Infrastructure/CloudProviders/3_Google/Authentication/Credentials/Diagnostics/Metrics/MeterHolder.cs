
namespace OVIAXON.Infrastructure.Cloud.Google
{

    /// <summary>
    /// Provides a centralized and thread-safe holder for the application's Meter instance,
    /// ensuring a single, stable source name for all telemetry data.
    /// </summary>
    internal static class MeterHolder
    {
        /// <summary>
        /// The unique, stable name of the telemetry source.
        /// Must be dot-separated UpperCamelCase as per OpenTelemetry standards.
        /// </summary>
        public const string SourceName = "OVIAXON.Infrastructure.Cloud.Google.Credentials";

        /// <summary>
        /// The version of the Meter. Useful for correlating metrics with library versions.
        /// </summary>
        public const string Version = "1.0.0";

        /// <summary>
        /// The singleton Meter instance, created once and reused throughout the application.
        /// </summary>
        public static readonly Meter Meter = new(SourceName, Version);
    }

}

