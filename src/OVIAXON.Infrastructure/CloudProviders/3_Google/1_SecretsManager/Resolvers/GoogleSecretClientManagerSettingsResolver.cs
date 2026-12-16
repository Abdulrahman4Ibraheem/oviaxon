using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using Amazon.Runtime.Internal.Util;
using NetTopologySuite.Utilities;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal static class SecretsClientSettingsResolver
    {
        // ── قيم افتراضية خاصة بالأسرار حين لا يحددها أحد ──
        private const int DefaultMaxConcurrentRequests = 32;
        private const int DefaultMaxBatchSize = 1000;
        private const int DefaultMaxBatchConcurrency = 16;
        private const int DefaultMaxRegionalClients = 16;
        private const int DefaultRateLimiterPermitLimit = 100;
        private const int DefaultRateLimiterQueueLimit = 0;
        private const GoogleRateLimiterStrategy DefaultRateLimiterStrategy = GoogleRateLimiterStrategy.SlidingWindow;

        private static readonly TimeSpan DefaultMaxQueueWait = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan DefaultRequestTimeout = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan DefaultShutdownGracePeriod = TimeSpan.FromSeconds(10);
        private static readonly TimeSpan DefaultRateLimiterWindow = TimeSpan.FromSeconds(1);

        private static readonly FrozenDictionary<string, string> EmptyLabels = FrozenDictionary<string, string>.Empty;

        // ═══════════════════════════════════════════════════════════════
        //  Resolve
        // ═══════════════════════════════════════════════════════════════

        public static GoogleSecretsClientManagerSettings Resolve(GoogleCloudOptions cloudOptions)
        {
            ArgumentNullException.ThrowIfNull(cloudOptions);

            var secretsManagerOptions = cloudOptions.ServicesManagers?.SecretsManagerOptions;

            if (secretsManagerOptions is null || !secretsManagerOptions.Enabled)
                return ResolveDisabled(secretsManagerOptions);

            var defaultsOptions = cloudOptions.DefaultsOptions;
            var tuningOptions = secretsManagerOptions.SecretManagerTuningOptions
                ?? throw new InvalidOperationException(
                    "SecretManagerTuningOptions is required when the service is enabled.");

            var timeoutsOverride = secretsManagerOptions.TimeoutsOverrideOptions;
            var concurrencyOverride = secretsManagerOptions.ResilienceOverrideOptions?.ConcurrencyLimiterOverrideOptions;
            var rateLimiterOverride = secretsManagerOptions.ResilienceOverrideOptions?.RateLimiterOverrideOptions;
            var rateLimiterGlobal = cloudOptions.ResilienceOptions?.RateLimiterOptions;
            var batchOverride = secretsManagerOptions.BatchOverrideOptions;
            var endpointOptions = secretsManagerOptions.ServiceEndpointOptions;

            var defaultProject = Pick(secretsManagerOptions.ProjectIdOverride, defaultsOptions?.ProjectId);
            var defaultLocation = GoogleSecretsEndpoints.NormalizeLocation(Pick(secretsManagerOptions.LocationOverride));
            var maxConcurrentRequests = ResolveMaxConcurrentRequests(concurrencyOverride);

            var settings = new GoogleSecretsClientManagerSettings
            {
                // ── السياسة ──
                AccessMode = secretsManagerOptions.AccessMode,

                // ── النطاق ──
                DefaultProjectId = defaultProject,
                AllowedProjects = ResolveAllowedProjects(secretsManagerOptions.AllowedProjects, defaultProject),
                DefaultLocationId = defaultLocation,
                AllowedLocations = ResolveAllowedLocations(secretsManagerOptions.AllowedLocations, defaultLocation),
                UniverseDomain = Pick(cloudOptions.ClientOptions?.UniverseDomain,
                                      defaultsOptions?.UniverseDomain,
                                      cloudOptions.AuthenticationOptions?.UniverseDomainOverride),
                QuotaProjectId = Pick(secretsManagerOptions.QuotaProjectIdOverride,
                                      cloudOptions.ClientOptions?.QuotaProjectId,
                                      defaultsOptions?.QuotaProjectId,
                                      cloudOptions.QuotaOptions?.DefaultQuotaProjectId),

                // ── التزامن والمهل ──
                MaxConcurrentRequests = maxConcurrentRequests,
                MaxQueueWait = concurrencyOverride?.MaxQueueWait ?? DefaultMaxQueueWait,
                RequestTimeout = timeoutsOverride?.DefaultRequestTimeout
                              ?? defaultsOptions?.RequestTimeout
                              ?? DefaultRequestTimeout,
                CleanupTimeout = tuningOptions.CleanupTimeout,
                ShutdownGracePeriod = timeoutsOverride?.ShutdownGracePeriod ?? DefaultShutdownGracePeriod,

                // ── محدد المعدّل: الخدمة ثم العام ثم القيمة الثابتة ──
                RateLimiterEnabled = rateLimiterOverride?.Enabled ?? rateLimiterGlobal?.Enabled ?? false,
                RateLimiterStrategy = rateLimiterOverride?.Strategy ?? rateLimiterGlobal?.Strategy ?? DefaultRateLimiterStrategy,
                RateLimiterPermitLimit = rateLimiterOverride?.PermitLimit ?? rateLimiterGlobal?.PermitLimit ?? DefaultRateLimiterPermitLimit,
                RateLimiterWindow = rateLimiterOverride?.Window ?? rateLimiterGlobal?.Window ?? DefaultRateLimiterWindow,
                RateLimiterQueueLimit = rateLimiterOverride?.QueueLimit ?? rateLimiterGlobal?.QueueLimit ?? DefaultRateLimiterQueueLimit,

                // ── الدفعات والعملاء ──
                MaxBatchSize = batchOverride?.MaxBatchSize ?? DefaultMaxBatchSize,
                // الافتراضي لا يتجاوز التزامن الكلي؛ القيمة الصريحة يتحقق منها Validate
                MaxBatchConcurrency = batchOverride?.MaxBatchConcurrency ?? Math.Min(DefaultMaxBatchConcurrency, maxConcurrentRequests),
                MaxRegionalClients = secretsManagerOptions.MaxRegionalClients ?? DefaultMaxRegionalClients,

                // ── السلوك ──
                VerifyPayloadChecksum = tuningOptions.VerifyPayloadChecksum,
                MaxConflictRetries = tuningOptions.MaxConflictRetries,

                // ── سياسة الـ endpoint (SSRF) ──
                CustomEndpoint = endpointOptions?.Endpoint,
                AllowCustomEndpoint = endpointOptions?.AllowCustomEndpoint ?? false,
                AllowedCustomHosts = (endpointOptions?.AllowedCustomHosts ?? []).ToFrozenSet(StringComparer.OrdinalIgnoreCase),

                // ── الموارد المُنشأة ──
                ReplicationLocations = ResolveReplicationLocations(tuningOptions.ReplicationLocations),
                ApplicationLabels = ResolveApplicationLabels(defaultsOptions?.ApplicationLabels),
            };

            return settings.ValidateEnabled();
        }

        // ═══════════════════════════════════════════════════════════════
        //  Cache options
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// خيارات الكاش: تجاوز الخدمة ثم الافتراضي العام ثم قيمة ثابتة.
        /// يرجع null إن كانت الخدمة معطّلة أو كان الكاش معطّلاً (لا تسجّله في DI).
        /// </summary>
        public static GoogleSecretCacheOptions? ResolveCacheOptions(GoogleCloudOptions cloudOptions)
        {
            ArgumentNullException.ThrowIfNull(cloudOptions);

            var secretsOptions = cloudOptions.ServicesManagers?.SecretsManagerOptions;
            if (secretsOptions is null || !secretsOptions.Enabled)
                return null;

            var cachingOverride = secretsOptions.CachingOverrideOptions;
            var cachingDefault = cloudOptions.DefaultsOptions?.DefaultCachingOptions;

            if (!(cachingOverride?.Enabled ?? cachingDefault?.Enabled ?? true))
                return null;

            if (cachingOverride?.SlidingExpiration ?? cachingDefault?.SlidingExpiration ?? false)
                throw new InvalidOperationException(
                    "SlidingExpiration is not supported for secrets: it would keep a rotated secret alive indefinitely.");

            var options = new GoogleSecretCacheOptions
            {
                FreshFor = cachingOverride?.DefaultTtl ?? cachingDefault?.DefaultTtl ?? TimeSpan.FromSeconds(30),
                StaleFor = cachingOverride?.StaleTtl ?? cachingDefault?.StaleTtl ?? TimeSpan.FromMinutes(5),
                FailureBackoff = cachingOverride?.NegativeTtl ?? cachingDefault?.NegativeTtl ?? TimeSpan.FromSeconds(2),
                MaxEntries = cachingOverride?.MaxEntries ?? cachingDefault?.MaxEntries ?? 4096,
                WipeOnEvict = secretsOptions.SecretManagerTuningOptions?.WipeCachedSecretsOnEviction ?? false,
            };

            options.Validate();
            return options;
        }

        // ═══════════════════════════════════════════════════════════════
        //  Section resolvers
        // ═══════════════════════════════════════════════════════════════

        /// <summary>الخدمة معطّلة أو غائبة: Optional يعطي إعدادات معطّلة، وغير ذلك خطأ صريح.</summary>
        private static GoogleSecretsClientManagerSettings ResolveDisabled(GoogleSecretsManagerOptions? secretsOptions)
            => secretsOptions?.FailurePolicy == GoogleServiceFailurePolicy.Optional
                ? GoogleSecretsClientManagerSettings.Disabled
                : throw new InvalidOperationException(
                    "Google Secret Manager is required but it is null or not enabled.");

        /// <summary>
        /// limiter معطّل = بلا حدّ عملي (سقف الـ Settings). صفر أو سالب خطأ إعداد صريح لا تعطيل صامت.
        /// </summary>
        private static int ResolveMaxConcurrentRequests(GoogleConcurrencyLimiterOverrideOptions? concurrencyOverride)
        {
            if (concurrencyOverride?.Enabled == false)
                return GoogleSecretsClientManagerSettings.MaxAllowedConcurrentRequests;

            var value = concurrencyOverride?.MaxParallelizationConcurrentRequests ?? DefaultMaxConcurrentRequests;
            return value >= 1
                ? value
                : throw new InvalidOperationException(
                    $"ConcurrencyLimiter.MaxParallelizationConcurrentRequests must be >= 1 (got {value}); " +
                    "use Enabled=false to remove the limit.");
        }

        /// <summary>القائمة مطبّعة (Trim) مع إضافة الافتراضي إن وُجدت قائمة صريحة. فارغة = الافتراضي فقط.</summary>
        private static FrozenSet<string> ResolveAllowedProjects(string[]? configured, string? defaultProject)
        {
            var projects = new HashSet<string>(StringComparer.Ordinal);

            foreach (var p in configured ?? [])
                if (Pick(p) is { } project)
                    projects.Add(project);

            if (projects.Count > 0 && defaultProject is not null)
                projects.Add(defaultProject);   // الافتراضي مسموح دائماً

            return projects.ToFrozenSet(StringComparer.Ordinal);
        }


        /// <summary>"global" يُهمل، والافتراضي يُضاف دائماً.</summary>
        private static FrozenSet<string> ResolveAllowedLocations(string[]? configured, string? defaultLocation)
        {
            var locations = new HashSet<string>(StringComparer.Ordinal);

            foreach (var l in configured ?? [])
                if (GoogleSecretsEndpoints.NormalizeLocation(Pick(l)) is { } location)
                    locations.Add(location);

            if (defaultLocation is not null)
                locations.Add(defaultLocation);

            return locations.ToFrozenSet(StringComparer.Ordinal);
        }

        /// <summary>نسخة دفاعية: لا نشارك مصفوفة الخيارات القابلة للتعديل.</summary>
        private static IReadOnlyList<string> ResolveReplicationLocations(string[]? configured)
            => configured is { Length: > 0 }
                ? Array.AsReadOnly((string[])configured.Clone())
                : Array.Empty<string>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="labels"></param>
        /// <returns></returns>
        private static FrozenDictionary<string, string> ResolveApplicationLabels(Dictionary<string, string>? labels)
            => labels is { Count: > 0 }
                ? labels.ToFrozenDictionary(StringComparer.Ordinal)
                : EmptyLabels;

        // ═══════════════════════════════════════════════════════════════
        //  Pick — first-non-blank selector
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// أول قيمة غير فارغة بعد Trim. لا تخصيص عند null/فارغ/نظيف، وتخصيص واحد فقط عند الاقتطاع.
        /// تطهير المسافات يمنع حقن " admin " في فحوصات الهوية والإذن.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string? PickCore(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return null;

            var trimmed = value.AsSpan().Trim();
            if (trimmed.IsEmpty)
                return null;

            return trimmed.Length == value.Length ? value : trimmed.ToString();
        }

        private static string? Pick(string? a)
            => PickCore(a);
        private static string? Pick(string? a, string? b)
            => PickCore(a) ?? PickCore(b);
        private static string? Pick(string? a, string? b, string? c)
            => PickCore(a) ?? PickCore(b) ?? PickCore(c);
        private static string? Pick(string? a, string? b, string? c, string? d)
            => PickCore(a) ?? PickCore(b) ?? PickCore(c) ?? PickCore(d);

    }

}
