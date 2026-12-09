using Amazon.Runtime.Internal.Util;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    

    /// <summary>
    /// 
    /// </summary>
    internal static class SecretsClientSettingsResolver
    {
        private static readonly FrozenDictionary<string, string> EmptyLabels =
            FrozenDictionary<string, string>.Empty;

        public static GoogleSecretsClientManagerSettings Resolve(GoogleCloudOptions cloud)
        {
            ArgumentNullException.ThrowIfNull(cloud);

            var svc = cloud.ServicesManagers?.SecretsManagerOptions;

            if (svc is null || !svc.Enabled)
            {
                if (svc?.FailurePolicy == GoogleServiceFailurePolicy.Optional)
                    return GoogleSecretsClientManagerSettings.Disabled;

                throw new InvalidOperationException(
                    "Google Secrets Manager is required but it is null or not enabled.");
            }

            var defaults = cloud.DefaultsOptions;
            var tuning = svc.SecretManagerTuningOptions
                ?? throw new InvalidOperationException(
                    "SecretManagerTuningOptions is required when the service is enabled.");
            var timeouts = svc.TimeoutsOverrideOptions;
            var conc = svc.ResilienceOverrideOptions?.ConcurrencyLimiterOverrideOptions;
            var endpoint = svc.ServiceEndpointOptions;
            var concurrentRequests =
                conc?.Enabled == false ? 0 :
                conc?.MaxParallelization ?? 32;

            var allowedLocations = new HashSet<string>(StringComparer.Ordinal);
            foreach (var locs in tuning.AllowedLocations ?? [])
                if (GoogleSecretsEndpoints.NormalizeLocation(locs) is { } n)   // "global" يُهمل
                    allowedLocations.Add(n);

            var defaultLocation = GoogleSecretsEndpoints.NormalizeLocation(Pick(svc.LocationOverride));
            if (defaultLocation is not null)
                allowedLocations.Add(defaultLocation);

            var settings = new GoogleSecretsClientManagerSettings
            {

                DefaultProjectId = Pick(svc.ProjectIdOverride, defaults?.ProjectId),
                DefaultLocationId = defaultLocation,
                UniverseDomain = Pick(cloud.ClientOptions?.UniverseDomain,
                                      defaults?.UniverseDomain,
                                      cloud.AuthenticationOptions?.UniverseDomainOverride),
                QuotaProjectId = Pick(svc.QuotaProjectIdOverride,
                                      cloud.ClientOptions?.QuotaProjectId,
                                      defaults?.QuotaProjectId,
                                      cloud.QuotaOptions?.DefaultQuotaProjectId),
                MaxConcurrentRequests = concurrentRequests,
                MaxQueueWait = conc?.MaxQueueWait ?? TimeSpan.FromSeconds(30),
                RequestTimeout = svc.RequestTimeoutOverride
                              ?? timeouts?.DefaultRequestTimeout
                              ?? defaults?.RequestTimeout
                              ?? TimeSpan.FromSeconds(30),
                DisposeDrainTimeout = timeouts?.ShutdownGracePeriod ?? TimeSpan.FromSeconds(10),
                MaxBatchSize = tuning.MaxBatchSize,
                MaxBatchConcurrency = tuning.MaxBatchConcurrency,
                MaxRegionalClients = tuning.MaxRegionalClients,
                VerifyPayloadChecksum = tuning.VerifyPayloadChecksum,
                UpdateConflictRetries = tuning.UpdateConflictRetries,
                CleanupTimeout = tuning.CleanupTimeout,
                CustomEndpoint = endpoint?.Endpoint,
                AllowCustomEndpoint = endpoint?.AllowCustomEndpoint ?? false,
                AllowedCustomHosts = (endpoint?.AllowedCustomHosts ?? []).ToFrozenSet(StringComparer.OrdinalIgnoreCase),
                ReplicationLocations = tuning.ReplicationLocations is { Length: > 0 } r ? r : Array.Empty<string>(),
                ApplicationLabels = defaults?.ApplicationLabels is { Count: > 0 } l
                                            ? l.ToFrozenDictionary(StringComparer.Ordinal)
                                            : EmptyLabels,
            };

            // ✅ كل التحقق في مكان واحد — سطر واحد فقط
            return settings.ValidateEnabled();
        }

        #region Pick — zero-allocation first-non-blank selector

        /// <summary>
        /// يُرجع أول قيمة غير <c>null</c> وغير فارغة وغير بيضاء، بعد Trim.
        /// <para>
        /// <b>ضمانات الأداء:</b>
        /// <list type="bullet">
        ///   <item>صفر تخصيص عند <c>null</c>/<c>""</c>/بياض خالص (يُعيد <c>null</c>).</item>
        ///   <item>صفر تخصيص عند قيمة نظيفة بلا مسافات (يُعيد المرجع الأصلي نفسه).</item>
        ///   <item>تخصيص واحد فقط عند الحاجة لاقتطاع مسافات (لا مفرّ منه).</item>
        ///   <item>مسح واحد فقط على الأحرف (لا يمسح <c>IsNullOrWhiteSpace</c> ثم <c>Trim</c>).</item>
        /// </list>
        /// <b>الأمان:</b> تطهير المسافات يمنع حقن " admin " في فحوصات الهوية/الإذن.
        /// </para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string? PickCore(string? value)
        {
            // مسار سريع: null أو "" بلا أي مسح.
            if (string.IsNullOrEmpty(value)) 
                return null;

            // Trim على Span (stack-only، صفر تخصيص): مسح أمامي + خلفي.
            var trimmed = value.AsSpan().Trim();

            // بياض خالص ("   ", "\t\n") → لا قيمة.
            if (trimmed.IsEmpty) 
                return null;

            // لم يُقتطع شيء → أعِد المرجع الأصلي (صفر تخصيص).
            // اقتُطع شيء → string واحد جديد فقط.
            return trimmed.Length == value.Length ? value : trimmed.ToString();
        }

        // ── Overloads صريحة: صفر allocation من المتصل ──

        private static string? Pick(string? a)
            => PickCore(a);

        private static string? Pick(string? a, string? b)
            => PickCore(a) ?? PickCore(b);

        private static string? Pick(string? a, string? b, string? c)
            => PickCore(a) ?? PickCore(b) ?? PickCore(c);

        private static string? Pick(string? a, string? b, string? c, string? d)
            => PickCore(a) ?? PickCore(b) ?? PickCore(c) ?? PickCore(d);

        /// <summary>
        /// بديل عام (> 4 معطيات). zero-alloc من المتصل عند استخدام collection expression
        /// (<c>Pick([a, b, c, d, e])</c>) — يُنشئ inline array على الـ stack.
        /// </summary>
        private static string? Pick(ReadOnlySpan<string?> values)
        {
            foreach (var v in values)
            {
                var r = PickCore(v);
                if (r.IsNotEmptyAndSafe() && !r.IsWhiteSpace())
                    return r;
            }
            return null;
            /*
             foreach (var v in values)
                if (PickCore(v) is { } r)
                    return r;   // ✅ لا فحوصات زائدة — العقد مضمون
            return null;
             */
        }

        #endregion

    }

}
