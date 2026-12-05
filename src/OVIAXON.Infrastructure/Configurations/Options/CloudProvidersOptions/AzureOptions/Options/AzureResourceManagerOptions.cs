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
    internal sealed class AzureResourceManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.ResourceManager;
        public bool Enabled { get; init; }
        public string? DefaultSubscriptionId { get; init; }
        public string? DefaultTenantId { get; init; }
        public string? DefaultLocation { get; init; }
        public string? DefaultOwnerTag { get; init; }
        public IReadOnlyDictionary<string, string> DefaultTags { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    

        public override string SectionKeyName => "ResourceManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
