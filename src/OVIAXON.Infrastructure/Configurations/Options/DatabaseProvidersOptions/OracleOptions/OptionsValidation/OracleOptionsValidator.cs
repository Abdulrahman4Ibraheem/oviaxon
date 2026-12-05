namespace OVIAXON.Infrastructure.Configurations.Options.Database.OracleOptions
{
    
    internal sealed class OracleOptionsValidator : IValidateOptions<OracleOptions>
    {
        public ValidateOptionsResult Validate(string? name, OracleOptions o)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(o.DataSource))
                failures.Add($"{nameof(o.DataSource)} is required.");

            if (o.MinPoolSize > o.MaxPoolSize)
                failures.Add($"{nameof(o.MinPoolSize)} ({o.MinPoolSize}) cannot exceed {nameof(o.MaxPoolSize)} ({o.MaxPoolSize}).");

            if (!string.IsNullOrEmpty(o.ProxyUserId) && string.IsNullOrEmpty(o.UserID))
                failures.Add("Proxy authentication requires a base identity: set UserID/Password.");

            if (o.DbaPrivilege != OracleDbaPrivilege.None && !string.IsNullOrEmpty(o.ProxyUserId))
                failures.Add("DBA privilege escalation cannot be combined with proxy authentication.");

            if (string.IsNullOrWhiteSpace(o.SecretReference.Resource))
                failures.Add($"{nameof(o.SecretReference)} is required.");

            return failures.Count > 0
                ? ValidateOptionsResult.Fail(failures)
                : ValidateOptionsResult.Success;

        }

    }

}