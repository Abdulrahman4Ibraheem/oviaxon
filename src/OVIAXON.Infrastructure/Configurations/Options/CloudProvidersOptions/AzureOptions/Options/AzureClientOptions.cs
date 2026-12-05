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
    internal sealed class AzureClientOptions : OptionsNodeBase {

        public AzureCoreClientOptions CoreClientOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.Client;
        public string? Endpoint { get; init; }
        public string? AuthorityHost { get; init; }
        public string? TenantId { get; init; }
        public string? SubscriptionId { get; init; }
    

        public override string SectionKeyName => "ClientOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(CoreClientOptions, fullSectionName, nameof(CoreClientOptions));
        }
    }
}
