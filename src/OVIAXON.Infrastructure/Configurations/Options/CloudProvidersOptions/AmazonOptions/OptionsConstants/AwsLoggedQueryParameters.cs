namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal static class AwsLoggedQueryParameters
    {
        public static HashSet<string> CreateDefault()
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "X-Amz-Date",
                "X-Amz-SecurityOptions-Token"
            };
        }
    }

}