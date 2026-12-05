using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: SecurityOptions
    // ==============================================================================================

    internal sealed class AwsSecurityOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Security;
        public bool RequireHttps { get; init; } = true;
        public bool AllowInsecureLocalEndpoints { get; init; }
        public AwsEndpointSecurityOptions EndpointsOptions { get; init; } = new();
        public AwsCredentialFileSecurityOptions CredentialFileSecurityOptions { get; init; } = new();

        /// <summary>Enforce IMDSv2 for EC2 instance metadata (blocks IMDSv1).</summary>
        public bool EnforceImdsV2 { get; init; } = true;

        /// <summary>Hop limit for IMDS tokens (1-64). AWS default is 1.</summary>
        public int ImdsHopLimit { get; init; } = 1;

        /// <summary>Reject plaintext AWS credentials in environment variables.</summary>
        public bool RejectEnvironmentCredentials { get; init; }
    }
}