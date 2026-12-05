using System;
using System.Collections.Generic;
using System.Text;


namespace OVIAXON.Infrastructure.Security.Secrets
{
    internal sealed class RetrySecretReferenceProvider : ISecretReferenceProvider
    {
        private readonly ISecretReferenceProvider _inner;
        private readonly SecretsRetryOptions _options;
        private readonly ILogger<RetrySecretReferenceProvider> _logger;

        public string Scheme => _inner.Scheme;

        public RetrySecretReferenceProvider(
            ISecretReferenceProvider inner,
            IOptions<SecretsRetryOptions> options,
            ILogger<RetrySecretReferenceProvider> logger)
        {
            
            ArgumentNullException.ThrowIfNull(inner);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(logger);

            _inner = inner;
            _options = options.Value;
            _logger = logger;

            if (_options.RetryCount < 0)
                throw new InvalidOperationException("RetryCount cannot be negative.");
            if (_options.RetryCount > 0 && _options.BaseDelay <= TimeSpan.Zero)
                throw new InvalidOperationException("BaseDelay must be positive when retry is enabled.");
            if (_options.MaxDelay < _options.BaseDelay)
                throw new InvalidOperationException("MaxDelay must be greater than or equal to BaseDelay.");
            if (_options.JitterFactor < 0 || _options.JitterFactor > 1)
                throw new InvalidOperationException("JitterFactor must be between 0 and 1.");
        }

        public async ValueTask<string?> ResolveAsync(SecretReference reference, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(reference.Resource);

            var attempt = 0;
            while (true)
            {
                attempt++;
                try
                {
                    return await _inner.ResolveAsync(reference, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex) when (
                    ex is not OperationCanceledException &&
                    ex is not SecretReferenceFormatException &&
                    attempt <= _options.RetryCount &&
                    TransientExceptionClassifier.IsTransient(ex))
                {
                    var baseMs = _options.BaseDelay.TotalMilliseconds;
                    var exponentialMs = _options.UseExponentialBackoff
                        ? baseMs * Math.Pow(2, attempt - 1)
                        : baseMs;
                    var jitterMs = Random.Shared.NextDouble() * _options.JitterFactor * exponentialMs;
                    var delayMs = Math.Min(exponentialMs + jitterMs, _options.MaxDelay.TotalMilliseconds);

                    _logger.LogWarning(ex,
                        "Transient failure resolving {Scheme} secret. Retrying in {Delay}ms (Attempt {Attempt}/{Max}).",
                        _inner.Scheme, (int)delayMs, attempt, _options.RetryCount);

                    await Task.Delay(TimeSpan.FromMilliseconds(delayMs), cancellationToken).ConfigureAwait(false);
                    
                }

            }

        }

    }

}
