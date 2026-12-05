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
    internal sealed class AzureNetworkManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":NetworkManagerOptions";

        public bool Enabled { get; init; }
        public string? SubscriptionId { get; init; }
        public string? DefaultResourceGroup { get; init; }
        public string? DefaultVNet { get; init; }
        public string? DefaultSubnet { get; init; }
        public string? DefaultNsgName { get; init; }
        public string? DefaultPublicIpName { get; init; }
        public IReadOnlyList<string> AllowedVNetAddressSpaces { get; init; } = Array.Empty<string>();
        public bool EnableDdosProtection { get; init; } = true;
        public bool EnablePrivateLink { get; init; }
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "NetworkManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
