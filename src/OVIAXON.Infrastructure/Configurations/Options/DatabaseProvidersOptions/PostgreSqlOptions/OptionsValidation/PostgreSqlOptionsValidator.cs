namespace OVIAXON.Infrastructure.Configurations.Options.Database.PostgreSqlOptions
{

    internal sealed class PostgreSqlOptionsValidator : IValidateOptions<PostgreSqlOptions>
    {
        public ValidateOptionsResult Validate(string? name, PostgreSqlOptions o)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(o.Host))
                failures.Add($"{nameof(o.Host)} is required.");

            if (string.IsNullOrWhiteSpace(o.Database))
                failures.Add($"{nameof(o.Database)} is required.");

            if (o.Port is < 1 or > 65535)
                failures.Add($"{nameof(o.Port)} must be between 1 and 65535. Current: {o.Port}");

            if (o.MinPoolSize > o.MaxPoolSize)
                failures.Add($"{nameof(o.MinPoolSize)} ({o.MinPoolSize}) cannot exceed {nameof(o.MaxPoolSize)} ({o.MaxPoolSize}).");

            // دمج شروط SSL
            if (o.SslMode is SslMode.VerifyCA or SslMode.VerifyFull && string.IsNullOrEmpty(o.RootCertificate))
                failures.Add($"{nameof(o.SslMode)}={o.SslMode} requires {nameof(o.RootCertificate)} to be set.");

            if (o.Multiplexing && o.MaxAutoPrepare > 0)
                failures.Add($"{nameof(o.Multiplexing)} is incompatible with {nameof(o.MaxAutoPrepare)} > 0.");

            if (o.TcpKeepAlive && o.KeepAliveSeconds > 0)
                failures.Add($"{nameof(o.TcpKeepAlive)} and {nameof(o.KeepAliveSeconds)} are alternative mechanisms; do not enable both.");

            if (string.IsNullOrWhiteSpace(o.SecretReference.Resource))
                failures.Add($"{nameof(o.SecretReference)} is required.");

            return failures.Count > 0
                ? ValidateOptionsResult.Fail(failures)
                : ValidateOptionsResult.Success;
        }
    
    }

}