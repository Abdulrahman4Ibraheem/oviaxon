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
    internal sealed class AzureAuthorityOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Authority;
        public string? AuthorityHost { get; init; }
        public string? TenantId { get; init; }
        public bool DisableInstanceDiscovery { get; init; }
        public string[] AdditionallyAllowedTenants { get; init; } = Array.Empty<string>();
    

        public override string SectionKeyName => "AuthorityOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
