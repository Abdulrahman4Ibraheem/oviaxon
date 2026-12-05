using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Feature Flags / KillSwitchOptions / ValidationOptions
    // ==============================================================================================

    internal sealed class AwsFeatureFlagsOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Features;
        public bool EnableMultiRegionFailover { get; init; }
        public bool EnableAutoSecretRotation { get; init; }
        public bool EnableClientSideCaching { get; init; } = true;
        public bool EnableZeroTrustValidation { get; init; } = true;
        public bool EnableS3IntelligentTiering { get; init; }
        public bool EnableKmsMultiRegionKeys { get; init; }
        public bool EnableAcmCertificateAutoRenewal { get; init; }
    }
}