using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class GoogleEndpointPolicy
    {
        /// <summary>
        /// Returns <c>true</c> when the host is permitted by the allow-list
        /// (or when <see cref="GoogleEndpointSecurityOptions.EnforceAllowedHosts"/>
        /// is disabled).
        /// </summary>
        public static bool IsHostAllowed(
            ReadOnlySpan<char> host,
            GoogleEndpointSecurityOptions policy,
            IReadOnlyCollection<string>? serviceHosts,
            IReadOnlyCollection<string>? customHosts)
        {
            if (!policy.EnforceAllowedHosts)
                return true;

            if (GoogleHostMatcher.MatchesAny(host, policy.GloballyAllowedHosts))
                return true;
            if (serviceHosts is not null && GoogleHostMatcher.MatchesAny(host, serviceHosts))
                return true;
            if (customHosts is not null && GoogleHostMatcher.MatchesAny(host, customHosts))
                return true;

            return false;

        }

    }

}
