

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal abstract class GoogleServiceOptionsBase : OptionsNodeBase
    {

        // ── دورة الحياة ──
        public bool Enabled { get; set; }
        public GoogleServiceFailurePolicy FailurePolicy { get; set; } = GoogleServiceFailurePolicy.Required;
        public GoogleServiceAccessMode AccessMode { get; set; } = GoogleServiceAccessMode.ReadWrite;


        // ── النطاق ──
        public string? ProjectIdOverride { get; set; }
        public string? LocationOverride { get; set; }
        public string? QuotaProjectIdOverride { get; set; }
        /// <summary>Empty = DefaultProject only (fail-closed).</summary>
        public string[]? AllowedProjects { get; set; }
        /// <summary>Empty = default location only (fail-closed).</summary>        // فارغ = DefaultProject فقط (fail-closed)
        public string[]? AllowedLocations { get; set; }
        public int? MaxRegionalClients { get; set; }


        // ── الاتصال ──
        public GoogleServiceEndpointOptions ServiceEndpointOptions { get; set; } = new();
        public GoogleTransportMode? TransportOverride { get; set; }
        public GoogleGrpcTransportOverrideOptions GrpcTransportOverrideOptions { get; set; } = new();
        public GoogleRestTransportOverrideOptions RestTransportOverrideOptions { get; set; } = new();


        // ── الهوية ──
        public GoogleAuthenticationOverrideOptions AuthenticationOverrideOptions { get; set; } = new();


        // ── المرونة والأداء ──
        public GoogleRetryOverrideOptions RetryOverrideOptions { get; set; } = new();
        public GoogleTimeoutsOverrideOptions TimeoutsOverrideOptions { get; set; } = new();
        public GoogleResilienceOverrideOptions ResilienceOverrideOptions { get; set; } = new();
        public GoogleBatchOverrideOptions BatchOverrideOptions { get; set; } = new();
        public GoogleCachingOverrideOptions CachingOverrideOptions { get; set; } = new();


        // ── التشغيل ──
        public GoogleHealthCheckOverrideOptions HealthCheckOverrideOptions { get; set; } = new();
        public GoogleTelemetryOverrideOptions TelemetryOverrideOptions { get; set; } = new();   // جديد


        protected override void InitializeChildren(string fullSectionName)
        {
            ServiceEndpointOptions.Initialize($"{fullSectionName}:{nameof(ServiceEndpointOptions)}");
            GrpcTransportOverrideOptions.Initialize($"{fullSectionName}:{nameof(GrpcTransportOverrideOptions)}");
            RestTransportOverrideOptions.Initialize($"{fullSectionName}:{nameof(RestTransportOverrideOptions)}");
            AuthenticationOverrideOptions.Initialize($"{fullSectionName}:{nameof(AuthenticationOverrideOptions)}");
            RetryOverrideOptions.Initialize($"{fullSectionName}:{nameof(RetryOverrideOptions)}");
            TimeoutsOverrideOptions.Initialize($"{fullSectionName}:{nameof(TimeoutsOverrideOptions)}");
            ResilienceOverrideOptions.Initialize($"{fullSectionName}:{nameof(ResilienceOverrideOptions)}");
            BatchOverrideOptions.Initialize($"{fullSectionName}:{nameof(BatchOverrideOptions)}");
            CachingOverrideOptions.Initialize($"{fullSectionName}:{nameof(CachingOverrideOptions)}");
            HealthCheckOverrideOptions.Initialize($"{fullSectionName}:{nameof(HealthCheckOverrideOptions)}");
            TelemetryOverrideOptions.Initialize($"{fullSectionName}:{nameof(TelemetryOverrideOptions)}");
        }

    }

}
