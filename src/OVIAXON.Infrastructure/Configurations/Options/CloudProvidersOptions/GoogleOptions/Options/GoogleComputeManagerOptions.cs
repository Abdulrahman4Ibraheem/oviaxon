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

    internal sealed class GoogleComputeManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.ComputeManager;

        public override string SectionKeyName => "ComputeManagerOptions";

        public string? DefaultZone { get; set; }
        public string? RegionOverride { get; set; }
        public string? ZoneOverride { get; set; }
        public string? DefaultNetwork { get; set; } = "default";
        public string? DefaultSubnetwork { get; set; }
        public string? DefaultMachineType { get; set; } = "e2-medium";
        public string? DefaultImageFamily { get; set; }
        public string? DefaultImageProject { get; set; }
        public bool EnableShieldedVm { get; set; } = true;
        public bool EnableVtpm { get; set; } = true;
        public bool EnableIntegrityMonitoring { get; set; } = true;
        public bool EnableSecureBoot { get; set; }
        public List<string> AllowedMachineTypes { get; set; } = [];
        public bool EnforceMachineTypeAllowList { get; set; }

    }

}
