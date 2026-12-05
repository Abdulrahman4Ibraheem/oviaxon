using System.Collections.Frozen;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{
    // =================================================================================================
    // Region: Effective Runtime Settings / Precedence Resolution
    // =================================================================================================

    public sealed record GoogleEffectiveRetrySettings(
        bool Enabled,
        int MaxRetries,
        TimeSpan InitialBackoff,
        TimeSpan MaxBackoff,
        double JitterRatio,
        bool RespectRetryAfter);

    public sealed record GoogleEffectiveCircuitBreakerSettings(
        bool Enabled,
        double FailureRatio,
        int MinimumThroughput,
        TimeSpan SamplingWindowDuration,
        TimeSpan BreakDuration);

    public sealed record GoogleEffectiveRateLimiterSettings(
        bool Enabled,
        GoogleRateLimiterStrategy Strategy,
        int PermitLimit,
        TimeSpan Window,
        int QueueLimit);

    public sealed record GoogleEffectiveConcurrencyLimiterSettings(
        bool Enabled,
        int MaxParallelization,
        int MaxQueuedActions);

    public sealed record GoogleEffectiveResilienceSettings(
        GoogleEffectiveCircuitBreakerSettings CircuitBreaker,
        GoogleEffectiveRateLimiterSettings RateLimiter,
        GoogleEffectiveConcurrencyLimiterSettings ConcurrencyLimiter);

    public sealed record GoogleEffectiveTimeoutsSettings(
        TimeSpan DefaultRequestTimeout,
        TimeSpan CredentialAcquisitionTimeout,
        TimeSpan MetadataServerTimeout,
        TimeSpan HealthCheckTimeout,
        TimeSpan ShutdownGracePeriod);

    public sealed record GoogleEffectiveGrpcTransportSettings(
        GoogleGrpcAdapter Adapter,
        bool EnableChannelPooling,
        bool EnableRetries,
        TimeSpan? KeepAliveTime,
        TimeSpan? KeepAliveTimeout,
        int? MaxReceiveMessageSizeBytes,
        int? MaxSendMessageSizeBytes);

    public sealed record GoogleEffectiveRestTransportSettings(
        GoogleRestAdapter Adapter,
        Uri? BaseUri,
        TimeSpan? HttpClientTimeout,
        bool GZipEnabled,
        uint MaxUrlLength,
        bool ValidateParameters);

    public sealed record GoogleEffectiveCachingSettings(
        bool Enabled,
        TimeSpan? DefaultTtl,
        int? MaxEntries,
        bool SlidingExpiration,
        TimeSpan? AbsoluteExpiration);

    public sealed record GoogleEffectiveHealthCheckSettings(
        GoogleHealthCheckMode Mode,
        TimeSpan Interval,
        int FailureThreshold);

    public sealed record GoogleEffectiveEndpointSecuritySettings(
        bool EnforceAllowedHosts,
        FrozenSet<string> GloballyAllowedHosts,
        FrozenSet<int> AllowedPorts,
        bool RejectIpLiterals,
        bool RejectPrivateRanges,
        bool AllowRegionalEndpoints,
        bool AllowSandboxEndpoints,
        bool AllowChinaEndpoints);

    public sealed record GoogleEffectiveSecuritySettings(
        bool RequireHttps,
        bool AllowInsecureLocalEndpoints,
        GoogleEffectiveEndpointSecuritySettings EndpointPolicy,
        GoogleCredentialFileSecurityOptions CredentialFilePolicy);

    public sealed record GoogleEffectiveDefaultsSettings(
        string? ProjectId,
        string? UniverseDomain,
        string? QuotaProjectId,
        string? Region,
        string? Location,
        GoogleTransportMode Transport,
        string? ApplicationName,
        TimeSpan? AcquisitionTimeout,
        TimeSpan? RequestTimeout,
        GoogleEffectiveCachingSettings? DefaultCaching,
        FrozenDictionary<string, string> ApplicationLabels);

    public sealed record GoogleEffectiveClientSettings(
        string? ApplicationName,
        string? Endpoint,
        string? UniverseDomain,
        string? QuotaProjectId,
        GoogleTransportMode Transport,
        bool UseJwtAccessWithScopes,
        GoogleEffectiveGrpcTransportSettings Grpc,
        GoogleEffectiveRestTransportSettings Rest);

    public sealed record GoogleEffectiveTelemetrySettings(
        bool EnableMetrics,
        bool EnableTracing,
        bool EnableOtelLogging,
        bool ParentBased,
        GoogleSamplingType RootSamplingType,
        double RootSamplingRatio,
        string ServiceName,
        string ServiceVersion,
        FrozenDictionary<string, string> ResourceAttributes);

    public sealed record GoogleEffectiveQuotaSettings(
        string? DefaultQuotaProjectId,
        bool EnableQuotaProjectOverride);

    public sealed record GoogleEffectiveServiceSettings(
        string ServiceName,
        bool Enabled,
        string? ProjectId,
        string? Region,
        string? Location,
        string? QuotaProjectId,
        string? Endpoint,
        GoogleTransportMode Transport,
        GoogleEffectiveGrpcTransportSettings Grpc,
        GoogleEffectiveRestTransportSettings Rest,
        GoogleEffectiveRetrySettings Retry,
        GoogleEffectiveTimeoutsSettings Timeouts,
        GoogleEffectiveResilienceSettings Resilience,
        GoogleEffectiveCachingSettings Caching,
        GoogleEffectiveHealthCheckSettings HealthCheck,
        GoogleServiceFailurePolicy FailurePolicy,
        TimeSpan RequestTimeout,
        FrozenSet<string> KnownHosts);

    public sealed record GoogleEffectiveServicesSettings(FrozenDictionary<string, GoogleEffectiveServiceSettings> Services)
    {
        public GoogleEffectiveServiceSettings this[string serviceName] => Services[serviceName];
    }

    public sealed record GoogleEffectiveGoogleCloudSettings(
        bool Enabled,
        string? DeploymentLabel,
        GoogleDeploymentEnvironment Environment,
        GoogleEffectiveDefaultsSettings Defaults,
        GoogleCredentialSource CredentialSource,
        GoogleEffectiveClientSettings Client,
        GoogleEffectiveSecuritySettings Security,
        GoogleEffectiveRetrySettings Retry,
        GoogleEffectiveTimeoutsSettings Timeouts,
        GoogleEffectiveResilienceSettings Resilience,
        GoogleEffectiveTelemetrySettings Telemetry,
        GoogleEffectiveQuotaSettings Quota,
        GoogleValidationOptions Validation,
        GoogleKillSwitchOptions KillSwitch,
        GoogleEffectiveServicesSettings Services);
}
