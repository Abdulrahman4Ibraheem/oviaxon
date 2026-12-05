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
    internal sealed class AzureTableSdkClientOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "TableClientOptions";
        public string? Audience { get; init; }
        public bool? EnableTenantDiscovery { get; init; }
        public AzureCoreClientOptions CoreClientOptions { get; init; } = new();
        protected override void InitializeChildren(string fullSectionName) =>
            InitializeChild(CoreClientOptions, fullSectionName, nameof(CoreClientOptions));
    }
}
