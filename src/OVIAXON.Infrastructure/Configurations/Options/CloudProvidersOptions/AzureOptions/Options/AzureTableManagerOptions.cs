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
    internal sealed class AzureTableManagerOptions : OptionsNodeBase {

        public AzureTableSdkClientOptions TableClientOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.Root + ":TableManagerOptions";
        public bool Enabled { get; init; }
        public string? ServiceUri { get; init; }
        public string? TableName { get; init; }
        public string? ConnectionStringSecretReference { get; init; }
        public IReadOnlyList<string> RequiredTables { get; init; } = Array.Empty<string>();
        public CachingOptions CachingOptions { get; init; } = new();
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "TableManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(TableClientOptions, fullSectionName, nameof(TableClientOptions));
            InitializeChild(CachingOptions, fullSectionName, nameof(CachingOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
