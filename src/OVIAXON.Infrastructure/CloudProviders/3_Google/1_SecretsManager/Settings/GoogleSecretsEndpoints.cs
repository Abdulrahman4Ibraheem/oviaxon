using static MetadataExtractor.Formats.Exif.Makernotes.CanonMakernoteDirectory;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class GoogleSecretsEndpoints
    {
        public const string GlobalLocation = "global";
        public const string DefaultUniverseDomain = "googleapis.com";

        public const int MaxRawEndpointLength = 512;
        public const int MaxHostLength = 253;
        public const int MaxLabelLength = 63;
        public const int MaxLocationLength = 63;

        /// <summary>
        /// null/blank/"global" => null (global endpoint). Hot path: returns the SAME instance
        /// when the input is already clean, so it allocates nothing.
        /// </summary>
        public static string? NormalizeLocation(string? location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return null;

            var trimmed = location.Trim(); // returns the same instance when nothing to trim
            return trimmed.Equals(GlobalLocation, StringComparison.OrdinalIgnoreCase) ? null : trimmed;
        }

        /// <summary>
        /// ASCII-only RFC 1035 host name (IDN must be supplied as punycode): labels 1-63 chars,
        /// letters/digits/'-', no leading/trailing '-', no empty labels, no trailing dot.
        /// The last label must not be all digits, which rejects IPv4 literals in every
        /// notation (1.2.3.4, 2130706433, ...).
        /// </summary>
        public static bool IsValidHostName(ReadOnlySpan<char> host)
        {
            if (host.IsEmpty || host.Length > MaxHostLength)
                return false;

            var labelStart = 0;
            var lastLabelAllDigits = true;

            for (var i = 0; i <= host.Length; i++)
            {
                if (i < host.Length && host[i] != '.')
                    continue;

                var len = i - labelStart;
                if (len is 0 or > MaxLabelLength || host[labelStart] == '-' || host[i - 1] == '-')
                    return false;

                var allDigits = true;
                for (var j = labelStart; j < i; j++)
                {
                    var c = host[j];
                    if (!char.IsAsciiLetterOrDigit(c) && c != '-')
                        return false;
                    if (!char.IsAsciiDigit(c))
                        allDigits = false;
                }

                lastLabelAllDigits = allDigits;
                labelStart = i + 1;
            }

            return !lastLabelAllDigits;
        }

        /// <summary>
        /// Accepts "host[:port]" or "https://host[:port]" and returns a canonical lowercase "host:port"
        /// (the form GAX expects). Syntax only: the allow-list decision belongs to the caller.
        /// </summary>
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

            if (raw.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                raw = raw[8..];
            else if (raw.Contains("://", StringComparison.Ordinal))
            {
                error = "Only HTTPS endpoints are allowed.";
                return false;
            }

            if (raw.Length > 0 && raw[^1] == '/') // a single trailing slash is tolerated
                raw = raw[..^1];

            if (raw.Contains('/'))
            {
                error = "Endpoint must not contain a path.";
                return false;
            }

            var hostSpan = raw;
            var port = 443;

            var colon = raw.IndexOf(':');
            if (colon >= 0)
            {
                if (raw.LastIndexOf(':') != colon) // also rejects IPv6 literals
                {
                    error = "Invalid host format.";
                    return false;
                }

                hostSpan = raw[..colon];
                var portSpan = raw[(colon + 1)..];

                if (!int.TryParse(portSpan, NumberStyles.None, CultureInfo.InvariantCulture, out port)
                    || port is < 1 or > 65535)
                {
                    error = "Port is invalid or out of range.";
                    return false;
                }
            }

            // Single strict pass: also rejects ?, #, @, spaces, control chars, brackets and non-ASCII.
            if (!IsValidHostName(hostSpan))
            {
                error = "Host is not a valid ASCII host name (use punycode for IDN, IP literals are not allowed).";
                return false;
            }

            host = hostSpan.ToString().ToLowerInvariant(); // same instance when already lowercase
            hostPort = string.Create(CultureInfo.InvariantCulture, $"{host}:{port}");
            return true;
        }

        public static string BuildRegionalEndpoint(
            ReadOnlySpan<char> location,
            ReadOnlySpan<char> universeDomain = default)
        {
            var loc = location.Trim();

            if (loc.IsEmpty || loc.Length > MaxLocationLength || !char.IsAsciiLetterLower(loc[0]))
                throw new ArgumentException("Location is invalid.", nameof(location));

            if (loc.Equals(GlobalLocation, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Regional endpoint requires a non-global location.", nameof(location));

            foreach (var c in loc)
                if (!char.IsAsciiLetterLower(c) && !char.IsAsciiDigit(c) && c != '-')
                    throw new ArgumentException("Location contains invalid characters.", nameof(location));

            ReadOnlySpan<char> universe = universeDomain.Trim();
            if (universe.IsEmpty)
                universe = DefaultUniverseDomain;
            else if (!IsValidHostName(universe))
                throw new ArgumentException("Universe domain is invalid.", nameof(universeDomain));

            // 3. بناء النص على الـ Stack (بدون أي تخصيص على الـ Heap)
            ReadOnlySpan<char> Prefix = "secretmanager.";
            ReadOnlySpan<char> Rep = ".rep.";
            ReadOnlySpan<char> Port = ":443";

            int totalLength = Prefix.Length + loc.Length + Rep.Length + universe.Length + Port.Length;

            // الحجم الأقصى المحسوب مسبقاً هو 339 حرفاً، وهو آمن جداً للـ Stack
            Span<char> buffer = stackalloc char[totalLength];
            int pos = 0;

            Prefix.CopyTo(buffer[pos..]);
            pos += Prefix.Length;

            loc.CopyTo(buffer[pos..]);
            pos += loc.Length;

            Rep.CopyTo(buffer[pos..]);
            pos += Rep.Length;

            // ToLowerInvariant على Span لا تخصص ذاكرة وتكتب مباشرة في الـ buffer
            pos += universe.ToLowerInvariant(buffer[pos..]);

            Port.CopyTo(buffer[pos..]);

            // 4. التخصيص الوحيد في الدالة (تحويل الـ Stack إلى String)
            return new string(buffer);
        }

    }

}
