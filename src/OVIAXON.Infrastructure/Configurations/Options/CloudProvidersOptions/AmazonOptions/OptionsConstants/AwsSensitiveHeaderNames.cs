namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal static class AwsSensitiveHeaderNames
    {
        public static HashSet<string> CreateDefault()
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Authorization",
                "ProxyOptions-Authorization",
                "X-Amz-SecurityOptions-Token",
                "Cookie",
                "Set-Cookie"
            };
        }

    }

}