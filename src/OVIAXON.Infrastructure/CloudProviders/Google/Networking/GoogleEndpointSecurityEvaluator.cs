
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class GoogleEndpointSecurityEvaluator
    {
        public static void ValidateSyntaxAndPolicy(
            GoogleEndpointAddress endpoint,
            string path,
            GoogleSecurityOptions security,
            string? serviceName,
            GoogleValidationCollector report)
        {
            if (endpoint.Port is < 1 or > 65535)
                report.Error(path, "ServiceEndpointOptions port must be in 1-65535.", true);

            GoogleEndpointSecurityOptions policy = security.EndpointSecurityPolicyOptions;
            bool isIp = IPAddress.TryParse(endpoint.Host, out IPAddress? ip);
            bool local = GoogleHostMatcher.IsLocalHost(endpoint.Host);
            bool sandbox = GoogleHostMatcher.IsSandbox(endpoint.Host);
            bool china = endpoint.Host.EndsWith(".googleapis.cn", StringComparison.OrdinalIgnoreCase);
            bool regional = endpoint.Host.Contains(".rep.googleapis.com", StringComparison.OrdinalIgnoreCase);

            if (!policy.AllowedPorts.Contains(endpoint.Port))
                report.Error(path, $"ServiceEndpointOptions port {endpoint.Port} is not allowed.", true);
            if (policy.RejectIpLiterals && isIp)
                report.Error(path, "IP-literal endpoint is forbidden.", true);
            if (local && !security.AllowInsecureLocalEndpoints)
                report.Error(path, "Local endpoints require AllowInsecureLocalEndpoints=true.", true);
            if (security.RequireHttps && endpoint.Scheme is not null && !string.Equals(endpoint.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
                !(local && security.AllowInsecureLocalEndpoints))
                report.Error(path, "HTTPS is required by security policy.", true);
            if (sandbox && !policy.AllowSandboxEndpoints)
                report.Error(path, "Sandbox endpoints are disabled.", true);
            if (china && !policy.AllowChinaEndpoints)
                report.Error(path, "China endpoints are disabled.", true);
            if (regional && !policy.AllowRegionalEndpoints)
                report.Error(path, "Regional endpoints are disabled.", true);

            if (policy.RejectPrivateRanges && isIp && GoogleNetworkPolicy.IpAddressClassifier.IsPrivateOrLinkLocal(ip!))
                report.Error(path, "Private/link-local IP address is forbidden.", true);

            if (policy.EnforceAllowedHosts && !local && !isIp)
            {
                FrozenSet<string> serviceHosts = serviceName is null
                    ? Array.Empty<string>().ToFrozenSet(StringComparer.OrdinalIgnoreCase)
                    : GoogleManagedServiceHostRegistry.GetHosts(serviceName);
                bool allowed = GoogleHostMatcher.MatchesAny(endpoint.Host, policy.GloballyAllowedHosts) ||
                               GoogleHostMatcher.MatchesAny(endpoint.Host, serviceHosts);
                if (!allowed)
                    report.Error(path, "ServiceEndpointOptions host is outside the configured global/service allow-lists.", true);
            }
        }


    }

}
