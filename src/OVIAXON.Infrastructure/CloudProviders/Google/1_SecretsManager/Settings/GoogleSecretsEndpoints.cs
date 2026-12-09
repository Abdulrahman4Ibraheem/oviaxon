using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Google
{


    internal static class GoogleSecretsEndpoints
    {
        private const string GlobalLocation = "global";
        private const string DefaultUniverse = "googleapis.com";

        // حدود دنيا آمنة
        private const int MaxRawEndpointLength = 512;
        private const int MaxHostLength = 253;   // RFC 1035
        private const int MaxLocationLength = 63;


        // ================== NormalizeLocation ==================

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? NormalizeLocation(ReadOnlySpan<char> location)
        {
            ReadOnlySpan<char> span = location.Trim();
            if (span.IsEmpty)
                return null;

            if (span.Equals(GlobalLocation.AsSpan(), StringComparison.OrdinalIgnoreCase))
                return null;

            return span.ToString();
        }


        // ================== TryNormalizeCustomEndpoint ==================

        public static bool TryNormalizeCustomEndpoint(
            ReadOnlySpan<char> raw,
            [NotNullWhen(true)] out string? hostPort,
            [NotNullWhen(true)] out string? host,
            [NotNullWhen(false)] out string? error)
        {

            hostPort = host = null;
            error = null;

            raw = raw.Trim();

            if (raw.IsEmpty)
            {
                error = "Endpoint is empty.";
                return false;
            }

            if (raw.Length > MaxRawEndpointLength)
            {
                error = "Endpoint is too long.";
                return false;
            }

            foreach (char c in raw)
            {
                if (char.IsControl(c))
                {
                    error = "Endpoint contains control characters.";
                    return false;
                }
            }
            

            bool hasScheme = raw.IndexOf("://".AsSpan(), StringComparison.Ordinal) >= 0;

            string candidate = hasScheme ? raw.ToString() : string.Concat("https://", raw);

            if (!Uri.TryCreate(candidate, UriKind.Absolute, out Uri? uri)
                || !uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                || uri.UserInfo.Length > 0 || uri.Query.Length > 0 || uri.Fragment.Length > 0
                || !string.Equals(uri.AbsolutePath, "/", StringComparison.Ordinal)
                || string.IsNullOrEmpty(uri.Host))
            {
                error = "Endpoint must be 'host[:port]' or 'https://host[:port]' with no user-info, path, query or fragment.";
                return false;
            }

            int port = uri.Port;
            if (port < 1 || port > 65535)
            { error = "Endpoint port is out of range.";
                return false;
            }

            string hostOut;
            if (uri.HostNameType == UriHostNameType.IPv6)
            {
                string rawHost = uri.Host;
                hostOut = rawHost.Length >= 2 && rawHost[0] == '[' && rawHost[^1] == ']'
                    ? rawHost
                    : string.Concat("[", rawHost, "]");
            }
            else
            {
                hostOut = uri.IdnHost;
            }

            if (hostOut.Length == 0 || hostOut.Length > MaxHostLength)
            {
                error = "Host length is invalid.";
                return false;
            }

            host = hostOut;
            int digits = port < 10 ? 1 : port < 100 ? 2 : port < 1000 ? 3 : port < 10000 ? 4 : 5;
            hostPort = string.Create(hostOut.Length + 1 + digits, (hostOut, port), static (span, state) =>
            {
                state.hostOut.AsSpan().CopyTo(span);
                span[state.hostOut.Length] = ':';
                state.port.TryFormat(span[(state.hostOut.Length + 1)..], out _, default, CultureInfo.InvariantCulture);
            });
            return true;

        }


        // ================== BuildRegionalEndpoint ==================

        public static string BuildRegionalEndpoint(
            ReadOnlySpan<char> location,
            ReadOnlySpan<char> universeDomain = default)
        {

            ReadOnlySpan<char> loc = location.Trim();

            if (loc.IsEmpty || loc.Length > MaxLocationLength)
                throw new ArgumentException("Location is invalid or too long.", nameof(location));

            if (loc.Equals(GlobalLocation.AsSpan(), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Regional endpoint requires a non-global location.", nameof(location));

            foreach (char c in loc)
                if (!(char.IsAsciiLetterOrDigit(c) || c == '-'))
                    throw new ArgumentException("Location contains invalid characters.", nameof(location));

            ReadOnlySpan<char> universe = universeDomain.IsEmpty || universeDomain.IsWhiteSpace()
                ? DefaultUniverse.AsSpan()
                : universeDomain.Trim();

            if (universe.Length == 0 || universe.Length > MaxHostLength)
                throw new ArgumentException("Universe domain length is invalid.", nameof(universeDomain));

            foreach (char c in universe)
                if (!(char.IsAsciiLetterOrDigit(c) || c == '-' || c == '.'))
                    throw new ArgumentException("Universe domain contains invalid characters.", nameof(universeDomain));

            // الأسرع: stackalloc بحجم محسوب + تخصيص واحد نهائي
            const int PrefixLen = 14;   // "secretmanager."
            const int RepLen = 5;    // ".rep."
            const int PortLen = 4;    // ":443"
            int total = PrefixLen + loc.Length + RepLen + universe.Length + PortLen;

            Span<char> buffer = stackalloc char[total];
            int pos = 0;

            "secretmanager.".AsSpan().CopyTo(buffer); pos += PrefixLen;
            loc.CopyTo(buffer[pos..]); pos += loc.Length;
            ".rep.".AsSpan().CopyTo(buffer[pos..]); pos += RepLen;
            universe.CopyTo(buffer[pos..]); pos += universe.Length;
            ":443".AsSpan().CopyTo(buffer[pos..]); pos += PortLen;

            return new string(buffer[..pos]);
        }


    }

}
