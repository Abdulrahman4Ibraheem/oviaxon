
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed class GoogleImpersonationLifetimeValidator : IGoogleImpersonationLifetimeValidator
    {
        private readonly ILogger<GoogleImpersonationLifetimeValidator> _logger;

        public GoogleImpersonationLifetimeValidator(
            ILogger<GoogleImpersonationLifetimeValidator> logger)
            => _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        public void Validate(TimeSpan lifetime, string name, bool allowExtendedLifetime)
        {
            if (lifetime <= TimeSpan.Zero)
                throw new InvalidOperationException($"{name} must be greater than zero.");

            if (lifetime > GoogleCredentialConstants.ExtendedMaxImpersonationLifetime)
            {
                throw new InvalidOperationException(
                    $"{name} exceeds the hard maximum of " +
                    $"{GoogleCredentialConstants.ExtendedMaxImpersonationLifetime.TotalHours:0.#} hours.");
            }

            // FIX #11: Enforce AllowExtendedLifetime.
            if (lifetime > GoogleCredentialConstants.DefaultMaxImpersonationLifetime
                && !allowExtendedLifetime)
            {
                throw new InvalidOperationException(
                    $"{name} ({lifetime.TotalHours:0.##}h) exceeds the default maximum " +
                    $"({GoogleCredentialConstants.DefaultMaxImpersonationLifetime.TotalHours:0.#}h). " +
                    "Set AllowExtendedLifetime = true to permit extended lifetimes up to " +
                    $"{GoogleCredentialConstants.ExtendedMaxImpersonationLifetime.TotalHours:0.#}h.");
            }

            if (lifetime > GoogleCredentialConstants.DefaultMaxImpersonationLifetime)
            {
                GoogleCredentialFactoryLog.ExtendedLifetimeApproved(
                    _logger,
                    name,
                    lifetime.TotalHours,
                    GoogleCredentialConstants.DefaultMaxImpersonationLifetime.TotalHours,
                    GoogleCredentialConstants.ExtendedMaxImpersonationLifetime.TotalHours);
            }
        }
    }

}

