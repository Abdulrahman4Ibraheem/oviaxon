namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class DiagnosticsOptions
    {
        public const string SectionName = "DiagnosticsOptions";
        public bool Enabled { get; init; } = true;
        public string? ApplicationId { get; init; }
        public bool IsLoggingEnabled { get; init; } = true;
        public bool IsTelemetryEnabled { get; init; } = true;
        public bool IsDistributedTracingEnabled { get; init; } = true;
        public bool IsLogSensitiveData { get; init; } = false;
        public bool IsLogRequestContent { get; init; }
        public bool IsLogResponseContent { get; init; }
        // تسجيل بيانات الهوية الحساسة في الـ HTTP Logs
        public bool IsIncludeIdentityInformation { get; init; }

        // تسجيل معرّف الحساب في سجلات الـ Token/AuthenticationOptions
        public bool IsAccountIdentifierLoggingEnabled { get; init; }

        public IReadOnlyCollection<string> LoggedHeaderNames { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> LoggedQueryParameters { get; init; } = Array.Empty<string>();
    }

}