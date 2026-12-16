namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class GoogleEndpointSecurityEvaluator
    {
        private static ReadOnlySpan<char> ChinaSuffix => ".googleapis.cn";
        private static ReadOnlySpan<char> RegionalMarker => ".rep.googleapis.com";

        // ═══════════════════════════════════════════════════════════════
        //  Public API
        // ═══════════════════════════════════════════════════════════════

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

        // ═══════════════════════════════════════════════════════════════
        //  Core
        // ═══════════════════════════════════════════════════════════════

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

            // 0. Strip trailing FQDN dots (prevents "sub.googleapis.cn." bypass)
            if (!host.IsEmpty && host[^1] == '.')
            {
                host = host.TrimEnd('.');
                if (host.IsEmpty)
                {
                    report.Error(path, "Endpoint host is invalid.", true);
                    return;
                }
            }

            // 1. Port — single range check, then allow-list (no duplicate error)
            if ((uint)(port - 1) >= 65535u)
            {
                report.Error(path, "ServiceEndpointOptions port must be in 1-65535.", true);
            }
            else if (!policy.AllowedPorts.Contains(port))
            {
                report.Error(path, FormatPortError(port), true);
            }

            // 2. Classify
            HostClassification cls = ClassifyHost(host, policy, security);

            // 3. Apply checks — cheap first
            if (policy.RejectIpLiterals && cls.IsIp)
                report.Error(path, "IP-literal endpoint is forbidden.", true);

            if (cls.IsLocal && !security.AllowInsecureLocalEndpoints)
                report.Error(path, "Local endpoints require AllowInsecureLocalEndpoints=true.", true);

            if (security.RequireHttps)
            {
                
                bool isHttps = scheme is null
                    ? port == GoogleEndpointAddress.DefaultHttpsPort
                    : scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
                bool localAllowed = cls.IsLocal && security.AllowInsecureLocalEndpoints;
                if (!isHttps && !localAllowed)
                    report.Error(path, "HTTPS is required by security policy.", true);
            }

            if (cls.IsSandbox && !policy.AllowSandboxEndpoints)
                report.Error(path, "Sandbox endpoints are disabled.", true);

            if (cls.IsChina && !policy.AllowChinaEndpoints)
                report.Error(path, "China endpoints are disabled.", true);

            if (cls.IsRegional && !policy.AllowRegionalEndpoints)
                report.Error(path, "Regional endpoints are disabled.", true);

            // ── SSRF protection ──
            if (policy.RejectPrivateRanges)
            {
                if (cls.IsReservedOrNonPublic)
                    report.Error(path, "Private, link-local, or reserved IP range is forbidden.", true);
                else if (cls.IsMetadataHost)
                    report.Error(path, "Cloud metadata endpoint is forbidden.", true);
            }

            if (policy.EnforceAllowedHosts && !cls.IsLocal && !cls.IsIp)
            {
                if (!IsHostAllowed(host, serviceName, policy))
                {
                    report.Error(path,
                        "ServiceEndpointOptions host is outside the configured global/service/custom allow-lists.",
                        true);
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  Host classification
        // ═══════════════════════════════════════════════════════════════

        private struct HostClassification
        {
            public bool IsIp;
            public bool IsLocal;
            public bool IsSandbox;
            public bool IsChina;
            public bool IsRegional;
            public bool IsReservedOrNonPublic;
            public bool IsMetadataHost;
        }

        private static HostClassification ClassifyHost(
            ReadOnlySpan<char> host,
            GoogleEndpointSecurityOptions policy,
            GoogleSecurityOptions security)
        {
            var cls = new HostClassification();

            // IsLocal — strip brackets so [::1] / [127.0.0.1] are recognized
            if (!security.AllowInsecureLocalEndpoints
                || security.RequireHttps
                || policy.EnforceAllowedHosts)
            {
                ReadOnlySpan<char> hostForLocal = host;
                if (hostForLocal.Length >= 2 && hostForLocal[0] == '[' && hostForLocal[^1] == ']')
                    hostForLocal = hostForLocal[1..^1];
                cls.IsLocal = GoogleHostMatcher.IsLocalHost(hostForLocal);
            }

            // IP classification
            bool needIsIp = policy.RejectIpLiterals || policy.EnforceAllowedHosts;
            bool needPrivate = policy.RejectPrivateRanges;
            if (needIsIp || needPrivate)
                ClassifyIp(host, ref cls, computePrivate: needPrivate);

            // Metadata hostname — only for non-IP hosts
            if (needPrivate && !cls.IsIp)
                cls.IsMetadataHost = ReservedIpClassifier.IsMetadataHost(host);

            if (!policy.AllowSandboxEndpoints && GoogleHostMatcher.IsSandboxLabel(host))
                cls.IsSandbox = true;

            if (!policy.AllowChinaEndpoints
                && host.Length >= ChinaSuffix.Length
                && host[^ChinaSuffix.Length..].Equals(ChinaSuffix, StringComparison.OrdinalIgnoreCase))
            {
                cls.IsChina = true;
            }

            if (!policy.AllowRegionalEndpoints
                && host.Length >= RegionalMarker.Length
                && host.Contains(RegionalMarker, StringComparison.OrdinalIgnoreCase))
            {
                cls.IsRegional = true;
            }

            return cls;
        }

        // ═══════════════════════════════════════════════════════════════
        //  IP classification — delegates to ReservedIpClassifier
        // ═══════════════════════════════════════════════════════════════

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ClassifyIp(
            ReadOnlySpan<char> host,
            ref HostClassification cls,
            bool computePrivate)
        {
            ReadOnlySpan<char> inner = host;
            if (inner.Length >= 2 && inner[0] == '[' && inner[^1] == ']')
                inner = inner[1..^1];

            // IPv4 — zero allocation
            if (ReservedIpClassifier.TryParseIPv4(inner, out byte b0, out byte b1, out byte b2, out byte b3))
            {
                cls.IsIp = true;
                if (computePrivate)
                    cls.IsReservedOrNonPublic = ReservedIpClassifier.IsReservedOrNonPublic(b0, b1, b2, b3);
                return;
            }

            if (IPAddress.TryParse(inner, out IPAddress? ip))
            {
                cls.IsIp = true;
                if (!computePrivate)
                    return;

                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    Span<byte> v4 = stackalloc byte[4];
                    if (ip.TryWriteBytes(v4, out int w4) && w4 == 4)
                    {
                        cls.IsReservedOrNonPublic = ReservedIpClassifier.IsReservedOrNonPublic(v4[0], v4[1], v4[2], v4[3]);
                        return;
                    }
                }

                // Fast path for IPv4-mapped IPv6 — avoids MapToIPv4 allocation
                if (ip.IsIPv4MappedToIPv6)
                {
                    Span<byte> v6 = stackalloc byte[16];
                    if (ip.TryWriteBytes(v6, out int written) && written == 16)
                    {
                        cls.IsReservedOrNonPublic = ReservedIpClassifier.IsReservedOrNonPublic(
                            v6[12], v6[13], v6[14], v6[15]);
                        return;
                    }
                }

                cls.IsReservedOrNonPublic = ReservedIpClassifier.IsReservedOrNonPublic(ip);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  Allowed hosts — single path via GoogleEndpointPolicy
        // ═══════════════════════════════════════════════════════════════

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsHostAllowed(
            ReadOnlySpan<char> host,
            string? serviceName,
            GoogleEndpointSecurityOptions policy)
        {
            FrozenSet<string>? serviceHosts = serviceName is not null
                ? GoogleManagedServiceHostRegistry.GetHosts(serviceName)
                : null;
            
            return GoogleEndpointPolicy.IsHostAllowed(
                host, policy, serviceHosts, policy.AllowedCustomHosts);
        }

        // ═══════════════════════════════════════════════════════════════
        //  Cold path — exactly one allocation, correct for any int
        // ═══════════════════════════════════════════════════════════════

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string FormatPortError(int port)
        {
            Span<char> temp = stackalloc char[11]; // Int32.MinValue = -2147483648
            if (!port.TryFormat(temp, out int written, default, CultureInfo.InvariantCulture))
                written = 0;

            const string Prefix = "ServiceEndpointOptions port ";
            const string Suffix = " is not allowed.";

            return string.Create(
                Prefix.Length + written + Suffix.Length,
                (Port: port, Written: written),
                static (span, state) =>
                {
                    const string P = "ServiceEndpointOptions port ";
                    const string S = " is not allowed.";
                    P.AsSpan().CopyTo(span);
                    state.Port.TryFormat(
                        span[P.Length..], out _, default, CultureInfo.InvariantCulture);
                    S.AsSpan().CopyTo(span[(P.Length + state.Written)..]);
                });

        }

        
    }

}

