namespace OVIAXON.Infrastructure.Configurations.Options.Database.SqlServerOptions
{
    internal sealed class SqlServerOptionsValidator : IValidateOptions<SqlServerOptions>
    {
        public ValidateOptionsResult Validate(string? name, SqlServerOptions o)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(o.Server))
                failures.Add($"{nameof(o.Server)} is required.");

            if (o.Port is < 1 or > 65535)
                failures.Add($"{nameof(o.Port)} must be between 1 and 65535. Current: {o.Port}");

            if (o.IntegratedSecurity && !string.IsNullOrEmpty(o.UserID))
                failures.Add($"{nameof(o.IntegratedSecurity)}=true is incompatible with a non-empty {nameof(o.UserID)}.");

            if (!o.IntegratedSecurity && o.Authentication == SqlAuthenticationMethod.NotSpecified && string.IsNullOrEmpty(o.UserID))
                failures.Add($"Either {nameof(o.IntegratedSecurity)}, an {nameof(o.Authentication)} mode, or {nameof(o.UserID)} must be configured.");

            if (o.MinPoolSize > o.MaxPoolSize)
                failures.Add($"{nameof(o.MinPoolSize)} ({o.MinPoolSize}) cannot exceed {nameof(o.MaxPoolSize)} ({o.MaxPoolSize}).");

            if (o.TrustServerCertificate && o.Encrypt == SqlConnectionEncryptOption.Strict)
                failures.Add($"{nameof(o.TrustServerCertificate)}=true is rejected by the driver when {nameof(o.Encrypt)}=Strict.");

            if (o.MultiSubnetFailover && !string.IsNullOrEmpty(o.FailoverPartner))
                failures.Add($"{nameof(o.MultiSubnetFailover)} and {nameof(o.FailoverPartner)} are mutually exclusive.");

            if (o.PacketSize < 512 || o.PacketSize > 32767)
                failures.Add($"{nameof(o.PacketSize)} must be between 512 and 32767. Current: {o.PacketSize}");

            if (string.IsNullOrWhiteSpace(o.SecretReference.Resource))
                failures.Add($"{nameof(o.SecretReference)} is required.");

            return failures.Count > 0
                ? ValidateOptionsResult.Fail(failures)
                : ValidateOptionsResult.Success;
        }
    }

}