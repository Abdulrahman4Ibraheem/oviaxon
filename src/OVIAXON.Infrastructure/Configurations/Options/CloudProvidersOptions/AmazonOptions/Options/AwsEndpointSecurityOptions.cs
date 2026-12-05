using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsEndpointSecurityOptions : OptionsNodeBase
    {
        public bool EnforceAllowedHosts { get; init; } = true;

        /// <summary>
        /// Globally allowed AWS endpoints. Supports wildcards like "*.amazonaws.com".
        /// </summary>
        public IReadOnlySet<string> GloballyAllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "*.amazonaws.com",
                "*.amazonaws.com.cn",
                "*.amazonaws-us-gov.com",
                "*.amazonaws.com.cn",
                "*.c2s.ic.gov",
                "*.sc2s.sgov.gov"
            };

        public IReadOnlySet<int> AllowedPorts { get; init; } = new HashSet<int> { 443 };

        /// <summary>Reject IP-literal endpoints (e.g., "https://10.0.0.1").</summary>
        public bool RejectIpLiterals { get; init; } = true;

        /// <summary>Reject private/loopback ranges (RFC1918, 127.0.0.0/8, etc.).</summary>
        public bool RejectPrivateRanges { get; init; } = true;

        /// <summary>Reject wildcard DNS hosts like "*.internal".</summary>
        public bool RejectWildcards { get; init; }
    }
}