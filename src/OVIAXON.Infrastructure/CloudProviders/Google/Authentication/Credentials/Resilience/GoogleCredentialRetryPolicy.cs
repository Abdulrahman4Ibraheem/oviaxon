
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed class GoogleCredentialRetryPolicy : IGoogleCredentialRetryPolicy, IDisposable   // (2) IDisposable
    {

        private readonly ILogger<GoogleCredentialRetryPolicy> _logger;
        private readonly Random _random;
        private readonly IDisposable? _telemetryChangeSubscription;                                  // (2)

        // Cached volatile flags updated on config change (zero-cost hot path).
        private volatile bool _tracingEnabled;
        private volatile bool _metricsEnabled;

        public GoogleCredentialRetryPolicy(
            ILogger<GoogleCredentialRetryPolicy> logger,
            IOptionsMonitor<GoogleTelemetryOptions> telemetry,
            Random? random = null)                                                                   // (5) injectable RNG
        {
            ArgumentNullException.ThrowIfNull(logger);
            ArgumentNullException.ThrowIfNull(telemetry);

            _logger = logger;
            _random = random ?? Random.Shared;

            ApplyTelemetryFlags(telemetry.CurrentValue);
            _telemetryChangeSubscription = telemetry.OnChange((opts, _) => ApplyTelemetryFlags(opts)); // (2)
        }

        public void Dispose() 
            => _telemetryChangeSubscription?.Dispose();                            

        private void ApplyTelemetryFlags(GoogleTelemetryOptions o)
        {
            _tracingEnabled = o.EnableTracing;
            _metricsEnabled = o.EnableMetrics;
        }

        public async Task<T> ExecuteAsync<T>(
            Func<CancellationToken, Task<T>> action,
            RetryExecutionContext context,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(action);
            cancellationToken.ThrowIfCancellationRequested();

            var options = context.RetryOptions;
            var timeProvider = context.TimeProvider;
            var deadline = context.Deadline;

            // Fast path: policy disabled.
            if (!options.Enabled || options.MaxRetries <= 0)
                return await action(cancellationToken).ConfigureAwait(false);

            using var activity = _tracingEnabled
                ? RetryTelemetry.ActivitySource.StartActivity("GoogleCredential.Retry")
                : null;

            activity?.SetTag("retry.max", options.MaxRetries);
            activity?.SetTag("retry.deadline_utc", deadline.UtcDateTime);

            // (6) Convert the absolute deadline to a monotonic budget ONCE, then measure with timestamps.
            var startTimestamp = timeProvider.GetTimestamp();
            var budget = deadline - timeProvider.GetUtcNow();

            var attempt = 0;
            var currentDelay = options.InitialDelay;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Deadline guard BEFORE attempting (cheap fast-fail).
                var elapsedBeforeAttempt = timeProvider.GetElapsedTime(startTimestamp);                // (6)
                if (elapsedBeforeAttempt >= budget)
                {
                    RetryLog.DeadlineExhausted(_logger, attempt, elapsedBeforeAttempt.TotalMilliseconds);
                    if (_metricsEnabled)
                        RetryTelemetry.FailureCounter.Add(1, new KeyValuePair<string, object?>("reason", "deadline_exhausted"));
                    activity?.SetStatus(ActivityStatusCode.Error, "Deadline exhausted");
                    throw new TimeoutException(
                        $"Retry deadline exhausted after {attempt} attempt(s) ({elapsedBeforeAttempt.TotalMilliseconds:F0}ms).");
                }

                var attemptStart = timeProvider.GetTimestamp();                                        
                                                                                                       
                var remaining = budget - elapsedBeforeAttempt;
                var attemptTimeout = options.PerAttemptTimeout > TimeSpan.Zero && options.PerAttemptTimeout < remaining
                    ? options.PerAttemptTimeout
                    : remaining;

                try
                {
                    var result = await ExecuteAttemptAsync(action, options.PerAttemptTimeout, timeProvider, cancellationToken)
                        .ConfigureAwait(false);

                    RecordAttemptDuration(timeProvider, attemptStart, "success");                      // (4)

                    if (attempt > 0)
                    {
                        if (_metricsEnabled) RetryTelemetry.SuccessCounter.Add(1);
                        activity?.SetTag("retry.recovered_after", attempt);
                        RetryLog.Recovered(_logger, attempt);
                    }

                    return result;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    RecordAttemptDuration(timeProvider, attemptStart, "cancelled");                    // (4)
                    if (_metricsEnabled)
                        RetryTelemetry.FailureCounter.Add(1, new KeyValuePair<string, object?>("reason", "user_cancelled"));
                    throw;
                }
                catch (Exception ex) when (ShouldRetry(ex, attempt, options))
                {
                    RecordAttemptDuration(timeProvider, attemptStart, "failure");                      // (4)

                    attempt++;
                    if (_metricsEnabled) RetryTelemetry.AttemptsCounter.Add(1);

                    var (effectiveDelay, reason) = ComputeDelay(ex, options, timeProvider, ref currentDelay, attempt, activity);
                    if (_metricsEnabled) RetryTelemetry.BackoffDelay.Record(effectiveDelay.TotalMilliseconds);

                    // Deadline guard AFTER computing the delay.
                    var elapsed = timeProvider.GetElapsedTime(startTimestamp);                         // (6)
                    if (elapsed + effectiveDelay >= budget)
                    {
                        RetryLog.DeadlineExhausted(_logger, attempt, elapsed.TotalMilliseconds);
                        if (_metricsEnabled)
                            RetryTelemetry.FailureCounter.Add(1, new KeyValuePair<string, object?>("reason", "deadline_exhausted"));
                        activity?.SetStatus(ActivityStatusCode.Error, "Deadline exhausted");
                        throw new TimeoutException(
                            $"Retry deadline exhausted after {attempt} attempt(s) ({elapsed.TotalMilliseconds:F0}ms).", ex);
                    }

                    
                    RetryLog.TransientRetry(_logger, ex, effectiveDelay.TotalMilliseconds, attempt, options.MaxRetries, reason);
                    try
                    {
                        await Task.Delay(effectiveDelay, timeProvider, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        if (_metricsEnabled)
                            RetryTelemetry.FailureCounter.Add(1, new KeyValuePair<string, object?>("reason", "user_cancelled"));
                        throw;
                    }

                }
                catch (Exception ex)
                {
                    RecordAttemptDuration(timeProvider, attemptStart, "failure");                      // (4)

                    // (1) Distinguish "transient but out of retries" from "not transient at all".
                    var failureReason = TransientExceptionClassifier.IsTransient(ex)
                        ? "retries_exhausted"
                        : "non_transient";

                    if (_metricsEnabled)
                        RetryTelemetry.FailureCounter.Add(1, new KeyValuePair<string, object?>("reason", failureReason));
                    activity?.SetStatus(ActivityStatusCode.Error, failureReason);
                    throw;
                }
            
            }
        
        }


        // ─────────────────────────────────────────────────────────────────
        // Attempt execution (per-attempt timeout)
        // ─────────────────────────────────────────────────────────────────

        private static async Task<T> ExecuteAttemptAsync<T>(
            Func<CancellationToken, Task<T>> action,
            TimeSpan perAttemptTimeout,
            TimeProvider timeProvider,
            CancellationToken outerCt)
        {
            if (perAttemptTimeout <= TimeSpan.Zero)
                return await action(outerCt).ConfigureAwait(false);

            using var linked = CancellationTokenSource.CreateLinkedTokenSource(outerCt);

            using var timer = timeProvider.CreateTimer(
                static s =>
                {
                    try
                    {
                        ((CancellationTokenSource)s!).Cancel();
                    }
                    catch (ObjectDisposedException)
                    {
                        /* race with disposal: ignore */
                    }
                },
                linked,
                perAttemptTimeout,
                Timeout.InfiniteTimeSpan);

            try
            {
                return await action(linked.Token).ConfigureAwait(false);
            }
            // (3) Only attribute to OUR timer if the linked token was cancelled and the caller did not cancel.
            catch (OperationCanceledException oce) when (linked.IsCancellationRequested && !outerCt.IsCancellationRequested)
            {
                throw new TimeoutException(
                    $"Credential attempt timed out after {perAttemptTimeout.TotalSeconds:F1}s.", oce);
            }
        }

        // ─────────────────────────────────────────────────────────────────
        // Telemetry helper (4)
        // ─────────────────────────────────────────────────────────────────

        private void RecordAttemptDuration(TimeProvider timeProvider, long attemptStart, string outcome)
        {
            if (!_metricsEnabled)
                return;

            RetryTelemetry.AttemptDuration.Record(
                timeProvider.GetElapsedTime(attemptStart).TotalMilliseconds,
                new KeyValuePair<string, object?>("outcome", outcome));
        }

        // ─────────────────────────────────────────────────────────────────
        // Retry decision
        // ─────────────────────────────────────────────────────────────────

        private static bool ShouldRetry(Exception ex, int attempt, GoogleRetryOptions options)
            => attempt < options.MaxRetries
            && ex is not OperationCanceledException
            && TransientExceptionClassifier.IsTransient(ex);

        // ─────────────────────────────────────────────────────────────────
        // Backoff calculation (Retry-After authoritative, else exponential+jitter)
        // ─────────────────────────────────────────────────────────────────

        private (TimeSpan delay, string reason) ComputeDelay(
            Exception ex,
            GoogleRetryOptions options,
            TimeProvider timeProvider,
            ref TimeSpan currentDelay,
            int attempt,
            Activity? activity)
        {
            if (options.RespectRetryAfter && RetryAfterExtractor.TryGet(ex, out var retryAfter, timeProvider))
            {
                var capped = retryAfter > options.MaxRetryAfter ? options.MaxRetryAfter : retryAfter;
                activity?.SetTag("retry.retry_after_sec", capped.TotalSeconds);
                RetryLog.RetryAfterHonored(_logger, capped.TotalSeconds, attempt, options.MaxRetries);
                return (capped, "retry_after");
            }

            var jitter = 1.0 + (_random.NextDouble() * 2.0 - 1.0) * options.JitterRatio;
            var backoff = TimeSpan.FromMilliseconds(currentDelay.TotalMilliseconds * jitter);

            // Optional hardening: jitter must not push the delay above the configured maximum.
            if (backoff > options.MaxDelay)
                backoff = options.MaxDelay;

            var next = currentDelay.TotalMilliseconds * 2.0;
            currentDelay = next >= options.MaxDelay.TotalMilliseconds
                ? options.MaxDelay
                : TimeSpan.FromMilliseconds(next);

            return (backoff, "exponential_jitter");
        }

    }

}
