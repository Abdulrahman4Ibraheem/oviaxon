namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal static class AwsLoggedHeaderNames
    {
        public static HashSet<string> CreateDefault()
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "User-Agent",
                "X-Amzn-Trace-Id",
                "X-Amz-Date",
                "X-Amz-SecurityOptions-Token"
            };
        }
    }

}