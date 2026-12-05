#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    internal sealed class AzureFeatureFlagsOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Features;
        public bool EnableMultiRegionFailover { get; init; }
        public bool EnableAutoSecretRotation { get; init; }
        public bool EnableClientSideCaching { get; init; } = true;
        public bool EnableZeroTrustValidation { get; init; } = true;
    

        public override string SectionKeyName => "FeatureFlagsOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
