namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal static class ConfigurationSections
    {
        public const string Cloud = "Cloud";
        public const string Amazon = $"{Cloud}:AwsCredentialSourceOptions";
        public const string Azure = $"{Cloud}:Azure";
        public const string Google = $"{Cloud}:GoogleOptions";
    }
}