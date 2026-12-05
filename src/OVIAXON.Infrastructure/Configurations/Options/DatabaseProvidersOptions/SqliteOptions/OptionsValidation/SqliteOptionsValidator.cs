
namespace OVIAXON.Infrastructure.Configurations.Options.Database.SqliteOptions
{
    internal sealed class SqliteOptionsValidator : IValidateOptions<SqliteOptions>
    {

        private SqlitePragmaOptionsValidator _pragmaOptionsValidator = 
            new SqlitePragmaOptionsValidator();

        public ValidateOptionsResult Validate(string? name, SqliteOptions o)
        {
            var failures = new List<string>();

            if (!o.UseInMemoryDatabase && string.IsNullOrWhiteSpace(o.DataSource))
                failures.Add($"{nameof(o.DataSource)} is required unless {nameof(o.UseInMemoryDatabase)} is set to true.");

            if (o.UseInMemoryDatabase && o.Cache != SqliteCacheMode.Shared && o.Pooling)
                failures.Add("In-memory database requires Cache=Shared for Pooling to persist data across connections.");

            if (string.IsNullOrWhiteSpace(o.SecretReference.Resource))
                failures.Add($"{nameof(o.SecretReference)} is required.");

            var result = _pragmaOptionsValidator.Validate(null, o.PragmaOptions);
            if (result.Failed)
                failures.Add($"{nameof(o.PragmaOptions)} is required");

            return failures.Count > 0
                ? ValidateOptionsResult.Fail(failures)
                : ValidateOptionsResult.Success;

        }

    }

}