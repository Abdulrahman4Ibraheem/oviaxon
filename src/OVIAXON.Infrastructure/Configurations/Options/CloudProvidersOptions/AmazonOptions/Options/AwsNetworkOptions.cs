using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsNetworkOptions : OptionsNodeBase, NetworkOptions
    {
        public const string SectionName = AwsConfigurationPaths.Network;

        /// <summary>
        /// Optional endpoint override for AWS service clients (host only, no scheme).
        /// Example: "vpce-xxxx.secretsmanager.us-east-1.vpce.amazonaws.com"
        /// </summary>
        public string? Endpoint { get; init; }

        /// <summary>Force all AWS calls through a specific VPC endpoint (PrivateLink).</summary>
        public bool UseVpcEndpoint { get; init; }

        /// <summary>VPC endpoint identifier, when UseVpcEndpoint is true.</summary>
        public string? VpcEndpointId { get; init; }

        /// <summary>Enable AWS PrivateLink exclusively (block public endpoints).</summary>
        public bool RequirePrivateLink { get; init; }

        /// <summary>HTTP client tuning shared by all AWS SDK clients.</summary>
        public AwsHttpClientOptions HttpClientOptions { get; init; } = new();

        /// <summary>TCP keep-alive tuning.</summary>
        public TimeSpan? TcpKeepAliveTime { get; init; } = TimeSpan.FromMinutes(5);

        /// <summary>Optional explicit DNS resolution timeout.</summary>
        public TimeSpan? DnsTimeout { get; init; } = TimeSpan.FromSeconds(5);
    }
}
