namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    /// <summary>
    /// Narrow validation context. Service validators receive only cross-cutting values they actually
    /// need instead of the complete GoogleCloudOptions aggregate.
    /// </summary>
    internal sealed class GoogleValidationContext
    {
        public GoogleSecurityOptions SecurityOptions { get; }

        public GoogleDeploymentEnvironment Environment { get; }

        public GoogleValidationContext(GoogleCloudOptions root)
        {
            ArgumentNullException.ThrowIfNull(root);

            SecurityOptions = root.SecurityOptions;
            Environment = root.Environment;
        }

    }

}