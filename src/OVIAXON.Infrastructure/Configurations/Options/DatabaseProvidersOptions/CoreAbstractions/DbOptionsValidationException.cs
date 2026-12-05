
namespace OVIAXON.Infrastructure.Configurations.Options.Database
{
    public sealed class DbOptionsValidationException : Exception
    {
        public IReadOnlyList<string> Errors { get; }
        public DbOptionsValidationException(IReadOnlyList<string> errors)
            : base("Database version failed validation:\n - " + string.Join("\n - ", errors))
        {
            Errors = errors;
        }

    }
}
