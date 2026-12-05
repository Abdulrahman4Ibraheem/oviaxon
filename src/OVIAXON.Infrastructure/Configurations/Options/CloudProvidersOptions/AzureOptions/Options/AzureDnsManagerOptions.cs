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
    internal sealed class AzureDnsManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":DnsManagerOptions";
        public bool Enabled { get; init; }
        public string? SubscriptionId { get; init; }
        public string? DefaultResourceGroup { get; init; }
        public string? DefaultZoneName { get; init; }
        public TimeSpan DefaultRecordTtl { get; init; } = TimeSpan.FromMinutes(5);
    

        public override string SectionKeyName => "DnsManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
