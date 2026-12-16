using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions.OptionsService
{

    internal sealed class GoogleOptionsResolver : IGoogleOptionsResolver
    {
        public static GoogleEffectiveGoogleCloudSettings Resolve(GoogleCloudOptions root)
        {
            ArgumentNullException.ThrowIfNull(root);

            GoogleTransportMode transport = root.ClientOptions.Transport != GoogleTransportMode.Auto
                ? root.ClientOptions.Transport
                : (root.DefaultsOptions.Transport ?? GoogleTransportMode.Auto);

            GoogleEffectiveGrpcTransportSettings grpc = ToEffectiveGrpc(root.NetworkOptions.GrpcTransportOptions);
            GoogleEffectiveRestTransportSettings rest = ToEffectiveRest(root.NetworkOptions.RestTransportOptions);
            GoogleEffectiveRetrySettings retry = ToEffectiveRetry(root.RetryOptions);
            GoogleEffectiveTimeoutsSettings timeouts = ToEffectiveTimeouts(root.TimeoutsOptions);
            GoogleEffectiveResilienceSettings resilience = ToEffectiveResilience(root.ResilienceOptions);
            GoogleEffectiveCachingSettings? defaultCaching = root.DefaultsOptions.DefaultCachingOptions is null ? null : ToEffectiveCaching(root.DefaultsOptions.DefaultCachingOptions);

            GoogleEffectiveDefaultsSettings defaults = new(
                root.DefaultsOptions.ProjectId,
                root.DefaultsOptions.UniverseDomain,
                root.DefaultsOptions.QuotaProjectId,
                root.DefaultsOptions.Region,
                root.DefaultsOptions.Location,
                transport,
                root.ClientOptions.ApplicationName ?? root.DefaultsOptions.ApplicationName,
                root.AuthenticationOptions.AcquisitionTimeout ?? root.DefaultsOptions.AcquisitionTimeout ?? root.TimeoutsOptions.CredentialAcquisitionTimeout,
                root.DefaultsOptions.RequestTimeout ?? root.TimeoutsOptions.DefaultRequestTimeout,
                defaultCaching,
                Freeze(root.DefaultsOptions.ApplicationLabels));

            string? quotaProject = root.QuotaOptions.EnableQuotaProjectOverride
                ? root.ClientOptions.QuotaProjectId ?? root.QuotaOptions.DefaultQuotaProjectId ?? root.DefaultsOptions.QuotaProjectId
                : root.DefaultsOptions.QuotaProjectId;

            GoogleEffectiveClientSettings client = new(
                root.ClientOptions.ApplicationName ?? root.DefaultsOptions.ApplicationName,
                root.ClientOptions.Endpoint,
                root.ClientOptions.UniverseDomain ?? root.AuthenticationOptions.UniverseDomainOverride ?? root.DefaultsOptions.UniverseDomain,
                quotaProject,
                transport,
                root.ClientOptions.UseJwtAccessWithScopes ?? root.AuthenticationOptions.ServiceAccountOptions.UseJwtAccessWithScopes,
                grpc,
                rest);

            GoogleEffectiveTelemetrySettings telemetry = new(
                root.TelemetryOptions.EnableMetrics,
                root.TelemetryOptions.EnableTracing,
                root.TelemetryOptions.EnableOtelLogging,
                root.TelemetryOptions.SamplingOptions.ParentBased,
                root.TelemetryOptions.SamplingOptions.RootSamplingType,
                root.TelemetryOptions.SamplingOptions.RootSamplingRatio,
                root.TelemetryOptions.ServiceName ?? client.ApplicationName ?? "OVIAXON.Google",
                root.TelemetryOptions.ServiceVersion ?? "unknown",
                Freeze(root.TelemetryOptions.ResourceAttributes));

            Dictionary<string, GoogleEffectiveServiceSettings> services = new(StringComparer.OrdinalIgnoreCase)
            {
                [nameof(GoogleSecretsManagerOptions)] = ResolveService(root.ServicesManagers.SecretsManagerOptions, nameof(GoogleSecretsManagerOptions), root, client, defaults),
                [nameof(GoogleParameterManagerOptions)] = ResolveService(root.ServicesManagers.ParameterManagerOptions, nameof(GoogleParameterManagerOptions), root, client, defaults),
                [nameof(GoogleKeysManagerOptions)] = ResolveService(root.ServicesManagers.KeysManagerOptions, nameof(GoogleKeysManagerOptions), root, client, defaults),
                [nameof(GoogleCertificatesManagerOptions)] = ResolveService(root.ServicesManagers.CertificatesManagerOptions, nameof(GoogleCertificatesManagerOptions), root, client, defaults),
                [nameof(GoogleStorageManagerOptions)] = ResolveService(root.ServicesManagers.StorageManagerOptions, nameof(GoogleStorageManagerOptions), root, client, defaults),
                [nameof(GoogleFirestoreManagerOptions)] = ResolveService(root.ServicesManagers.FirestoreManagerOptions, nameof(GoogleFirestoreManagerOptions), root, client, defaults),
                [nameof(GoogleDatastoreManagerOptions)] = ResolveService(root.ServicesManagers.DatastoreManagerOptions, nameof(GoogleDatastoreManagerOptions), root, client, defaults),
                [nameof(GoogleCloudTasksManagerOptions)] = ResolveService(root.ServicesManagers.CloudTasksManagerOptions, nameof(GoogleCloudTasksManagerOptions), root, client, defaults),
                [nameof(GooglePubSubManagerOptions)] = ResolveService(root.ServicesManagers.PubSubManagerOptions, nameof(GooglePubSubManagerOptions), root, client, defaults),
                [nameof(GoogleIamCredentialsManagerOptions)] = ResolveService(root.ServicesManagers.IamCredentialsManagerOptions, nameof(GoogleIamCredentialsManagerOptions), root, client, defaults),
                [nameof(GoogleSecurityCommandCenterManagerOptions)] = ResolveService(root.ServicesManagers.SecurityCommandCenterManagerOptions, nameof(GoogleSecurityCommandCenterManagerOptions), root, client, defaults),
                [nameof(GoogleMonitoringManagerOptions)] = ResolveService(root.ServicesManagers.MonitoringManagerOptions, nameof(GoogleMonitoringManagerOptions), root, client, defaults),
                [nameof(GoogleComputeManagerOptions)] = ResolveService(root.ServicesManagers.ComputeManagerOptions, nameof(GoogleComputeManagerOptions), root, client, defaults),
                [nameof(GoogleNetworksManagerOptions)] = ResolveService(root.ServicesManagers.NetworksManagerOptions, nameof(GoogleNetworksManagerOptions), root, client, defaults),
                [nameof(GoogleResourceManagerOptions)] = ResolveService(root.ServicesManagers.ResourceManagerOptions, nameof(GoogleResourceManagerOptions), root, client, defaults)
            };

            return new GoogleEffectiveGoogleCloudSettings(
                root.Enabled,
                root.DeploymentLabel,
                root.Environment,
                defaults,
                root.AuthenticationOptions.Source,
                client,
                ToEffectiveSecurity(root.SecurityOptions),
                retry,
                timeouts,
                resilience,
                telemetry,
                new GoogleEffectiveQuotaSettings(root.DefaultsOptions.QuotaProjectId, root.QuotaOptions.EnableQuotaProjectOverride),
                root.ValidationOptions,
                root.KillSwitchOptions,
                new GoogleEffectiveServicesSettings(services.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase)));
        }

        private static GoogleEffectiveServiceSettings ResolveService(
            GoogleServiceOptionsBase service,
            string serviceName,
            GoogleCloudOptions root,
            GoogleEffectiveClientSettings client,
            GoogleEffectiveDefaultsSettings defaults)
        {
            GoogleGrpcTransportOptions grpcRoot = root.NetworkOptions.GrpcTransportOptions;
            GoogleRestTransportOptions restRoot = root.NetworkOptions.RestTransportOptions;
            GoogleRetryOptions retryRoot = root.RetryOptions;
            GoogleTimeoutsOptions timeoutRoot = root.TimeoutsOptions;
            GoogleResilienceOptions resilienceRoot = root.ResilienceOptions;
            GoogleCachingOptions cachingRoot = defaults.DefaultCaching is null ? new GoogleCachingOptions() : FromEffectiveCaching(defaults.DefaultCaching);
            GoogleHealthCheckOptions healthRoot = new();

            return new GoogleEffectiveServiceSettings(
                serviceName,
                service.Enabled,
                service.ProjectIdOverride ?? defaults.ProjectId,
                service.LocationOverride ?? defaults.Location,
                service.QuotaProjectIdOverride ?? client.QuotaProjectId,
                service.ServiceEndpointOptions.Endpoint ?? client.Endpoint,
                service.TransportOverride ?? client.Transport,
                ToEffectiveGrpc(MergeGrpc(grpcRoot, service.GrpcTransportOverrideOptions)),
                ToEffectiveRest(MergeRest(restRoot, service.RestTransportOverrideOptions)),
                ToEffectiveRetry(MergeRetry(retryRoot, service.RetryOverrideOptions)),
                ToEffectiveTimeouts(MergeTimeouts(timeoutRoot, service.TimeoutsOverrideOptions)),
                ToEffectiveResilience(MergeResilience(resilienceRoot, service.ResilienceOverrideOptions)),
                ToEffectiveCaching(MergeCaching(cachingRoot, service.CachingOverrideOptions)),
                ToEffectiveHealth(MergeHealth(healthRoot, service.HealthCheckOverrideOptions)),
                service.FailurePolicy,
                service.TimeoutsOverrideOptions?.DefaultRequestTimeout ?? defaults.RequestTimeout ?? timeoutRoot.DefaultRequestTimeout,
                GoogleManagedServiceHostRegistry.GetHosts(serviceName));
        }

        public GoogleCredentialFileSecurityOptions ResolveFileSecurity(
            GoogleCloudOptions root,
            GoogleCredentialFileSecurityOptions? serviceLevel)
        {
            var rootSecurity = root.SecurityOptions.CredentialFileSecurityPolicyOptions;

            if (serviceLevel is null)
                return rootSecurity;

            // Service-level overrides root, but inherits missing values.
            // Since GoogleCredentialFileSecurityOptions has non-nullable defaults,
            // we implement a "clone and overlay" strategy using records — or manual copy.
            return new GoogleCredentialFileSecurityOptions
            {
                RequireAbsolutePath = serviceLevel.RequireAbsolutePath,
                RequireExistingFile = serviceLevel.RequireExistingFile,
                RequireRegularFile = serviceLevel.RequireRegularFile,
                RejectDirectoryTraversal = serviceLevel.RejectDirectoryTraversal,
                RejectSymlinks = serviceLevel.RejectSymlinks,
                AllowedDirectories = serviceLevel.AllowedDirectories.Count > 0
                    ? serviceLevel.AllowedDirectories
                    : rootSecurity.AllowedDirectories,
                MaxFileSizeBytes = serviceLevel.MaxFileSizeBytes ?? rootSecurity.MaxFileSizeBytes,
                ValidateJsonContent = serviceLevel.ValidateJsonContent,
                RequireReadOnlyFile = serviceLevel.RequireReadOnlyFile,
                RequireOwnerOnlyPermissions = serviceLevel.RequireOwnerOnlyPermissions
            };
        }

        private static GoogleGrpcTransportOptions MergeGrpc(GoogleGrpcTransportOptions root, GoogleGrpcTransportOverrideOptions? o) => new()
        {
            Adapter = o?.Adapter ?? root.Adapter,
            EnableChannelPooling = o?.EnableChannelPooling ?? root.EnableChannelPooling,
            EnableRetries = o?.EnableRetries ?? root.EnableRetries,
            KeepAliveTime = o?.KeepAliveTime ?? root.KeepAliveTime,
            KeepAliveTimeout = o?.KeepAliveTimeout ?? root.KeepAliveTimeout,
            MaxReceiveMessageSizeBytes = o?.MaxReceiveMessageSizeBytes ?? root.MaxReceiveMessageSizeBytes,
            MaxSendMessageSizeBytes = o?.MaxSendMessageSizeBytes ?? root.MaxSendMessageSizeBytes
        };

        private static GoogleRestTransportOptions MergeRest(GoogleRestTransportOptions root, GoogleRestTransportOverrideOptions? o) => new()
        {
            Adapter = o?.Adapter ?? root.Adapter,
            BaseUri = o?.BaseUri ?? root.BaseUri,
            HttpClientTimeout = o?.HttpClientTimeout ?? root.HttpClientTimeout,
            GZipEnabled = o?.GZipEnabled ?? root.GZipEnabled,
            MaxUrlLength = o?.MaxUrlLength ?? root.MaxUrlLength,
            ValidateParameters = o?.ValidateParameters ?? root.ValidateParameters
        };

        private static GoogleRetryOptions MergeRetry(GoogleRetryOptions root, GoogleRetryOverrideOptions? o) => new()
        {
            Enabled = o?.Enabled ?? root.Enabled,
            OverrideServiceDefaults = o?.OverrideServiceDefaults ?? root.OverrideServiceDefaults,
            MaxRetries = o?.MaxRetries ?? root.MaxRetries,
            InitialDelay = o?.InitialBackoff ?? root.InitialDelay,
            MaxDelay = o?.MaxBackoff ?? root.MaxDelay,
            JitterRatio = o?.JitterRatio ?? root.JitterRatio,
            RespectRetryAfter = o?.RespectRetryAfter ?? root.RespectRetryAfter
        };

        private static GoogleTimeoutsOptions MergeTimeouts(GoogleTimeoutsOptions root, GoogleTimeoutsOverrideOptions? o) => new()
        {
            DefaultRequestTimeout = o?.DefaultRequestTimeout ?? root.DefaultRequestTimeout,
            CredentialAcquisitionTimeout = o?.CredentialAcquisitionTimeout ?? root.CredentialAcquisitionTimeout,
            MetadataServerTimeout = o?.MetadataServerTimeout ?? root.MetadataServerTimeout,
            HealthCheckTimeout = o?.HealthCheckTimeout ?? root.HealthCheckTimeout,
            ShutdownGracePeriod = o?.ShutdownGracePeriod ?? root.ShutdownGracePeriod
        };

        private static GoogleResilienceOptions MergeResilience(GoogleResilienceOptions root, GoogleResilienceOverrideOptions? o)
        {
            return new GoogleResilienceOptions
            {
                CircuitBreakerOptions = new GoogleCircuitBreakerOptions
                {
                    Enabled = o?.CircuitBreakerOverrideOptions?.Enabled ?? root.CircuitBreakerOptions.Enabled,
                    FailureRatio = o?.CircuitBreakerOverrideOptions?.FailureRatio ?? root.CircuitBreakerOptions.FailureRatio,
                    MinimumThroughput = o?.CircuitBreakerOverrideOptions?.MinimumThroughput ?? root.CircuitBreakerOptions.MinimumThroughput,
                    SamplingWindowDuration = o?.CircuitBreakerOverrideOptions?.SamplingWindowDuration ?? root.CircuitBreakerOptions.SamplingWindowDuration,
                    BreakDuration = o?.CircuitBreakerOverrideOptions?.BreakDuration ?? root.CircuitBreakerOptions.BreakDuration
                },
                RateLimiterOptions = new GoogleRateLimiterOptions
                {
                    Enabled = o?.RateLimiterOverrideOptions?.Enabled ?? root.RateLimiterOptions.Enabled,
                    Strategy = o?.RateLimiterOverrideOptions?.Strategy ?? root.RateLimiterOptions.Strategy,
                    PermitLimit = o?.RateLimiterOverrideOptions?.PermitLimit ?? root.RateLimiterOptions.PermitLimit,
                    Window = o?.RateLimiterOverrideOptions?.Window ?? root.RateLimiterOptions.Window,
                    QueueLimit = o?.RateLimiterOverrideOptions?.QueueLimit ?? root.RateLimiterOptions.QueueLimit
                },
                ConcurrencyLimiterOptions = new GoogleConcurrencyLimiterOptions
                {
                    Enabled = o?.ConcurrencyLimiterOverrideOptions?.Enabled ?? root.ConcurrencyLimiterOptions.Enabled,
                    MaxParallelizationConcurrentRequests = o?.ConcurrencyLimiterOverrideOptions?.MaxParallelizationConcurrentRequests ?? root.ConcurrencyLimiterOptions.MaxParallelizationConcurrentRequests,
                    MaxQueuedActionsRequests = o?.ConcurrencyLimiterOverrideOptions?.MaxQueuedActionsRequests ?? root.ConcurrencyLimiterOptions.MaxQueuedActionsRequests
                }
            };
        }

        private static GoogleCachingOptions MergeCaching(GoogleCachingOptions root, GoogleCachingOverrideOptions? o) => new()
        {
            Enabled = o?.Enabled ?? root.Enabled,
            DefaultTtl = o?.DefaultTtl ?? root.DefaultTtl,
            MaxEntries = o?.MaxEntries ?? root.MaxEntries,
            SlidingExpiration = o?.SlidingExpiration ?? root.SlidingExpiration,
            AbsoluteExpiration = o?.AbsoluteExpiration ?? root.AbsoluteExpiration
        };

        private static GoogleHealthCheckOptions MergeHealth(GoogleHealthCheckOptions root, GoogleHealthCheckOverrideOptions? o) => new()
        {
            Mode = o?.Mode ?? root.Mode,
            Interval = o?.Interval ?? root.Interval,
            FailureThreshold = o?.FailureThreshold ?? root.FailureThreshold
        };

        private static GoogleEffectiveRetrySettings ToEffectiveRetry(GoogleRetryOptions o) =>
            new(o.Enabled, o.MaxRetries, o.InitialDelay, o.MaxDelay, o.JitterRatio, o.RespectRetryAfter);

        private static GoogleEffectiveTimeoutsSettings ToEffectiveTimeouts(GoogleTimeoutsOptions o) =>
            new(o.DefaultRequestTimeout, o.CredentialAcquisitionTimeout, o.MetadataServerTimeout, o.HealthCheckTimeout, o.ShutdownGracePeriod);

        private static GoogleEffectiveGrpcTransportSettings ToEffectiveGrpc(GoogleGrpcTransportOptions o) =>
            new(o.Adapter ?? GoogleGrpcAdapter.Auto, o.EnableChannelPooling, o.EnableRetries, o.KeepAliveTime, o.KeepAliveTimeout, o.MaxReceiveMessageSizeBytes, o.MaxSendMessageSizeBytes);

        private static GoogleEffectiveRestTransportSettings ToEffectiveRest(GoogleRestTransportOptions o) =>
            new(o.Adapter ?? GoogleRestAdapter.Auto, o.BaseUri, o.HttpClientTimeout, o.GZipEnabled, o.MaxUrlLength, o.ValidateParameters);

        private static GoogleEffectiveResilienceSettings ToEffectiveResilience(GoogleResilienceOptions o) =>
            new(new GoogleEffectiveCircuitBreakerSettings(o.CircuitBreakerOptions.Enabled, o.CircuitBreakerOptions.FailureRatio, o.CircuitBreakerOptions.MinimumThroughput, o.CircuitBreakerOptions.SamplingWindowDuration, o.CircuitBreakerOptions.BreakDuration),
                new GoogleEffectiveRateLimiterSettings(o.RateLimiterOptions.Enabled, o.RateLimiterOptions.Strategy, o.RateLimiterOptions.PermitLimit, o.RateLimiterOptions.Window, o.RateLimiterOptions.QueueLimit),
                new GoogleEffectiveConcurrencyLimiterSettings(o.ConcurrencyLimiterOptions.Enabled, o.ConcurrencyLimiterOptions.MaxParallelizationConcurrentRequests, o.ConcurrencyLimiterOptions.MaxQueuedActionsRequests));

        private static GoogleEffectiveCachingSettings ToEffectiveCaching(GoogleCachingOptions o) =>
            new(o.Enabled, o.DefaultTtl, o.MaxEntries, o.SlidingExpiration, o.AbsoluteExpiration);

        private static GoogleEffectiveHealthCheckSettings ToEffectiveHealth(GoogleHealthCheckOptions o) =>
            new(o.Mode, o.Interval, o.FailureThreshold);

        private static GoogleEffectiveSecuritySettings ToEffectiveSecurity(GoogleSecurityOptions o) =>
            new(o.RequireHttps, o.AllowInsecureLocalEndpoints,
                new GoogleEffectiveEndpointSecuritySettings(o.EndpointSecurityPolicyOptions.EnforceAllowedHosts,
                    o.EndpointSecurityPolicyOptions.GloballyAllowedHosts.ToFrozenSet(StringComparer.OrdinalIgnoreCase),
                    o.EndpointSecurityPolicyOptions.AllowedPorts.ToFrozenSet(), o.EndpointSecurityPolicyOptions.RejectIpLiterals,
                    o.EndpointSecurityPolicyOptions.RejectPrivateRanges, o.EndpointSecurityPolicyOptions.AllowRegionalEndpoints,
                    o.EndpointSecurityPolicyOptions.AllowSandboxEndpoints, o.EndpointSecurityPolicyOptions.AllowChinaEndpoints),
                o.CredentialFileSecurityPolicyOptions);

        private static GoogleCachingOptions FromEffectiveCaching(GoogleEffectiveCachingSettings o) => new()
        {
            Enabled = o.Enabled,
            DefaultTtl = o.DefaultTtl,
            MaxEntries = o.MaxEntries,
            SlidingExpiration = o.SlidingExpiration,
            AbsoluteExpiration = o.AbsoluteExpiration
        };

        private static FrozenDictionary<string, string> Freeze(Dictionary<string, string> values) =>
            values.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    }

}
