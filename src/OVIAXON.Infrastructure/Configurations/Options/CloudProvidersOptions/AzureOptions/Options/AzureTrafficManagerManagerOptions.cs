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
    internal sealed class AzureTrafficManagerManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":TrafficManagerManagerOptions";
        public bool Enabled { get; init; }
        public string? SubscriptionId { get; init; }
        public string? DefaultProfileName { get; init; }
        public string RoutingMethod { get; init; } = "Priority";
        public bool EnableHealthMonitoring { get; init; } = true;
    

        public override string SectionKeyName => "TrafficManagerManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
