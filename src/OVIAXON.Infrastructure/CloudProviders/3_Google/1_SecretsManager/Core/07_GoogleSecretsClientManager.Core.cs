// ==================================================
// FILE: GoogleSecretsClientManager.Core.cs
// Lifecycle, concurrency control, the single RPC pipeline and error mapping.
//
// Concurrency model
//  * The manager is immutable after construction; every piece of shared mutable state is touched
//    only through Interlocked/Volatile, a SemaphoreSlim, or a TaskCompletionSource.
//  * _gate (SemaphoreSlim) caps in-flight RPCs. It is never held while waiting for another gate
//    (no nested acquisition anywhere) => no lock-ordering deadlocks. Waiting is bounded
//    (MaxQueueWait) => overload fails fast instead of piling up tasks.
//  * _activeOperations + _disposeState implement a drain-on-dispose protocol (see Enter/Exit).
// ==================================================

using System.Threading.RateLimiting;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed partial class GoogleSecretsClientManager :
        ISecretValueLeaseReader, IEmptySecretContainerManager, ISecretVersionStateManager,
        ISecretVersionDestructionManager, ISecretScheduledVersionRecoveryManager,
        IAsyncDisposable, IDisposable
    {
        private const string ProviderName = "Google";

        /// <summary>Documented Secret Manager payload limit.</summary>
        internal const int MaxPayloadBytes = 64 * 1024;

        // Google secrets have labels + annotations but no "description" / "content type" fields.
        // We persist them as annotations under these reserved keys.
        internal const string DescriptionAnnotationKey = "oviaxon.description";
        internal const string ContentTypeAnnotationKey = "oviaxon.content-type";

        private readonly IGoogleSecretManagerClientFactory _clients;
        private readonly GoogleSecretsClientManagerSettings _settings;
        private readonly ILogger<GoogleSecretsClientManager> _logger;
        private readonly FrozenSet<string> _allowedProjects;
        private readonly SemaphoreSlim _gate;
        private readonly CallSettings _timeoutSettings;
        private readonly TaskCompletionSource _drained = new(TaskCreationOptions.RunContinuationsAsynchronously);

        private int _activeOperations;
        private int _disposeState; // 0 = running, 1 = disposing/disposed

        private readonly bool _readOnly;   // في الـ constructor: _readOnly = settings.AccessMode == GoogleServiceAccessMode.ReadOnly;
        private readonly RateLimiter? _rateLimiter;

        public GoogleSecretsClientManager(
            IGoogleSecretManagerClientFactory clients,
            GoogleSecretsClientManagerSettings settings,
            ILogger<GoogleSecretsClientManager> logger)
        {
            ArgumentNullException.ThrowIfNull(clients);
            ArgumentNullException.ThrowIfNull(settings);
            ArgumentNullException.ThrowIfNull(logger);
            
            _clients = clients;
            _settings = settings;
            _logger = logger;
            _allowedProjects = CreateAllowedProjects(settings);

            _readOnly = settings.AccessMode == GoogleServiceAccessMode.ReadOnly;
            _rateLimiter = CreateRateLimiter(settings);
            
            _gate = new SemaphoreSlim(settings.MaxConcurrentRequests, settings.MaxConcurrentRequests);
            _timeoutSettings = CallSettings.FromExpiration(
                Google_Api_Gax_Expiration.FromTimeout(settings.RequestTimeout));
        }


        public CloudProvider Provider => CloudProvider.Google;

        /// <summary>Capabilities this manager actually implements (not merely what Google offers).</summary>
        public SecretProviderFeatures Features { get; } =
            SecretProviderFeatures.EmptySecretContainer
            | SecretProviderFeatures.VersionEnableDisable
            | SecretProviderFeatures.VersionDestroy
            | SecretProviderFeatures.DelayedVersionDestroyRecovery
            | SecretProviderFeatures.VersionStages
            | SecretProviderFeatures.SecretExpiration
            | SecretProviderFeatures.RegionReplication;


        private void EnsureProjectAllowed(string projectId, string parameterName)
        {
            if (_allowedProjects.Count != 0 && !_allowedProjects.Contains(projectId))
                throw new ArgumentException("Project is not allowed by configuration.", parameterName);
        }

        // ------------------------------------------------------------------ lifecycle

        private readonly struct OperationScope(GoogleSecretsClientManager owner) : IDisposable
        {
            public void Dispose() => owner.Exit();
        }

        /// <summary>
        /// Increment FIRST, then check the dispose flag (and undo on failure). Together with
        /// DisposeAsync (set flag FIRST, then read the counter) this guarantees: an operation either
        /// is rejected, or is counted before dispose looks at the counter. Never both missed.
        /// </summary>
        private OperationScope Enter()
        {
            Interlocked.Increment(ref _activeOperations);
            if (Volatile.Read(ref _disposeState) != 0)
            {
                Exit();
                throw new ObjectDisposedException(nameof(GoogleSecretsClientManager));
            }

            return new OperationScope(this);
        }

        private void Exit()
        {
            if (Interlocked.Decrement(ref _activeOperations) == 0 && Volatile.Read(ref _disposeState) != 0)
                _drained.TrySetResult();
        }

        public async ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposeState, 1) != 0)
                return;

            if (Volatile.Read(ref _activeOperations) == 0)
                _drained.TrySetResult();

            try
            {
                await _drained.Task.WaitAsync(_settings.ShutdownGracePeriod).ConfigureAwait(false);
                _gate.Dispose(); // only when nothing can still Release() it
                _rateLimiter?.Dispose();
            }
            catch (TimeoutException)
            {
                LogDisposeDrainTimedOut(Volatile.Read(ref _activeOperations));
            }
        }

        public void Dispose()
            => DisposeAsync().AsTask().GetAwaiter().GetResult();

        // ------------------------------------------------------------------ the RPC pipeline

        private CallSettings BuildCallSettings(CancellationToken cancellationToken) =>
            cancellationToken.CanBeCanceled
            ? CallSettings.FromCancellationToken(cancellationToken).MergedWith(_timeoutSettings)
            : _timeoutSettings;


        private async ValueTask<SecretManagerServiceClient> AcquireClientAsync(
            string? locationId,
            CancellationToken cancellationToken)
        {

            try
            {
                return await _clients.GetClientAsync(locationId, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not (OperationCanceledException or SecretProviderException or ArgumentException))
            {
                // Credential factory failures (kill switch, disabled integration, bad config...) are
                // surfaced through the unified error type.
                throw new SecretProviderException(
                    "Failed to initialise the Google Secret Manager client.", ex, ProviderName);
            }
        }

        /// <summary>
        /// Every RPC goes through here: client lookup -> bounded wait for a slot -> deadline +
        /// cancellation -> error mapping -> metrics. Callers pass a STATIC lambda and a request
        /// object, so the hot path allocates no closures.
        /// </summary>
        /// <summary>
        /// Every RPC goes through here: client lookup -> bounded wait for a slot -> deadline +
        /// cancellation -> error mapping -> metrics. Callers pass a STATIC lambda and a request
        /// object, so the hot path allocates no closures.
        /// </summary>
        private async Task<TResponse> InvokeAsync<TRequest, TResponse>(
            string operation,
            string? locationId,
            string resource,
            TRequest request,
            Func<SecretManagerServiceClient, TRequest, CallSettings, Task<TResponse>> call,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var started = Stopwatch.GetTimestamp();

            // Activity يخصص ذاكرة فقط إذا كان هناك Listener (مثل OpenTelemetry). هذا مقبول جداً.
            using var activity = GoogleSecretsTelemetry.Source.StartActivity(operation, ActivityKind.Client);

            // إضافة Tags إلى الـ Activity لتحسين التتبع (Distributed Tracing)
            activity?.SetTag("rpc.system", "gcp.secretmanager");
            activity?.SetTag("rpc.location", locationId ?? "global");

            var outcome = GoogleSecretsTelemetry.Outcome.Failure;

            try
            {
                var client = await AcquireClientAsync(locationId, cancellationToken).ConfigureAwait(false);

                await AcquireRatePermitAsync(resource, cancellationToken).ConfigureAwait(false);

                // محاولة الحصول على Slot
                if (!await _gate.WaitAsync(_settings.MaxQueueWait, cancellationToken).ConfigureAwait(false))
                {
                    // ✅ إصلاح 1: تسجيلها كـ Timeout لأنها مشكلة وقت وازدحام، وليست فشلاً في الخادم.
                    outcome = GoogleSecretsTelemetry.Outcome.Timeout;
                    throw new SecretRateLimitException(
                        "Too many concurrent Secret Manager requests; the local limiter is saturated.",
                        providerName: ProviderName,
                        providerErrorCode: "LocalLimiterSaturated",
                        resource: resource);
                }

                try
                {
                    // استدعاء gRPC
                    var result = await call(client, request, BuildCallSettings(cancellationToken)).ConfigureAwait(false);
                    outcome = GoogleSecretsTelemetry.Outcome.Success;
                    return result;

                }
                finally
                {
                    // يجب تحرير الـ Slot دائماً حتى لو فشل الاستدعاء
                    _gate.Release();
                }
            }
            catch (RpcException ex) when (cancellationToken.IsCancellationRequested && ex.StatusCode == StatusCode.Cancelled)
            {
                outcome = GoogleSecretsTelemetry.Outcome.Canceled;
                throw new OperationCanceledException(cancellationToken);
            }
            catch (RpcException ex)
            {
                // ✅ إصلاح 2: التمييز بين انتهاء المهلة (Timeout) وفشل الخادم (Failure)
                outcome = ex.StatusCode == StatusCode.DeadlineExceeded
                    ? GoogleSecretsTelemetry.Outcome.Timeout
                    : GoogleSecretsTelemetry.Outcome.Failure;

                activity?.SetStatus(ActivityStatusCode.Error, ex.StatusCode.ToString());
                LogOperationFailed(ex, operation, ex.StatusCode);
                throw MapRpcException(ex, operation, resource);
            }
            catch (OperationCanceledException)
            {
                // إذا ألغى المستخدم الطلب
                outcome = GoogleSecretsTelemetry.Outcome.Canceled;
                throw;
            }
            catch (SecretProviderException)
            {
                // ✅ إصلاح 3: لا نغير الـ outcome هنا إذا كان قد تم تعيينه مسبقاً (مثل Timeout)
                // إذا لم يتم تعيينه (كان Success)، نجعله Failure.
                

                activity?.SetStatus(ActivityStatusCode.Error);
                throw;
            }
            finally
            {
                var elapsed = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
                GoogleSecretsTelemetry.Record(operation, outcome, elapsed);
            }

        }

        // ------------------------------------------------------------------ error mapping

        private enum ErrorKind : byte
        {
            Generic,
            NotFound,
            Denied,
            Conflict,
            RateLimit,
            Transient,
            Unsupported
        }

        private static readonly FrozenDictionary<StatusCode, ErrorKind> ErrorKinds =
            new Dictionary<StatusCode, ErrorKind>
            {
                [StatusCode.NotFound] = ErrorKind.NotFound,
                [StatusCode.PermissionDenied] = ErrorKind.Denied,
                [StatusCode.Unauthenticated] = ErrorKind.Denied,
                [StatusCode.AlreadyExists] = ErrorKind.Conflict,
                [StatusCode.FailedPrecondition] = ErrorKind.Conflict,
                [StatusCode.Aborted] = ErrorKind.Conflict,
                [StatusCode.ResourceExhausted] = ErrorKind.RateLimit,
                [StatusCode.Unavailable] = ErrorKind.Transient,
                [StatusCode.DeadlineExceeded] = ErrorKind.Transient,
                [StatusCode.Internal] = ErrorKind.Transient,
                [StatusCode.Unimplemented] = ErrorKind.Unsupported
            }.ToFrozenDictionary();

        /// <summary>
        /// Messages contain the operation, status and resource identifier only. The server-provided
        /// detail text stays in InnerException and is never copied into Message.
        /// </summary>
        private static SecretProviderException MapRpcException(RpcException ex, string operation, string resource)
        {
            var code = ex.StatusCode.ToString();
            var message = $"Google Secret Manager operation '{operation}' failed with status {code}.";

            if (!ErrorKinds.TryGetValue(ex.StatusCode, out var kind))
                kind = ErrorKind.Generic;

            return kind switch
            {
                ErrorKind.NotFound when resource.Contains("/versions/", StringComparison.Ordinal) =>
                    new SecretVersionNotFoundException(message, ex, ProviderName, code, resource),
                ErrorKind.NotFound => new SecretNotFoundException(message, ex, ProviderName, code, resource),
                ErrorKind.Denied => new SecretAccessDeniedException(message, ex, ProviderName, code, resource),
                ErrorKind.Conflict => new SecretConflictException(message, ex, ProviderName, code, resource),
                ErrorKind.RateLimit => new SecretRateLimitException(message, ex, ProviderName, code, resource),
                ErrorKind.Unsupported => new SecretCapabilityNotSupportedException(message, ex, ProviderName, code, resource),
                ErrorKind.Transient => new SecretProviderException(message, ex, ProviderName, code, resource, isTransient: true),
                _ => new SecretProviderException(message, ex, ProviderName, code, resource)
            };
        }

        private static SecretProviderException AsProviderException(Exception ex) => ex switch
        {
            SecretProviderException provider => provider,
            ArgumentException argument => new SecretProviderException(
                $"Invalid request: {argument.Message}", argument, ProviderName, "InvalidArgument"),
            _ => new SecretProviderException("Unexpected failure while processing the request.", ex, ProviderName)
        };

        // ------------------------------------------------------------------ logging (source generated, zero-alloc when disabled)

        [LoggerMessage(EventId = 1, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
            Message = "Google Secret Manager operation {Operation} failed with status {Status}.")]
        private partial void LogOperationFailed(Exception exception, string operation, StatusCode status);

        [LoggerMessage(EventId = 2, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
            Message = "Cleanup of partially created secret {Resource} failed.")]
        private partial void LogCleanupFailed(Exception exception, string resource);

        [LoggerMessage(EventId = 3, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
            Message = "Dispose timed out waiting for {ActiveOperations} in-flight operation(s).")]
        private partial void LogDisposeDrainTimedOut(int activeOperations);

        [LoggerMessage(EventId = 4, Level = Microsoft.Extensions.Logging.LogLevel.Information,
            Message = "Secret batch read finished: {Requested} requested, {Unique} unique, {Succeeded} succeeded, {Failed} failed.")]
        private partial void LogBatchCompleted(int requested, int unique, int succeeded, int failed);

        [LoggerMessage(EventId = 5, Level = Microsoft.Extensions.Logging.LogLevel.Information,
            Message = "Secret {Resource} was created but its initial value could not be stored; the empty secret was removed.")]
        private partial void LogCreateRolledBack(string resource);

    }


}


