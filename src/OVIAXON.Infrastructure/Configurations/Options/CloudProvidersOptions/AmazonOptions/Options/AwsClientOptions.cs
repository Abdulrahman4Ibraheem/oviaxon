using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsClientOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Client;

        /// <summary>Optional endpoint override for all AWS clients (host only).</summary>
        public string? Endpoint { get; init; }

        /// <summary>FreezeSet AWS partition ("aws", "aws-cn", "aws-us-gov", "aws-iso", "aws-iso-b").</summary>
        public string? Partition { get; init; } = "aws";

        /// <summary>FreezeSet signature version for signed requests.</summary>
        public AwsSignatureVersion SignatureVersion { get; init; } = AwsSignatureVersion.V4;

        /// <summary>FreezeSet user-agent suffix appended to all AWS SDK calls.</summary>
        public string? UserAgentSuffix { get; init; }

        /// <summary>Enable S3ManagerOptions Transfer Acceleration defaults for S3ManagerOptions clients.</summary>
        public bool EnableS3TransferAcceleration { get; init; }

        /// <summary>Enable AWS SDK's built-in retry throttling mode.</summary>
        public bool EnableRetryThrottling { get; init; } = true;
    }
}