
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class GoogleEndpointSecurityEvaluator
    {
        // Span constants — JIT treats these as direct pointer to interned string data
        private static ReadOnlySpan<char> ChinaSuffix => ".googleapis.cn";
        private static ReadOnlySpan<char> RegionalMarker => ".rep.googleapis.com";
        private static ReadOnlySpan<char> SandboxMarker => "sandbox.";

        // =============================================================
        // Public API — struct + span overloads
        // =============================================================
        public static void ValidateSyntaxAndPolicy(
            GoogleEndpointAddress endpoint,
            string path,
            GoogleSecurityOptions security,
            string? serviceName,
            GoogleValidationCollector report)
        {
            ArgumentNullException.ThrowIfNull(security);
            ArgumentNullException.ThrowIfNull(report);

            if (string.IsNullOrEmpty(endpoint.Host))
            {
                report.Error(path, "Endpoint host is uninitialized.", true);
                return;
            }

            Evaluate(endpoint.Host.AsSpan(), endpoint.Port, endpoint.Scheme,
                     path, security, serviceName, report);
        }

        /// <summary>Zero-allocation entry point for hot paths.</summary>
        public static void ValidateSyntaxAndPolicy(
            ReadOnlySpan<char> host,
            int port,
            string? scheme,
            string path,
            GoogleSecurityOptions security,
            string? serviceName,
            GoogleValidationCollector report)
        {
            ArgumentNullException.ThrowIfNull(security);
            ArgumentNullException.ThrowIfNull(report);

            if (host.IsEmpty)
            {
                report.Error(path, "Endpoint host is uninitialized.", true);
                return;
            }

            Evaluate(host, port, scheme, path, security, serviceName, report);
        }

        // =============================================================
        // Core — zero-alloc for hostname/IPv4; 1 alloc for IPv6 only
        // =============================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Evaluate(
            ReadOnlySpan<char> host,
            int port,
            string? scheme,
            string path,
            GoogleSecurityOptions security,
            string? serviceName,
            GoogleValidationCollector report)
        {
            GoogleEndpointSecurityOptions policy = security.EndpointSecurityPolicyOptions;

            // 1. Port range — single unsigned compare
            if ((uint)(port - 1) >= 65535u)
                report.Error(path, "ServiceEndpointOptions port must be in 1-65535.", true);

            // 2. Classify host in conditional passes (skip checks whose policies are off)
            HostClassification cls = ClassifyHost(host, policy);

            // 3. Apply checks — cheap-first ordering
            if (!policy.AllowedPorts.Contains(port))
                report.Error(path, FormatPortError(port), true);

            if (policy.RejectIpLiterals && cls.IsIp)
                report.Error(path, "IP-literal endpoint is forbidden.", true);

            if (cls.IsLocal && !security.AllowInsecureLocalEndpoints)
                report.Error(path, "Local endpoints require AllowInsecureLocalEndpoints=true.", true);

            // HTTPS check: fires when scheme is present and not https
            if (security.RequireHttps
                && scheme is not null
                && !scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                && !(cls.IsLocal && security.AllowInsecureLocalEndpoints))
            {
                report.Error(path, "HTTPS is required by security policy.", true);
            }

            if (cls.IsSandbox && !policy.AllowSandboxEndpoints)
                report.Error(path, "Sandbox endpoints are disabled.", true);

            if (cls.IsChina && !policy.AllowChinaEndpoints)
                report.Error(path, "China endpoints are disabled.", true);

            if (cls.IsRegional && !policy.AllowRegionalEndpoints)
                report.Error(path, "Regional endpoints are disabled.", true);

            if (policy.RejectPrivateRanges && cls.IsPrivateOrLinkLocal)
                report.Error(path, "Private/link-local IP address is forbidden.", true);

            if (policy.EnforceAllowedHosts && !cls.IsLocal && !cls.IsIp)
            {
                if (!IsHostAllowed(host, serviceName, policy))
                {
                    report.Error(path,
                        "ServiceEndpointOptions host is outside the configured global/service allow-lists.",
                        true);
                }
            }
        }

        // =============================================================
        // Host classification — skips checks whose policies are off
        // =============================================================
        private struct HostClassification
        {
            public bool IsIp;
            public bool IsLocal;
            public bool IsSandbox;
            public bool IsChina;
            public bool IsRegional;
            public bool IsPrivateOrLinkLocal;
        }

        private static HostClassification ClassifyHost(
            ReadOnlySpan<char> host,
            GoogleEndpointSecurityOptions policy)
        {
            var cls = new HostClassification();

            // Local — always needed (used by AllowInsecureLocalEndpoints, RequireHttps, EnforceAllowedHosts)
            cls.IsLocal = GoogleHostMatcher.IsLocalHost(host);

            // IP — only if any policy cares
            if (policy.RejectIpLiterals || policy.RejectPrivateRanges || policy.EnforceAllowedHosts)
                ClassifyIp(host, ref cls);

            // Sandbox — only if policy would reject it
            if (!policy.AllowSandboxEndpoints
                && host.Contains(SandboxMarker, StringComparison.OrdinalIgnoreCase))
            {
                cls.IsSandbox = true;
            }

            // China — suffix match, O(suffix length)
            if (!policy.AllowChinaEndpoints
                && host.Length >= ChinaSuffix.Length
                && host[^ChinaSuffix.Length..].Equals(ChinaSuffix, StringComparison.OrdinalIgnoreCase))
            {
                cls.IsChina = true;
            }

            // Regional — Contains (matches original semantics)
            if (!policy.AllowRegionalEndpoints
                && host.Length >= RegionalMarker.Length
                && host.Contains(RegionalMarker, StringComparison.OrdinalIgnoreCase))
            {
                cls.IsRegional = true;
            }

            return cls;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ClassifyIp(ReadOnlySpan<char> host, ref HostClassification cls)
        {
            // IPv4 fast path — zero allocation
            if (host.Length is >= 7 and <= 15
                && TryParseIPv4(host, out byte b0, out byte b1))
            {
                cls.IsIp = true;
                cls.IsPrivateOrLinkLocal = IsPrivateOrLinkLocalIPv4(b0, b1);
                return;
            }

            // IPv6 (rare) — requires IPAddress allocation
            if (host.IndexOf(':') < 0) return;

            ReadOnlySpan<char> inner = host;
            if (inner.Length >= 2 && inner[0] == '[' && inner[^1] == ']')
                inner = inner[1..^1];

            if (inner.IndexOf(':') >= 0
                && IPAddress.TryParse(inner, out IPAddress? ip))
            {
                cls.IsIp = true;
                cls.IsPrivateOrLinkLocal =
                    GoogleNetworkPolicy.IpAddressClassifier.IsPrivateOrLinkLocal(ip);
            }
        }

        // =============================================================
        // Zero-allocation IPv4 parser
        // =============================================================
        private static bool TryParseIPv4(ReadOnlySpan<char> s, out byte b0, out byte b1)
        {
            b0 = b1 = 0;
            int i = 0;
            if (!TryParseOctet(s, ref i, out b0)) return false;
            if (i >= s.Length || s[i] != '.') return false;
            i++;
            if (!TryParseOctet(s, ref i, out b1)) return false;
            if (i >= s.Length || s[i] != '.') return false;
            i++;
            // Remaining octets — only need to validate, not store
            if (!TryParseOctet(s, ref i, out _)) return false;
            if (i >= s.Length || s[i] != '.') return false;
            i++;
            if (!TryParseOctet(s, ref i, out _)) return false;
            return i == s.Length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool TryParseOctet(ReadOnlySpan<char> s, ref int i, out byte value)
        {
            value = 0;
            int start = i;
            while (i < s.Length)
            {
                char c = s[i];
                if ((uint)(c - '0') > 9u) break;
                int v = value * 10 + (c - '0');
                if (v > 255) return false;
                value = (byte)v;
                i++;
            }
            int len = i - start;
            if (len is 0 or > 3) return false;
            // Leading zeros rejected (matches modern IPAddress.TryParse; prevents octal confusion)
            if (len > 1 && s[start] == '0') return false;
            return true;
        }

        // =============================================================
        // Zero-allocation IPv4 private/link-local classification
        // =============================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsPrivateOrLinkLocalIPv4(byte b0, byte b1)
        {
            if (b0 == 10) return true;                          // 10.0.0.0/8
            if (b0 == 172 && (b1 & 0xF0) == 16) return true;    // 172.16.0.0/12
            if (b0 == 192 && b1 == 168) return true;            // 192.168.0.0/16
            if (b0 == 169 && b1 == 254) return true;            // 169.254.0.0/16
            if (b0 == 127) return true;                         // 127.0.0.0/8
            if (b0 == 0) return true;                           // 0.0.0.0/8
            return false;
        }

        // =============================================================
        // Allowed hosts — avoids empty FrozenSet allocation
        // =============================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsHostAllowed(
            ReadOnlySpan<char> host,
            string? serviceName,
            GoogleEndpointSecurityOptions policy)
        {
            if (GoogleHostMatcher.MatchesAny(host, policy.GloballyAllowedHosts))
                return true;

            if (serviceName is not null)
            {
                FrozenSet<string> serviceHosts =
                    GoogleManagedServiceHostRegistry.GetHosts(serviceName);
                return GoogleHostMatcher.MatchesAny(host, serviceHosts);
            }

            return false;
        }

        // =============================================================
        // Cold path — error message with a single allocation
        // =============================================================
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string FormatPortError(int port)
        {
            const string Prefix = "ServiceEndpointOptions port ";
            const string Suffix = " is not allowed.";
            int digits = port < 10 ? 1 : port < 100 ? 2 : port < 1000 ? 3
                       : port < 10000 ? 4 : 5;

            return string.Create(
                Prefix.Length + digits + Suffix.Length,
                (Port: port, Digits: digits),
                static (span, state) =>
                {
                    Prefix.AsSpan().CopyTo(span);
                    state.Port.TryFormat(
                        span[Prefix.Length..],
                        out _,
                        default,
                        CultureInfo.InvariantCulture);
                    Suffix.AsSpan().CopyTo(span[(Prefix.Length + state.Digits)..]);
                });

        }

    }

}
