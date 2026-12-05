namespace OVIAXON.Infrastructure.Configurations.Options.Database.MySqlOptions
{

    internal sealed class MySqlOptionsValidator : IValidateOptions<MySqlOptions>
    {
        public ValidateOptionsResult Validate(string? name, MySqlOptions o)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(o.Server))
                failures.Add($"{nameof(o.Server)} is required.");

            if (string.IsNullOrWhiteSpace(o.Database))
                failures.Add($"{nameof(o.Database)} is required.");

            if (o.Port is < 1 or > 65535)
                failures.Add($"{nameof(o.Port)} must be between 1 and 65535. Current: {o.Port}");

            if (o.MinPoolSize > o.MaxPoolSize)
                failures.Add($"{nameof(o.MinPoolSize)} ({o.MinPoolSize}) cannot exceed {nameof(o.MaxPoolSize)} ({o.MaxPoolSize}).");

            // دمج شروط SSL لتقليل التكرار
            if (o.SslMode is MySqlSslMode.VerifyCA or MySqlSslMode.VerifyFull && string.IsNullOrEmpty(o.SslCa))
                failures.Add($"{nameof(o.SslMode)}={o.SslMode} requires {nameof(o.SslCa)} to be set.");

            if (o.ConnectionProtocol == MySqlConnectionProtocol.NamedPipe && string.IsNullOrEmpty(o.PipeName))
                failures.Add($"{nameof(o.ConnectionProtocol)}=NamedPipe requires {nameof(o.PipeName)} to be set.");

            if(string.IsNullOrWhiteSpace(o.SecretReference.Resource))
                failures.Add($"{nameof(o.SecretReference)} is required.");

            return failures.Count > 0
                ? ValidateOptionsResult.Fail(failures)
                : ValidateOptionsResult.Success;

        }

    }

}