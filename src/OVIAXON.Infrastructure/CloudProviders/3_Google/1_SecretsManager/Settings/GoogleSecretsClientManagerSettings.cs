

using System.Threading.RateLimiting;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    
    internal sealed record GoogleSecretsClientManagerSettings
    {
        // ── حدود عليا موحّدة ──
        public const int MaxAllowedConcurrentRequests = 1024;
        public const int MaxAllowedBatchSize = 10_000;
        public const int MaxAllowedBatchConcurrency = 64;
        public const int MaxAllowedRegionalClients = 64;
        public const int MaxAllowedConflictRetries = 10;
        public const int MaxAllowedReplicas = 50;
        public const int MaxAllowedApplicationLabels = 64;
        public const int MaxAllowedRateLimiterPermits = 1_000_000;
        public const int MaxAllowedRateLimiterQueue = 100_000;
        public static readonly TimeSpan MaxAllowedTimeout = TimeSpan.FromMinutes(10);
        public static readonly TimeSpan MinRateLimiterWindow = TimeSpan.FromMilliseconds(100);
        public static readonly TimeSpan MaxRateLimiterWindow = TimeSpan.FromHours(1);

        // نفس قواعد وسوم Google المطبّقة على وسوم المستدعي في GoogleSecretsClientManager
        private const int MaxLabelLength = 63;
        private static readonly SearchValues<char> LabelChars =
            SearchValues.Create("abcdefghijklmnopqrstuvwxyz0123456789_-");

        // ── السياسة ──
        /// <summary>ReadOnly: all mutating operations are rejected locally before any RPC.</summary>
        public required GoogleServiceAccessMode AccessMode { get; init; }

        // ── النطاق ──
        /// <summary>Default GCP project for bare secret ids and list calls. null = none.</summary>
        public required string? DefaultProjectId { get; init; }

        /// <summary>
        /// Projects this manager may touch. Empty = DefaultProjectId only (when set), otherwise unrestricted.
        /// When non-empty it must contain DefaultProjectId.
        /// </summary>
        public required IReadOnlySet<string> AllowedProjects { get; init; }

        /// <summary>Default regional location. null = global.</summary>
        public required string? DefaultLocationId { get; init; }

        /// <summary>
        /// Regional locations this manager may use. Empty = global only. The resolver always adds
        /// DefaultLocationId. Its size must not exceed <see cref="MaxRegionalClients"/>.
        /// Unrelated to <see cref="ReplicationLocations"/> (replica targets).
        /// </summary>
        public required IReadOnlySet<string> AllowedLocations { get; init; }

        public required string? UniverseDomain { get; init; }
        public required string? QuotaProjectId { get; init; }

        // ── التزامن والمهل ──
        /// <summary>Max in-flight RPCs. 0 = service disabled (no-op).</summary>
        public required int MaxConcurrentRequests { get; init; }
        public required TimeSpan MaxQueueWait { get; init; }
        public required TimeSpan RequestTimeout { get; init; }
        public required TimeSpan CleanupTimeout { get; init; }
        /// <summary>How long DisposeAsync waits for in-flight operations.</summary>
        public required TimeSpan ShutdownGracePeriod { get; init; }

        /// <summary>Per-process request rate limit. null = disabled.</summary>

        // ── محدد المعدّل (لكل عملية) ──
        /// <summary>Per-process request rate limiting. false = disabled (the other RateLimiter* values are then ignored).</summary>
        public required bool RateLimiterEnabled { get; init; }
        public required GoogleRateLimiterStrategy RateLimiterStrategy { get; init; }
        public required int RateLimiterPermitLimit { get; init; }
        public required TimeSpan RateLimiterWindow { get; init; }
        public required int RateLimiterQueueLimit { get; init; }


        // ── الدفعات والعملاء ──
        public required int MaxBatchSize { get; init; }
        /// <summary>Must not exceed <see cref="MaxConcurrentRequests"/>.</summary>
        public required int MaxBatchConcurrency { get; init; }
        public required int MaxRegionalClients { get; init; }

        // ── السلوك ──
        public required bool VerifyPayloadChecksum { get; init; }
        public required int MaxConflictRetries { get; init; }

        // ── سياسة الـ endpoint (SSRF) ──
        public required string? CustomEndpoint { get; init; }
        public required bool AllowCustomEndpoint { get; init; }
        public required IReadOnlySet<string> AllowedCustomHosts { get; init; }

        // ── الموارد المُنشأة ──
        /// <summary>User-managed replica locations for NEW global secrets. Empty = automatic.</summary>
        public required IReadOnlyList<string> ReplicationLocations { get; init; }

        /// <summary>Labels applied to every created resource. Must follow Google label rules.</summary>
        public required IReadOnlyDictionary<string, string> ApplicationLabels { get; init; }

        public bool IsDisabled => MaxConcurrentRequests == 0;
        public bool IsReadOnly => AccessMode == GoogleServiceAccessMode.ReadOnly;

        /// <summary>Disabled (no-op) settings. Safe to share as a singleton.</summary>
        public static GoogleSecretsClientManagerSettings Disabled { get; } = new()
        {
            AccessMode = GoogleServiceAccessMode.ReadWrite,
            DefaultProjectId = null,
            DefaultLocationId = null,
            UniverseDomain = null,
            QuotaProjectId = null,
            AllowedProjects = FrozenSet<string>.Empty,
            AllowedLocations = FrozenSet<string>.Empty,
            MaxConcurrentRequests = 0,
            MaxQueueWait = TimeSpan.Zero,
            RequestTimeout = TimeSpan.Zero,
            CleanupTimeout = TimeSpan.Zero,
            ShutdownGracePeriod = TimeSpan.Zero,
            RateLimiterEnabled = false,
            RateLimiterStrategy = GoogleRateLimiterStrategy.SlidingWindow,
            RateLimiterPermitLimit = 0,
            RateLimiterWindow = TimeSpan.Zero,
            RateLimiterQueueLimit = 0,
            MaxBatchSize = 0,
            MaxBatchConcurrency = 0,
            MaxRegionalClients = 0,
            VerifyPayloadChecksum = false,
            MaxConflictRetries = 0,
            CustomEndpoint = null,
            AllowCustomEndpoint = false,
            AllowedCustomHosts = FrozenSet<string>.Empty,
            ReplicationLocations = Array.Empty<string>(),
            ApplicationLabels = FrozenDictionary<string, string>.Empty,
        };

        // ═══════════════════════════════════════════════════════════════
        //  Validation
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Validates every structural, domain and policy invariant. Disabled settings are valid by
        /// definition and returned as is. Collections are checked for null BEFORE anything reads them.
        /// </summary>
        /// <exception cref="ArgumentException">An invariant is violated.</exception>
        public GoogleSecretsClientManagerSettings Validate()
        {
            if (IsDisabled)
                return this;

            // السياسة والتزامن
            ValidateAccessMode(AccessMode, nameof(AccessMode));
            ValidateMaxConcurrentRequests(MaxConcurrentRequests, nameof(MaxConcurrentRequests));

            // المهل
            CheckTimeout(MaxQueueWait, nameof(MaxQueueWait));
            CheckTimeout(RequestTimeout, nameof(RequestTimeout));
            CheckTimeout(CleanupTimeout, nameof(CleanupTimeout));
            CheckTimeout(ShutdownGracePeriod, nameof(ShutdownGracePeriod));

            // محدد المعدّل (null = معطّل: لا شيء للتحقق)
            ValidateRateLimiter(RateLimiterEnabled, RateLimiterStrategy, RateLimiterPermitLimit, RateLimiterWindow, RateLimiterQueueLimit);

            // الدفعات
            ValidateMaxBatchSize(MaxBatchSize, nameof(MaxBatchSize));
            ValidateMaxBatchConcurrency(MaxBatchConcurrency, MaxConcurrentRequests, nameof(MaxBatchConcurrency));

            // العملاء وإعادة المحاولة
            ValidateMaxRegionalClients(MaxRegionalClients, nameof(MaxRegionalClients));
            ValidateMaxConflictRetries(MaxConflictRetries, nameof(MaxConflictRetries));

            // المشاريع: المجموعة أولاً ثم الافتراضي
            ValidateAllowedProjects(AllowedProjects, nameof(AllowedProjects));
            ValidateDefaultProject(DefaultProjectId, AllowedProjects, nameof(DefaultProjectId));

            // المواقع: المجموعة أولاً ثم الافتراضي
            ValidateAllowedLocations(AllowedLocations, MaxRegionalClients, nameof(AllowedLocations));
            ValidateDefaultLocation(DefaultLocationId, AllowedLocations, nameof(DefaultLocationId));

            // الهوية والحصة
            ValidateUniverseDomain(UniverseDomain, nameof(UniverseDomain));
            ValidateQuotaProjectId(QuotaProjectId, nameof(QuotaProjectId));

            // سياسة الـ endpoint (SSRF)
            ValidateCustomEndpoint(CustomEndpoint, AllowCustomEndpoint, AllowedCustomHosts, nameof(CustomEndpoint));

            // الموارد المُنشأة
            ValidateReplicas(ReplicationLocations, nameof(ReplicationLocations));
            ValidateApplicationLabels(ApplicationLabels, nameof(ApplicationLabels));

            return this;
        }

        public GoogleSecretsClientManagerSettings ValidateEnabled()
        {
            if (IsDisabled)
                throw new InvalidOperationException(
                    "Google Secret Manager is disabled. Enable the service or configure a positive MaxConcurrentRequests.");
            return Validate();
        }


        // ============================= ACCESS MODE =============================
        private static void ValidateAccessMode(GoogleServiceAccessMode accessMode, string paramName)
        {
            if (!System.Enum.IsDefined(accessMode))
                throw new ArgumentOutOfRangeException(paramName, accessMode, "Unknown access mode.");
        }


        // ============================= CONCURRENCY =============================
        private static void ValidateMaxConcurrentRequests(int value, string paramName)
        {
            // 0 يعني "معطّل" وقد خرجنا بها قبل هنا؛ السالب أو ما فوق السقف خطأ.
            if (value is < 1 or > MaxAllowedConcurrentRequests)
                throw new ArgumentOutOfRangeException(paramName, value,
                    $"Must be in [1, {MaxAllowedConcurrentRequests}] (0 disables the service).");
        }


        // ============================= TIMEOUTS =============================
        private static void CheckTimeout(TimeSpan value, string paramName)
        {
            if (value <= TimeSpan.Zero || value > MaxAllowedTimeout)
                throw new ArgumentOutOfRangeException(paramName, value, $"Must be > 0 and <= {MaxAllowedTimeout}.");
        }


        // ============================= RATE LIMITER =============================
        private static void ValidateRateLimiter(bool enabled, GoogleRateLimiterStrategy strategy, int permitLimit, TimeSpan window, int queueLimit)
        {
            if (!enabled)
                return; // معطّل: بقية القيم لا تُستعمل ولا تُفحص

            ValidateStartegy(strategy, nameof(strategy));
            ValidatePermitLimit(permitLimit, nameof(permitLimit));
            ValidateWindow(window, nameof(window));
            ValidateQueueLimit(queueLimit, nameof(queueLimit));

        }

        private static void ValidateStartegy(GoogleRateLimiterStrategy strategy, string paramName)
        {
            if (!System.Enum.IsDefined(strategy))
                throw new ArgumentOutOfRangeException(paramName, strategy, "Unknown rate limiter strategy.");
        }

        private static void ValidatePermitLimit(int permitLimit, string paramName)
        {
            if (permitLimit is < 1 or > MaxAllowedRateLimiterPermits)
                throw new ArgumentOutOfRangeException(paramName, permitLimit,
                    $"Must be in [1, {MaxAllowedRateLimiterPermits}].");

        }

        private static void ValidateWindow(TimeSpan window, string paramName)
        {
            if (window < MinRateLimiterWindow || window > MaxRateLimiterWindow)
                throw new ArgumentOutOfRangeException(paramName, window,
                    $"Must be in [{MinRateLimiterWindow}, {MaxRateLimiterWindow}].");
        }

        private static void ValidateQueueLimit(int queueLimit, string paramName)
        {
            if (queueLimit is < 0 or > MaxAllowedRateLimiterQueue)
                throw new ArgumentOutOfRangeException(paramName, queueLimit,
                    $"Must be in [0, {MaxAllowedRateLimiterQueue}].");

        }


        // ============================= BATCH =============================
        private static void ValidateMaxBatchSize(int value, string paramName)
        {
            if (value is < 1 or > MaxAllowedBatchSize)
                throw new ArgumentOutOfRangeException(paramName, value, $"Must be in [1, {MaxAllowedBatchSize}].");
        }

        private static void ValidateMaxBatchConcurrency(int value, int maxConcurrentRequests, string paramName)
        {
            if (value is < 1 or > MaxAllowedBatchConcurrency)
                throw new ArgumentOutOfRangeException(paramName, value, $"Must be in [1, {MaxAllowedBatchConcurrency}].");

            if (value > maxConcurrentRequests)
                throw new ArgumentException(
                    $"{paramName} ({value}) must not exceed {nameof(MaxConcurrentRequests)} ({maxConcurrentRequests}).",
                    paramName);
        }

        // ============================= CLIENTS / RETRIES =============================
        private static void ValidateMaxRegionalClients(int value, string paramName)
        {
            if (value is < 1 or > MaxAllowedRegionalClients)
                throw new ArgumentOutOfRangeException(paramName, value, $"Must be in [1, {MaxAllowedRegionalClients}].");
        }

        private static void ValidateMaxConflictRetries(int value, string paramName)
        {
            if (value is < 0 or > MaxAllowedConflictRetries)
                throw new ArgumentOutOfRangeException(paramName, value, $"Must be in [0, {MaxAllowedConflictRetries}].");
        }

        // ============================= PROJECTS =============================
        private static void ValidateAllowedProjects(IReadOnlySet<string> allowedProjects, string paramName)
        {
            if (allowedProjects is null)
                throw new InvalidOperationException($"{paramName} must be initialized.");

            foreach (var p in allowedProjects)
            {
                if (!GoogleResourceNameValidators.IsValidProjectId(p))
                    throw new ArgumentException($"'{p}' is not a valid project id.", paramName);
            }
        }

        private static void ValidateDefaultProject(
            string? defaultProjectId, IReadOnlySet<string> allowedProjects, string paramName)
        {
            if (defaultProjectId is null)
                return;

            if (!GoogleResourceNameValidators.IsValidProjectId(defaultProjectId))
                throw new ArgumentException($"'{defaultProjectId}' is not a valid Google project id/number.", paramName);

            if (allowedProjects.Count > 0 && !allowedProjects.Contains(defaultProjectId))
                throw new ArgumentException(
                    $"{paramName} must be included in {nameof(AllowedProjects)}.", paramName);
        }

        // ============================= LOCATIONS =============================
        private static void ValidateAllowedLocations(
            IReadOnlySet<string> allowedLocations, int maxRegionalClients, string paramName)
        {
            if (allowedLocations is null)
                throw new InvalidOperationException($"{paramName} must be initialized.");

            // كل موقع مسموح يحتاج عميلاً في الـ Pool: لا يجوز أن تتجاوز القائمة سقف العملاء الفعلي
            if (allowedLocations.Count > maxRegionalClients)
                throw new ArgumentException(
                    $"{paramName} ({allowedLocations.Count}) exceeds {nameof(MaxRegionalClients)} ({maxRegionalClients}).",
                    paramName);

            foreach (var l in allowedLocations)
            {
                if (!string.Equals(GoogleSecretsEndpoints.NormalizeLocation(l), l, StringComparison.Ordinal)
                    || !GoogleResourceNameValidators.IsValidLocationId(l))
                    throw new ArgumentException($"'{l}' is not a valid regional location.", paramName);
            }
        }

        private static void ValidateDefaultLocation(
            string? defaultLocationId, IReadOnlySet<string> allowedLocations, string paramName)
        {
            if (defaultLocationId is null)
                return;

            if (!string.Equals(GoogleSecretsEndpoints.NormalizeLocation(defaultLocationId), defaultLocationId, StringComparison.Ordinal)
                || !GoogleResourceNameValidators.IsValidLocationId(defaultLocationId))
                throw new ArgumentException(
                    $"'{defaultLocationId}' is not a valid regional location (use null for global).", paramName);

            if (!allowedLocations.Contains(defaultLocationId))
                throw new ArgumentException(
                    $"{paramName} must be included in {nameof(AllowedLocations)}.", paramName);
        }

        // ============================= UNIVERSE / QUOTA =============================
        private static void ValidateUniverseDomain(string? universeDomain, string paramName)
        {
            if (universeDomain is not null && !GoogleSecretsEndpoints.IsValidHostName(universeDomain))
                throw new ArgumentException($"'{universeDomain}' is not a valid universe domain.", paramName);
        }

        private static void ValidateQuotaProjectId(string? quotaProjectId, string paramName)
        {
            if (quotaProjectId is not null && !GoogleResourceNameValidators.IsValidProjectId(quotaProjectId))
                throw new ArgumentException($"'{quotaProjectId}' is not a valid quota project id.", paramName);
        }

        // ============================= CUSTOM ENDPOINT (SSRF) =============================
        private static void ValidateCustomEndpoint(
            string? customEndpoint, bool allowCustomEndpoint, IReadOnlySet<string> allowedCustomHosts, string paramName)
        {
            if (allowedCustomHosts is null)
                throw new InvalidOperationException($"{nameof(AllowedCustomHosts)} must be initialized.");

            if (!allowCustomEndpoint)
            {
                if (customEndpoint is not null)
                    throw new ArgumentException(
                        $"{paramName} is set but {nameof(AllowCustomEndpoint)} is false. " +
                        "Refusing to silently ignore a custom endpoint.", paramName);
                return;
            }

            if (customEndpoint is null)
                throw new ArgumentException(
                    $"{paramName} must be set when {nameof(AllowCustomEndpoint)} is true.", paramName);

            if (!GoogleSecretsEndpoints.TryNormalizeCustomEndpoint(customEndpoint, out var hostPort, out var host, out var error))
                throw new ArgumentException(error, paramName);

            if (!hostPort.EndsWith(":443", StringComparison.Ordinal))
                throw new ArgumentException($"{paramName} must use port 443.", paramName);

            if (allowedCustomHosts.Count == 0 || !GoogleHostMatcher.MatchesAny(host, allowedCustomHosts))
                throw new ArgumentException($"Host '{host}' is not in {nameof(AllowedCustomHosts)}.", paramName);
        }

        // ============================= REPLICAS =============================
        private static void ValidateReplicas(IReadOnlyList<string> replicas, string paramName)
        {
            if (replicas is null)
                throw new InvalidOperationException($"{paramName} must be initialized.");

            var count = replicas.Count;
            if (count == 0)
                return;

            if (count > MaxAllowedReplicas)
                throw new ArgumentException($"May contain at most {MaxAllowedReplicas} entries (got {count}).", paramName);

            var seen = new HashSet<string>(count, StringComparer.Ordinal);
            for (var i = 0; i < count; i++)
            {
                var r = replicas[i];
                if (string.IsNullOrWhiteSpace(r))
                    throw new ArgumentException("Contains a null/empty entry.", paramName);
                if (!GoogleResourceNameValidators.IsValidLocationId(r))
                    throw new ArgumentException($"Contains an invalid location '{r}'.", paramName);
                if (!seen.Add(r))
                    throw new ArgumentException($"Contains duplicate location '{r}'.", paramName);
            }
        }

        // ============================= APPLICATION LABELS =============================
        private static void ValidateApplicationLabels(IReadOnlyDictionary<string, string> labels, string paramName)
        {
            if (labels is null)
                throw new InvalidOperationException($"{paramName} must be initialized.");

            if (labels.Count > MaxAllowedApplicationLabels)
                throw new ArgumentException(
                    $"{paramName} may contain at most {MaxAllowedApplicationLabels} entries.", paramName);

            foreach (var (key, value) in labels)
            {
                // نفس قواعد Google وقواعد GoogleSecretsClientManager.ValidateSingleLabel
                if (key is null
                    || key.Length is < 1 or > MaxLabelLength
                    || !char.IsAsciiLetterLower(key[0])
                    || key.AsSpan().IndexOfAnyExcept(LabelChars) >= 0)
                    throw new ArgumentException(
                        $"Label key '{key}' is invalid: 1-{MaxLabelLength} characters, lowercase ASCII letter first, then [a-z0-9_-].",
                        paramName);

                if (value is null
                    || value.Length > MaxLabelLength
                    || value.AsSpan().IndexOfAnyExcept(LabelChars) >= 0)
                    throw new ArgumentException(
                        $"Label value for key '{key}' is invalid: at most {MaxLabelLength} characters of [a-z0-9_-].",
                        paramName);
            }
        }

    }


}
