using System.Collections.Frozen;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{
    // =================================================================================================
    // Region: Effective Runtime Settings / Precedence Resolution
    // =================================================================================================

    internal sealed record GoogleEffectiveRetrySettings(
        bool Enabled,
        int MaxRetries,
        TimeSpan InitialBackoff,
        TimeSpan MaxBackoff,
        double JitterRatio,
        bool RespectRetryAfter);

    internal sealed record GoogleEffectiveCircuitBreakerSettings(
        bool Enabled,
        double FailureRatio,
        int MinimumThroughput,
        TimeSpan SamplingWindowDuration,
        TimeSpan BreakDuration);

    internal sealed record GoogleEffectiveRateLimiterSettings(
        bool Enabled,
        GoogleRateLimiterStrategy Strategy,
        int PermitLimit,
        TimeSpan Window,
        int QueueLimit);

    internal sealed record GoogleEffectiveConcurrencyLimiterSettings(
        bool Enabled,
        int MaxParallelization,
        int MaxQueuedActions);

    internal sealed record GoogleEffectiveResilienceSettings(
        GoogleEffectiveCircuitBreakerSettings CircuitBreaker,
        GoogleEffectiveRateLimiterSettings RateLimiter,
        GoogleEffectiveConcurrencyLimiterSettings ConcurrencyLimiter);

    internal sealed record GoogleEffectiveTimeoutsSettings(
        TimeSpan DefaultRequestTimeout,
        TimeSpan CredentialAcquisitionTimeout,
        TimeSpan MetadataServerTimeout,
        TimeSpan HealthCheckTimeout,
        TimeSpan ShutdownGracePeriod);

    internal sealed record GoogleEffectiveGrpcTransportSettings(
        GoogleGrpcAdapter Adapter,
        bool EnableChannelPooling,
        bool EnableRetries,
        TimeSpan? KeepAliveTime,
        TimeSpan? KeepAliveTimeout,
        int? MaxReceiveMessageSizeBytes,
        int? MaxSendMessageSizeBytes);

    internal sealed record GoogleEffectiveRestTransportSettings(
        GoogleRestAdapter Adapter,
        Uri? BaseUri,
        TimeSpan? HttpClientTimeout,
        bool GZipEnabled,
        uint MaxUrlLength,
        bool ValidateParameters);

    internal sealed record GoogleEffectiveCachingSettings(
        bool Enabled,
        TimeSpan? DefaultTtl,
        int? MaxEntries,
        bool SlidingExpiration,
        TimeSpan? AbsoluteExpiration);

    internal sealed record GoogleEffectiveHealthCheckSettings(
        GoogleHealthCheckMode Mode,
        TimeSpan Interval,
        int FailureThreshold);

    internal sealed record GoogleEffectiveEndpointSecuritySettings(
        bool EnforceAllowedHosts,
        FrozenSet<string> GloballyAllowedHosts,
        FrozenSet<int> AllowedPorts,
        bool RejectIpLiterals,
        bool RejectPrivateRanges,
        bool AllowRegionalEndpoints,
        bool AllowSandboxEndpoints,
        bool AllowChinaEndpoints);

    internal sealed record GoogleEffectiveSecuritySettings(
        bool RequireHttps,
        bool AllowInsecureLocalEndpoints,
        GoogleEffectiveEndpointSecuritySettings EndpointPolicy,
        GoogleCredentialFileSecurityOptions CredentialFilePolicy);

    internal sealed record GoogleEffectiveDefaultsSettings(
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

    internal sealed record GoogleEffectiveClientSettings(
        string? ApplicationName,
        string? Endpoint,
        string? UniverseDomain,
        string? QuotaProjectId,
        GoogleTransportMode Transport,
        bool UseJwtAccessWithScopes,
        GoogleEffectiveGrpcTransportSettings Grpc,
        GoogleEffectiveRestTransportSettings Rest);

    internal sealed record GoogleEffectiveTelemetrySettings(
        bool EnableMetrics,
        bool EnableTracing,
        bool EnableOtelLogging,
        bool ParentBased,
        GoogleSamplingType RootSamplingType,
        double RootSamplingRatio,
        string ServiceName,
        string ServiceVersion,
        FrozenDictionary<string, string> ResourceAttributes);

    internal sealed record GoogleEffectiveQuotaSettings(
        string? DefaultQuotaProjectId,
        bool EnableQuotaProjectOverride);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ServiceName"></param>
    /// <param name="Enabled"></param>
    /// <param name="ProjectId"></param>
    /// <param name="Region"></param>
    /// <param name="Location"></param>
    /// <param name="QuotaProjectId"></param>
    /// <param name="Endpoint"></param>
    /// <param name="Transport"></param>
    /// <param name="Grpc"></param>
    /// <param name="Rest"></param>
    /// <param name="Retry"></param>
    /// <param name="Timeouts"></param>
    /// <param name="Resilience"></param>
    /// <param name="Caching"></param>
    /// <param name="HealthCheck"></param>
    /// <param name="FailurePolicy"></param>
    /// <param name="RequestTimeout"></param>
    /// <param name="KnownHosts"></param>
    internal sealed record GoogleEffectiveServiceSettings(
        string ServiceName,
        bool Enabled,
        string? ProjectId,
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

    internal sealed record GoogleEffectiveServicesSettings(FrozenDictionary<string, GoogleEffectiveServiceSettings> Services)
    {
        public GoogleEffectiveServiceSettings this[string serviceName] => Services[serviceName];
    }

    internal sealed record GoogleEffectiveGoogleCloudSettings(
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
