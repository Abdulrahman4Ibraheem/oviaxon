
namespace OVIAXON.Infrastructure.Persistence
{
    /// <summary>Settings for opening database connections. Independent from the secret-resolution resilience.</summary>
    public sealed class DbConnectionResilienceOptions
    {
        public const string SectionName = "Database:Resilience";

        /// <summary>Master switch for retry / circuit-breaker / timeouts around OpenAsync.</summary>
        public bool Enabled { get; set; } = true;

        // ── connection-string cache (secret rotation) ──
        /// <summary>
        /// How long a built connection string (with its resolved password) is reused.
        /// Zero or negative = until the configuration changes (rotation is then NOT observed).
        /// </summary>
        public TimeSpan ConnectionStringCacheDuration { get; set; } = TimeSpan.FromMinutes(5);

        public TimeSpan ConnectionStringBuildTimeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>Minimum gap between two credential refreshes for the same engine (prevents lock-out storms).</summary>
        public TimeSpan CredentialRefreshMinInterval { get; set; } = TimeSpan.FromMinutes(1);

        // ── timeouts ──
        public TimeSpan TotalTimeout { get; set; } = TimeSpan.FromSeconds(45);
        public TimeSpan AttemptTimeout { get; set; } = TimeSpan.FromSeconds(15);

        // ── retry ──
        public int MaxRetryAttempts { get; set; } = 3;
        public TimeSpan RetryBaseDelay { get; set; } = TimeSpan.FromMilliseconds(200);
        public TimeSpan RetryMaxDelay { get; set; } = TimeSpan.FromSeconds(5);

        // ── circuit breaker (one per engine) ──
        public double BreakerFailureRatio { get; set; } = 0.5;
        public int BreakerMinimumThroughput { get; set; } = 10;
        public TimeSpan BreakerSamplingDuration { get; set; } = TimeSpan.FromSeconds(30);
        public TimeSpan BreakerDuration { get; set; } = TimeSpan.FromSeconds(15);

        public bool IsValid(out string? error)
        {
            if (ConnectionStringBuildTimeout <= TimeSpan.Zero) 
                return Fail(nameof(ConnectionStringBuildTimeout), out error);

            if (CredentialRefreshMinInterval < TimeSpan.Zero)
                return Fail(nameof(CredentialRefreshMinInterval), out error);

            if (TotalTimeout <= TimeSpan.Zero)
                return Fail(nameof(TotalTimeout), out error);

            if (AttemptTimeout <= TimeSpan.Zero)
                return Fail(nameof(AttemptTimeout), out error);

            if (MaxRetryAttempts is < 0 or > 10)
                return Fail(nameof(MaxRetryAttempts), out error);

            if (MaxRetryAttempts > 0 && RetryBaseDelay <= TimeSpan.Zero)
                return Fail(nameof(RetryBaseDelay), out error);

            if (RetryMaxDelay < RetryBaseDelay)
                return Fail(nameof(RetryMaxDelay), out error);

            if (BreakerFailureRatio is <= 0 or > 1)
                return Fail(nameof(BreakerFailureRatio), out error);

            if (BreakerMinimumThroughput < 2) 
                return Fail(nameof(BreakerMinimumThroughput), out error);

            if (BreakerSamplingDuration < TimeSpan.FromMilliseconds(500)) 
                return Fail(nameof(BreakerSamplingDuration), out error);

            if (BreakerDuration < TimeSpan.FromMilliseconds(500)) 
                return Fail(nameof(BreakerDuration), out error);

            error = null;
            return true;

            static bool Fail(string name, out string? message)
            {
                message = $"{SectionName}:{name} has an invalid value.";
                return false;

            }

        }

    }


}
