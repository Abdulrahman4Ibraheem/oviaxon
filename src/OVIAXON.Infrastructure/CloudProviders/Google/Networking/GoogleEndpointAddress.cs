
namespace OVIAXON.Infrastructure.Cloud.Google
{
    public readonly record struct GoogleEndpointAddress(string Host, int Port, string? Scheme)
    {
        public bool IsSecure
            => string.Equals(Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

        public static bool TryParse(string? input, out GoogleEndpointAddress value)
        {
            value = default;
            if (string.IsNullOrWhiteSpace(input))
                return false;
            input = input.Trim();
            if (input.Contains('/') || input.Contains('?') || input.Contains('#') || input.Contains('@'))
            {
                if (!Uri.TryCreate(input, UriKind.Absolute, out Uri? uri) || string.IsNullOrWhiteSpace(uri.Host))
                    return false;
                value = new GoogleEndpointAddress(uri.Host, uri.IsDefaultPort ? DefaultPort(uri.Scheme) : uri.Port, uri.Scheme);
                return true;
            }

            string host = input;
            int port = 443;
            if (input.StartsWith("[", StringComparison.Ordinal))
            {
                int close = input.IndexOf(']');
                if (close <= 0)
                    return false;
                host = input[1..close];
                if (input.Length > close + 1)
                {
                    if (input[close + 1] != ':' || !int.TryParse(input[(close + 2)..], NumberStyles.None, CultureInfo.InvariantCulture, out port))
                        return false;
                }
            }
            else
            {
                int colon = input.LastIndexOf(':');
                if (colon > 0 && input.IndexOf(':') == colon && int.TryParse(input[(colon + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out int parsed))
                {
                    host = input[..colon];
                    port = parsed;
                }
            }

            if (!GoogleHostMatcher.IsValidHostname(host) && !IPAddress.TryParse(host, out _))
                return false;
            value = new GoogleEndpointAddress(host.TrimEnd('.'), port, null);
            return true;
        }

        private static int DefaultPort(string scheme) =>
            string.Equals(scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ? 443 : 80;
    }

}
