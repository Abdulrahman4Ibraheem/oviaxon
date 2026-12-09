using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using Amazon.Runtime.Internal.Util;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    


    /// <summary>
    /// إعدادات <c>GoogleSecretsClientManager</c>.
    /// <para>
    /// ملاحظة: هذا <see /> يستخدم مُساواة مرجعية للمجموعات
    /// (<see cref="ReplicationLocations"/> و <see cref="ApplicationLabels"/>).
    /// لا تعتمد على <c>== Disabled</c>؛ استخدم <see cref="IsDisabled"/> بدلاً من ذلك.
    /// </para>
    /// </summary>
    internal sealed record GoogleSecretsClientManagerSettings
    {

        // ── حدود عليا موحّدة (single source of truth) ──
        public const int MaxAllowedConcurrentRequests = 1024;
        public const int MaxAllowedBatchSize = 10_000;
        public const int MaxAllowedBatchConcurrency = 64;
        public const int MaxAllowedRegionalClients = 64;
        public const int MaxAllowedConflictRetries = 10;
        public const int MaxAllowedReplicas = 50;
        public const int MaxAllowedApplicationLabels = 64;

        public static readonly TimeSpan MaxAllowedTimeout = TimeSpan.FromMinutes(10);

        // -------- Defaults --------


        // -------- Configuration --------

        /// <summary>معرّف مشروع GCP الافتراضي. <c>null</c> = استخدام ADC/Ambient.</summary>
        public required string? DefaultProjectId { get; init; }

        /// <summary>الموقع الافتراضي (مثلاً <c>global</c>). <c>null</c> = "global".</summary>
        public required string? DefaultLocationId { get; init; }

        /// <summary>نطاق Universe (مثلاً <c>googleapis.com</c>).</summary>
        public required string? UniverseDomain { get; init; }

        /// <summary>معرّف مشروع الحصة (Quota project).</summary>
        public required string? QuotaProjectId { get; init; }

        /// <summary>
        /// الحد الأقصى للطلبات المتزامنة.
        /// <c>&lt;= 0</c> يعني أن المدير معطّل (no-op).
        /// </summary>
        public required int MaxConcurrentRequests { get; init; }

        /// <summary>أقصى مدة انتظار في الطابور قبل الرفض.</summary>
        public required TimeSpan MaxQueueWait { get; init; }

        /// <summary>مهلة الطلب الواحد.</summary>
        public required TimeSpan RequestTimeout { get; init; }

        /// <summary>مهلة تنظيف الموارد.</summary>
        public required TimeSpan CleanupTimeout { get; init; }

        /// <summary>مهلة استنزاف الطابور عند <c>DisposeAsync</c>.</summary>
        public required TimeSpan DisposeDrainTimeout { get; init; }

        /// <summary>أقصى حجم دفعة.</summary>
        public required int MaxBatchSize { get; init; }

        /// <summary>أقصى تزامن داخل الدفعة (يجب ألا يتجاوز <see cref="MaxConcurrentRequests"/>).</summary>
        public required int MaxBatchConcurrency { get; init; }

        /// <summary>أقصى عدد من عملاء المناطق الإقليمية المخزّنين مؤقتاً.</summary>
        public required int MaxRegionalClients { get; init; }

        /// <summary>التحقق من checksum للـ payload.</summary>
        public required bool VerifyPayloadChecksum { get; init; }

        /// <summary>عدد مرات إعادة المحاولة عند تعارض التحديث (ETag/precondition).</summary>
        public required int UpdateConflictRetries { get; init; }

        public required string? CustomEndpoint { get; init; }
        public required bool AllowCustomEndpoint { get; init; }
        public required IReadOnlySet<string> AllowedCustomHosts { get; init; }

        /// <summary>Allowed regional locations. Empty = any syntactically valid location.</summary>
        public required IReadOnlySet<string> AllowedLocations { get; init; }

        /// <summary>
        /// مواقع النسخ المتماثل. قائمة فارغة = النسخ التلقائي (Automatic).
        /// يجب تمرير مجموعة غير قابلة للتعديل (مثل <see cref="Array.Empty{T}"/>).
        /// </summary>
        public required IReadOnlyList<string> ReplicationLocations { get; init; }

        /// <summary>
        /// تسميات تُطبَّق على كل الموارد المُنشأة.
        /// يجب تمرير قاموس غير قابل للتعديل (مثل <see cref="FrozenDictionary{TKey,TValue}.Empty"/>).
        /// </summary>
        public required IReadOnlyDictionary<string, string> ApplicationLabels { get; init; }

        /// <summary>هل المدير معطّل؟ (الطلبات تُرفض فوراً / no-op).</summary>
        
        public bool IsDisabled => MaxConcurrentRequests == 0;
        // -------- Named instances --------

        /// <summary>إعدادات معطّلة تماماً (no-op). آمنة لمشاركتها كـ singleton.</summary>
        
        public static GoogleSecretsClientManagerSettings Disabled { get; } = new()
        {

            DefaultProjectId = null,
            DefaultLocationId = null,
            UniverseDomain = null,
            QuotaProjectId = null,
            MaxConcurrentRequests = 0,
            MaxQueueWait = TimeSpan.Zero,
            RequestTimeout = TimeSpan.Zero,
            CleanupTimeout = TimeSpan.Zero,
            DisposeDrainTimeout = TimeSpan.Zero,
            MaxBatchSize = 0,
            MaxBatchConcurrency = 0,
            MaxRegionalClients = 0,
            VerifyPayloadChecksum = false,
            UpdateConflictRetries = 0,
            CustomEndpoint = null,
            AllowCustomEndpoint = false,
            AllowedCustomHosts = FrozenSet<string>.Empty,
            ReplicationLocations = Array.Empty<string>(),
            ApplicationLabels = FrozenDictionary<string, string>.Empty,
        };


        // -------- Validation --------

        /// <summary>
        /// يتحقق من كل الثوابت البنيوية والمجالية والسياسية.
        /// <para>
        /// إذا كانت الإعدادات <see cref="IsDisabled"/>، تُعتَبر صالحة تلقائياً
        /// (الحالة المعطّلة محدّدة جيداً وذاتية الاتساق)، ويُعاد <c>this</c> فوراً.
        /// </para>
        /// </summary>
        /// <exception cref="ArgumentException">عند انتهاك ثابت.</exception>
        public GoogleSecretsClientManagerSettings Validate()
        {
            if (MaxConcurrentRequests < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(MaxConcurrentRequests),
                    $"Must be >= 0 (0 = disabled). Got {MaxConcurrentRequests}.");

            if (IsDisabled) 
                return this;

            // 1) التزامن
            if (MaxConcurrentRequests > MaxAllowedConcurrentRequests)
                throw new ArgumentOutOfRangeException(nameof(MaxConcurrentRequests),
                    $"Must be in [1, {MaxAllowedConcurrentRequests}].");

            // 2) المهلات
            CheckTimeout(MaxQueueWait, nameof(MaxQueueWait));
            CheckTimeout(RequestTimeout, nameof(RequestTimeout));
            CheckTimeout(CleanupTimeout, nameof(CleanupTimeout));
            CheckTimeout(DisposeDrainTimeout, nameof(DisposeDrainTimeout));

            // 3) الدفعات
            if (MaxBatchSize is < 1 or > MaxAllowedBatchSize)
                throw new ArgumentOutOfRangeException(nameof(MaxBatchSize),
                    $"Must be in [1, {MaxAllowedBatchSize}].");

            if (MaxBatchConcurrency is < 1 or > MaxAllowedBatchConcurrency)
                throw new ArgumentOutOfRangeException(nameof(MaxBatchConcurrency),
                    $"Must be in [1, {MaxAllowedBatchConcurrency}].");

            if (MaxBatchConcurrency > MaxConcurrentRequests)
                throw new ArgumentException(
                    $"{nameof(MaxBatchConcurrency)} ({MaxBatchConcurrency}) must not exceed " +
                    $"{nameof(MaxConcurrentRequests)} ({MaxConcurrentRequests}).");

            // 4) المناطق والعملاء
            if (MaxRegionalClients is < 1 or > MaxAllowedRegionalClients)
                throw new ArgumentOutOfRangeException(nameof(MaxRegionalClients),
                    $"Must be in [1, {MaxAllowedRegionalClients}].");

            if (UpdateConflictRetries is < 0 or > MaxAllowedConflictRetries)
                throw new ArgumentOutOfRangeException(nameof(UpdateConflictRetries),
                    $"Must be in [0, {MaxAllowedConflictRetries}].");

            // 5) حراسة المجموعات
            if (ReplicationLocations is null)
                throw new InvalidOperationException(
                    $"{nameof(ReplicationLocations)} must be initialized.");

            if (ApplicationLabels is null)
                throw new InvalidOperationException(
                    $"{nameof(ApplicationLabels)} must be initialized.");

            if (AllowedCustomHosts is null)
                throw new InvalidOperationException(
                    $"{nameof(AllowedCustomHosts)} must be initialized.");

            // 6) قواعد المجال
            if (DefaultProjectId is not null &&
                !GoogleResourceNameValidators.IsValidProjectId(DefaultProjectId))
                throw new ArgumentException(
                    $"'{DefaultProjectId}' is not a valid Google project id/number.",
                    nameof(DefaultProjectId));

            if (DefaultLocationId is not null &&
                !GoogleResourceNameValidators.IsValidLocationId(DefaultLocationId))
                throw new ArgumentException(
                    $"'{DefaultLocationId}' is not a valid location id.",
                    nameof(DefaultLocationId));

            if (UniverseDomain is not null && !IsValidUniverseDomain(UniverseDomain.AsSpan()))
                throw new ArgumentException(
                    $"'{UniverseDomain}' is not a valid universe domain.",
                    nameof(UniverseDomain));

            if (QuotaProjectId is not null &&
                !GoogleResourceNameValidators.IsValidProjectId(QuotaProjectId))
                throw new ArgumentException(
                    $"'{QuotaProjectId}' is not a valid quota project id.",
                    nameof(QuotaProjectId));

            // 7) Endpoint policy (SSRF)
            if (AllowCustomEndpoint)
            {
                if (string.IsNullOrWhiteSpace(CustomEndpoint))
                    throw new ArgumentException(
                        $"{nameof(CustomEndpoint)} must be set when {nameof(AllowCustomEndpoint)} is true.",
                        nameof(CustomEndpoint));

                if (!Uri.TryCreate(CustomEndpoint, UriKind.Absolute, out var endpointUri))
                    throw new ArgumentException(
                        $"'{CustomEndpoint}' is not a valid absolute URI.", nameof(CustomEndpoint));

                if (!string.Equals(endpointUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException(
                        "Only https endpoints are allowed.", nameof(CustomEndpoint));

                if (endpointUri.UserInfo.Length > 0)
                    throw new ArgumentException(
                        $"{nameof(CustomEndpoint)} must not contain user info.", nameof(CustomEndpoint));

                if (endpointUri.Query.Length > 0)
                    throw new ArgumentException(
                        $"{nameof(CustomEndpoint)} must not contain a query string.", nameof(CustomEndpoint));

                if (endpointUri.Fragment.Length > 0)
                    throw new ArgumentException(
                        $"{nameof(CustomEndpoint)} must not contain a fragment.", nameof(CustomEndpoint));

                if (!endpointUri.IsDefaultPort)
                    throw new ArgumentException(
                        $"{nameof(CustomEndpoint)} must not specify a non-default port.", nameof(CustomEndpoint));

                if (endpointUri.AbsolutePath != "/")
                    throw new ArgumentException(
                        $"{nameof(CustomEndpoint)} must not contain a path.", nameof(CustomEndpoint));

                // FIX #8: فحص case-insensitive صريح
                if (!IsHostInSet(endpointUri.Host.AsSpan(), AllowedCustomHosts))
                    throw new ArgumentException(
                        $"Host '{endpointUri.Host}' is not in {nameof(AllowedCustomHosts)}.",
                        nameof(CustomEndpoint));
            }
            else if (CustomEndpoint is not null)
            {
                throw new ArgumentException(
                    $"{nameof(CustomEndpoint)} is set but {nameof(AllowCustomEndpoint)} is false. " +
                    "Refusing to silently ignore a custom endpoint.",
                    nameof(CustomEndpoint));
            }

            var allowedLocations = new HashSet<string>(StringComparer.Ordinal);
            foreach (var l in tuning.AllowedLocations ?? [])
                if (GoogleSecretsEndpoints.NormalizeLocation(l) is { } n)   // "global" يُهمل
                    allowedLocations.Add(n);

            var defaultLocation = GoogleSecretsEndpoints.NormalizeLocation(Pick(svc.LocationOverride));
            if (defaultLocation is not null)
                allowedLocations.Add(defaultLocation);

            // 8) Replicas
            ValidateReplicas(ReplicationLocations, nameof(ReplicationLocations));

            // 9) ApplicationLabels — حلقة واحدة (FIX #7)
            if (ApplicationLabels.Count > MaxAllowedApplicationLabels)
                throw new ArgumentException(
                    $"{nameof(ApplicationLabels)} may contain at most {MaxAllowedApplicationLabels} entries.",
                    nameof(ApplicationLabels));

            foreach (var (key, value) in ApplicationLabels)
            {
                if (string.IsNullOrWhiteSpace(key))
                    throw new ArgumentException(
                        "Must not contain null/empty keys.", nameof(ApplicationLabels));

                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        $"ApplicationLabels contains invalid value for key '{key}'.",
                        nameof(ApplicationLabels));
            }

            return this;
        }

        public GoogleSecretsClientManagerSettings ValidateEnabled()
        {
            if (IsDisabled)
                throw new InvalidOperationException(
                    "Google Secrets Manager is disabled. Enable the service " +
                    "or configure a positive MaxConcurrentRequests.");
            return Validate();
        }

        // ═══════════════════════════════════════════════════════════════
        //  Helpers
        // ═══════════════════════════════════════════════════════════════

        private static void CheckTimeout(TimeSpan value, string name)
        {
            if (value <= TimeSpan.Zero || value > MaxAllowedTimeout)
                throw new ArgumentOutOfRangeException(name,
                    $"Must be > 0 and <= {MaxAllowedTimeout}.");
        }

        private static void ValidateReplicas(IReadOnlyList<string> replicas, string paramName)
        {
            var count = replicas.Count;
            if (count == 0) 
                return;

            if (count > MaxAllowedReplicas)
                throw new ArgumentException(
                    $"May contain at most {MaxAllowedReplicas} entries (got {count}).",
                    paramName); // FIX #9

            var seen = new HashSet<string>(count, StringComparer.Ordinal);
            for (var i = 0; i < count; i++)
            {
                var r = replicas[i];
                if (string.IsNullOrWhiteSpace(r))
                    throw new ArgumentException(
                        "Contains a null/empty entry.", nameof(replicas));
                if (!GoogleResourceNameValidators.IsValidLocationId(r))
                    throw new ArgumentException(
                        $"Contains an invalid location '{r}'.", nameof(replicas));
                if (!seen.Add(r))
                    throw new ArgumentException(
                        $"Contains duplicate location '{r}'.", nameof(replicas));
            }
        }

        /// <summary>
        /// تحقّق من صحة Universe Domain: RFC 1035 domain name.
        /// </summary>
        private static bool IsValidUniverseDomain(ReadOnlySpan<char> value)
        {
            if (value.IsEmpty || value.Length > 253)
                return false;

            int labelStart = 0;
            for (int i = 0; i <= value.Length; i++)
            {
                if (i < value.Length && value[i] != '.') 
                    continue;

                int len = i - labelStart;
                if (len is 0 or > 63)
                    return false;
                if (value[labelStart] == '-' || value[i - 1] == '-')
                    return false;

                for (int j = labelStart; j < i; j++)
                {
                    var c = value[j];
                    if (!char.IsAsciiLetterOrDigit(c) && c != '-') 
                        return false;
                }
                labelStart = i + 1;
            }
            return true;
        }

        /// <summary>
        /// فحص case-insensitive لضمان أمان الـ hostname (FIX #8).
        /// </summary>
        private static bool IsHostInSet(ReadOnlySpan<char> host, IReadOnlySet<string> set)
        {
            foreach (var s in set)
            {
                if (host.Equals(s.AsSpan(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

    }



}
