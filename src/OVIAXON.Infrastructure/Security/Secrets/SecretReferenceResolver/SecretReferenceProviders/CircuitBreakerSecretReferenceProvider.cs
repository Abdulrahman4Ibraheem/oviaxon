using OVIAXON.Infrastructure.Cloud.Secrets;
using System;
using System.Collections.Generic;
using System.Text;


namespace OVIAXON.Infrastructure.Security.Secrets
{
    
    internal sealed class CircuitBreakerSecretReferenceProvider : ISecretReferenceProvider
    {

        private enum Permit
        {
            Allowed,
            Probe,
            Rejected
        }

        private enum CircuitState
        {
            Closed = 0,
            Open,
            HalfOpen
        }

        private readonly ISecretReferenceProvider _inner;
        private readonly CircuitBreakerOptions _options;
        private readonly ILogger<CircuitBreakerSecretReferenceProvider> _logger;
        private readonly TimeProvider _timeProvider;

        private readonly object _gate = new();
        private CircuitState _state = CircuitState.Closed;
        private int _consecutiveFailures;
        private long _openedAt;          // TimeProvider timestamp
        private bool _probeInFlight;

        public string Scheme => _inner.Scheme;

        public CircuitBreakerSecretReferenceProvider(
            ISecretReferenceProvider inner,
            IOptions<CircuitBreakerOptions> options,
            ILogger<CircuitBreakerSecretReferenceProvider> logger,
            TimeProvider timeProvider)
        {
            ArgumentNullException.ThrowIfNull(inner);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(logger);
            ArgumentNullException.ThrowIfNull(timeProvider);

            _inner = inner;
            _options = options.Value;
            _logger = logger;
            _timeProvider = timeProvider;

            if (_options.FailureThreshold <= 0)
                throw new InvalidOperationException("FailureThreshold must be positive.");
            if (_options.OpenDuration <= TimeSpan.Zero)
                throw new InvalidOperationException("OpenDuration must be positive.");
        }

        public async ValueTask<string?> ResolveAsync(
            SecretReference reference,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference.Resource);

            var permit = TryAcquire();

            if (permit == Permit.Rejected)
            {
                _logger.LogWarning("CircuitBreaker: Open. Skipping {Scheme}.", _inner.Scheme);
                throw new SecretResolutionException(
                    $"Circuit breaker is open for scheme '{_inner.Scheme}'. Try again after {_options.OpenDuration}.");
            }

            var judged = false;

            try
            {
                var result = await _inner.ResolveAsync(reference, cancellationToken).ConfigureAwait(false);
                judged = true;
                OnSuccess(permit);
                return result;
            }
            catch (Exception ex) when (ex is not OperationCanceledException and not SecretReferenceFormatException)
            {
                judged = true;
                OnFailure(permit);
                throw;
            }
            finally
            {
                // Cancelled / caller error: neither a success nor a service failure. Free the probe slot.
                if (!judged && permit == Permit.Probe)
                    ReleaseProbe();
            }
        }

        private Permit TryAcquire()
        {
            lock (_gate)
            {
                switch (_state)
                {
                    case CircuitState.Closed:
                        return Permit.Allowed;

                    case CircuitState.Open:
                        if (_timeProvider.GetElapsedTime(_openedAt) < _options.OpenDuration)
                            return Permit.Rejected;

                        _state = CircuitState.HalfOpen;
                        _probeInFlight = true;
                        _logger.LogInformation("CircuitBreaker: HalfOpen, probing {Scheme}.", _inner.Scheme);
                        return Permit.Probe;

                    default: // HalfOpen
                        if (_probeInFlight)
                            return Permit.Rejected;

                        _probeInFlight = true;
                        return Permit.Probe;

                }

            }

        }

        private void OnSuccess(Permit permit)
        {
            lock (_gate)
            {
                if (permit == Permit.Probe)
                {
                    _state = CircuitState.Closed;
                    _consecutiveFailures = 0;
                    _probeInFlight = false;
                    _logger.LogInformation("CircuitBreaker: Closed after successful probe for {Scheme}.", _inner.Scheme);
                    return;
                }

                // A late success from a call that began before the circuit opened must not close it.
                if (_state == CircuitState.Closed)
                    _consecutiveFailures = 0;
            }
        }

        private void OnFailure(Permit permit)
        {
            lock (_gate)
            {
                if (permit == Permit.Probe)
                {
                    Open();
                    return;
                }

                if (_state != CircuitState.Closed)
                    return; // late failure while already open

                _consecutiveFailures++;

                if (_consecutiveFailures >= _options.FailureThreshold)
                    Open();
            }
        }

        private void ReleaseProbe()
        {
            lock (_gate)
            {
                _probeInFlight = false; // stay HalfOpen: the next caller becomes the probe
            }
        }

        // Must be called inside the lock.
        private void Open()
        {
            _state = CircuitState.Open;
            _openedAt = _timeProvider.GetTimestamp();
            _probeInFlight = false;
            _logger.LogError(
                "CircuitBreaker opened for {Scheme} after {Failures} failures.",
                _inner.Scheme, _consecutiveFailures);

        }

    }

}


