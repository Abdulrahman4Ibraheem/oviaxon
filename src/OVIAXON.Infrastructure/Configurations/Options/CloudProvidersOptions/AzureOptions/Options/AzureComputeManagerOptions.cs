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
    internal sealed class AzureComputeManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":ComputeManagerOptions";

        public bool Enabled { get; init; }
        public string? SubscriptionId { get; init; }
        public string? DefaultResourceGroup { get; init; }
        public string? DefaultLocation { get; init; }
        public string? DefaultVmSize { get; init; }
        public string? DefaultImageReference { get; init; }
        public bool EnableAutoShutdown { get; init; }
        public TimeSpan? AutoShutdownTimeUtc { get; init; }
        public IReadOnlyList<string> AllowedVmSizes { get; init; } = Array.Empty<string>();
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "ComputeManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
