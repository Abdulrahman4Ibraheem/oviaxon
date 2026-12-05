
namespace OVIAXON.Infrastructure.Configurations.Options.Database.SqliteOptions
{

    internal sealed class SqlitePragmaOptionsValidator : IValidateOptions<SqlitePragmaOptions>
    {
        public ValidateOptionsResult Validate(string? name, SqlitePragmaOptions o)
        {
            var failures = new List<string>();

            if (o.BusyTimeoutMs <= 0)
                failures.Add($"{nameof(o.BusyTimeoutMs)} must be greater than 0. Current: {o.BusyTimeoutMs}");

            if (o.CacheSizePages <= 0)
            {
                failures.Add($"{nameof(o.CacheSizePages)} must be greater than 0. Current: {o.CacheSizePages}");
            }
            else if (o.CacheSizePages > 1024 * 1024) // 1 GiB max
            {
                failures.Add($"{nameof(o.CacheSizePages)} " +
                    $"is unreasonably high (max 1,048,576 KiB). Current: {o.CacheSizePages}");
            }

            return failures.Count > 0
                ? ValidateOptionsResult.Fail(failures)
                : ValidateOptionsResult.Success;

        }
        
    }


}
