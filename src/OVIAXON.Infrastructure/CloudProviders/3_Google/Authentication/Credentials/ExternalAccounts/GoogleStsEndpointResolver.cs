
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal sealed class GoogleStsEndpointResolver : IGoogleStsEndpointResolver
    {
        // Regional STS URL format — GCP official pattern.
        private static readonly Regex RegionalPattern = new(
            @"^[a-z]+-[a-z]+\d+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public string Resolve(GoogleStsEndpointOptions? sts)
        {
            if (sts is null)
            {
                // FIX #6: Default to Global — no more silent dependency on CustomTokenUrl.
                return GoogleCredentialConstants.DefaultStsGlobalUrl;
            }

            return sts.Mode switch
            {
                GoogleStsEndpointMode.Global => GoogleCredentialConstants.DefaultStsGlobalUrl,
                GoogleStsEndpointMode.Regional => ResolveRegional(sts.Region),
                GoogleStsEndpointMode.Custom => ResolveCustom(sts.CustomTokenUrl),
                _ => throw new InvalidOperationException(
                    $"Unsupported STS endpoint mode: {sts.Mode}")
            };
        }

        private static string ResolveRegional(string? region)
        {
            if (string.IsNullOrWhiteSpace(region))
                throw new InvalidOperationException(
                    "StsEndpointOptions:Region is required when StsEndpointOptions:Mode = Regional.");

            if (!RegionalPattern.IsMatch(region))
                throw new InvalidOperationException(
                    $"StsEndpointOptions:Region has invalid format: '{region}'. " +
                    "Expected format: <continent>-<direction><number> (e.g., 'us-central1').");

            return string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                GoogleCredentialConstants.DefaultStsRegionalFormat,
                region);
        }

        private static string ResolveCustom(string? customUrl)
        {
            if (string.IsNullOrWhiteSpace(customUrl))
                throw new InvalidOperationException(
                    "StsEndpointOptions:CustomTokenUrl is required when StsEndpointOptions:Mode = Custom.");

            if (!Uri.TryCreate(customUrl, UriKind.Absolute, out var uri)
                || uri.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException(
                    "StsEndpointOptions:CustomTokenUrl must be an absolute HTTPS URL.");
            }

            return customUrl;
        }
    }

}
