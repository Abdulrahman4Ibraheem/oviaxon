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
    internal sealed class AzureDefaultsOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Defaults;
        public string? SubscriptionId { get; init; }
        public string? TenantId { get; init; }
        public string? Region { get; init; }
        public string? Location { get; init; }
        public string? AuthorityHost { get; init; }
        public TimeSpan? RequestTimeout { get; init; }
        public TimeSpan? CacheTtl { get; init; }
        public IReadOnlyDictionary<string, string> DefaultTags { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    

        public override string SectionKeyName => "DefaultsOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
