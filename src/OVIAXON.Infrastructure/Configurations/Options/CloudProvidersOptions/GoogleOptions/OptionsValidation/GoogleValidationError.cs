namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{
    public sealed record GoogleValidationError(
        string Path,
        string Message,
        bool IsSecurityCritical = false);

}