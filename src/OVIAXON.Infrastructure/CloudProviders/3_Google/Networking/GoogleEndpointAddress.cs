
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal readonly record struct GoogleEndpointAddress
    {
        internal const int MaxEndpointLength = 512;
        internal const int DefaultHttpsPort = 443;
        internal const int DefaultHttpPort = 80;

        public string Host { get; }
        public int Port { get; }
        public string? Scheme { get; }


        // SIMD scan: all URL structural characters in one pass
        private static readonly SearchValues<char> UrlSpecialChars = SearchValues.Create("/?#@");

        
        public bool IsSecure
            => Scheme is null
                ? Port == DefaultHttpsPort
                : string.Equals(Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

        // =============================================================
        // Constructors — validated
        // =============================================================
        public GoogleEndpointAddress(string host, int port, string? scheme)
        {
            ArgumentException.ThrowIfNullOrEmpty(host, nameof(host));
            if ((uint)port is 0 or > 65535)
                throw new ArgumentOutOfRangeException(nameof(port));

            Host = host;
            Port = port;
            Scheme = string.IsNullOrEmpty(scheme) ? null : scheme;
        }

        public GoogleEndpointAddress(ReadOnlySpan<char> host, int port, ReadOnlySpan<char> scheme = default)
        {
            if (host.IsEmpty)
                throw new ArgumentException("Host cannot be empty.", nameof(host));
            if ((uint)port is 0 or > 65535)
                throw new ArgumentOutOfRangeException(nameof(port));

            Host = host.ToString();
            Port = port;
            Scheme = scheme.IsEmpty ? null : scheme.ToString();
        }

        // =============================================================
        // ToString — 1 allocation
        // =============================================================
        
        // يحافظ على Scheme والمنفذ عند الإمكان.
        public override string ToString()
        {
            if (Host is null)
                return string.Empty;

            bool hasScheme = !string.IsNullOrEmpty(Scheme);
            bool omitPort = IsDefaultPortForSerialization();

            int digits = omitPort ? 0 : CountDigits(Port);
            int length =
                (hasScheme ? Scheme!.Length + 3 : 0) +
                Host.Length +
                (omitPort ? 0 : 1 + digits);

            return string.Create(length, this, static (span, state) =>
            {
                int offset = 0;

                if (!string.IsNullOrEmpty(state.Scheme))
                {
                    state.Scheme.AsSpan().CopyTo(span);
                    offset += state.Scheme.Length;

                    span[offset++] = ':';
                    span[offset++] = '/';
                    span[offset++] = '/';
                }

                state.Host.AsSpan().CopyTo(span[offset..]);
                offset += state.Host.Length;

                if (!state.IsDefaultPortForSerialization())
                {
                    span[offset++] = ':';
                    state.Port.TryFormat(
                        span[offset..],
                        out _,
                        default,
                        CultureInfo.InvariantCulture);
                }
            });
        }

        private bool IsDefaultPortForSerialization()
        {
            if (Scheme is null)
                return Port == DefaultHttpsPort;

            if (Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                return Port == DefaultHttpsPort;

            if (Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
                return Port == DefaultHttpPort;

            return false;
        }

        private static int CountDigits(int port)
            => port < 10 ? 1
            : port < 100 ? 2
            : port < 1000 ? 3
            : port < 10000 ? 4
            : 5;


        // =============================================================
        // TryParse — Span (primary zero-allocation entry point)
        // =============================================================
        public static bool TryParse(ReadOnlySpan<char> input, out GoogleEndpointAddress value)
        {
            value = default;
            input = input.Trim();
            if (input.IsEmpty || input.Length > MaxEndpointLength)
                return false;

            // URL structural chars → defer to Uri parser
            if (input.IndexOfAny(UrlSpecialChars) >= 0)
                return TryParseViaUri(input, out value);

            return TryParseHostPort(input, out value);
        }

        public static bool TryParse(string? input, out GoogleEndpointAddress value)
        {
            value = default;
            return input is not null && TryParse(input.AsSpan(), out value);
        }

        // =============================================================
        // Fast path: host[:port] or [IPv6][:port] — 1 allocation total
        // =============================================================
        private static bool TryParseHostPort(ReadOnlySpan<char> input, out GoogleEndpointAddress value)
        {
            value = default;

            ReadOnlySpan<char> host;
            int port = DefaultHttpsPort;

            // ── Bracketed IPv6: [addr] or [addr]:port ──
            if (input[0] == '[')
            {
                int close = input.IndexOf(']');
                if (close <= 1)
                    return false;

                if (close + 1 < input.Length)
                {
                    if (input[close + 1] != ':')
                        return false;
                    if (!TryParsePort(input[(close + 2)..], out port))
                        return false;
                }

                if (!IPAddress.TryParse(input[1..close], out _))
                    return false;

                // Preserve brackets — matches Uri.Host, safe round-trip
                value = new GoogleEndpointAddress(input[..(close + 1)].ToString(), port, null);
                return true;
            }

            // ── Unbracketed: 0 colons → host; 1 colon → host:port; 2+ → pure IPv6 ──
            int firstColon = input.IndexOf(':');
            if (firstColon < 0)
            {
                host = input;
            }
            else
            {
                int lastColon = input.LastIndexOf(':');
                if (firstColon == lastColon)
                {
                    if (!TryParsePort(input[(lastColon + 1)..], out port))
                        return false;
                    host = input[..lastColon];
                }
                else
                {
                    // Multiple colons unbracketed → treat as pure IPv6 host, port = default
                    // NOTE: `::1:8443` is ambiguous — use `[::1]:8443` for explicit port
                    host = input;
                }
            }

            // Trim trailing dot(s) — FQDN form
            while (!host.IsEmpty && host[^1] == '.')
                host = host[..^1];

            if (host.IsEmpty)
                return false;

            // Validate: hostname (SIMD) or literal IP (span overload)
            if (!GoogleHostMatcher.IsValidHostname(host) && !IPAddress.TryParse(host, out _))
                return false;

            // Single allocation: the final host string
            value = new GoogleEndpointAddress(host.ToString(), port, null);
            return true;
        }

        // =============================================================
        // Slow path: full absolute URI (scheme://host[:port]/...)
        // =============================================================
        private static bool TryParseViaUri(ReadOnlySpan<char> input, out GoogleEndpointAddress value)
        {
            value = default;

            // Uri.TryCreate requires string — one unavoidable allocation
            string str = input.ToString();
            if (!Uri.TryCreate(str, UriKind.Absolute, out Uri? uri)
                || string.IsNullOrWhiteSpace(uri.Host))
            {
                return false;
            }

            // Reject non-HTTP(S): file://, ftp://, javascript:, etc.
            if (!uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                && !uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var host = uri.HostNameType == UriHostNameType.Dns ? uri.IdnHost : uri.Host;
            if (uri.HostNameType == UriHostNameType.Dns && !GoogleHostMatcher.IsValidHostname(host))
                return false;

            int port = uri.Port;  // http→80, https→443, or explicit
            if ((uint)port is 0 or > 65535)
                return false;

            value = new GoogleEndpointAddress(uri.Host, port, uri.Scheme);
            return true;
        }

        // =============================================================
        // Helpers
        // =============================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool TryParsePort(ReadOnlySpan<char> span, out int port)
        {
            port = 0;
            return !span.IsEmpty
                && int.TryParse(span, NumberStyles.None, CultureInfo.InvariantCulture, out port)
                && (uint)port is > 0 and <= 65535;
        }

    }

}
