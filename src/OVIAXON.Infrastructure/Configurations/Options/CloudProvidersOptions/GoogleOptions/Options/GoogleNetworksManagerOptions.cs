#nullable enable

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Binary;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal sealed class GoogleNetworksManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.NetworksManager;

        public override string SectionKeyName => "NetworksManagerOptions";

        public string? DefaultNetworkName { get; set; } = "default";
        public string? DefaultSubnetName { get; set; }
        public string? DefaultSubnetRegion { get; set; }
        public string? RegionOverride { get; set; }
        public bool EnablePrivateGoogleAccess { get; set; } = true;
        public GoogleVpcFlowLogOptions VpcFlowLogOptions { get; set; } = new();
        public GoogleCloudNatOptions CloudNatOptions { get; set; } = new();
        public GoogleFirewallLogOptions FirewallLogOptions { get; set; } = new();
        public List<string> AllowedCidrRanges { get; set; } = [];

        protected override void InitializeChildren(string fullSectionName)
        {
            base.InitializeChildren(fullSectionName);
            VpcFlowLogOptions.Initialize($"{fullSectionName}:{nameof(VpcFlowLogOptions)}");
            CloudNatOptions.Initialize($"{fullSectionName}:{nameof(CloudNatOptions)}");
            FirewallLogOptions.Initialize($"{fullSectionName}:{nameof(FirewallLogOptions)}");
        }
    }

}
