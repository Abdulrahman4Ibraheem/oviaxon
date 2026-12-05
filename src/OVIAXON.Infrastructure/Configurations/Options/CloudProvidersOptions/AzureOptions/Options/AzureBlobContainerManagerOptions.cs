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
    internal sealed class AzureBlobContainerManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":BlobContainerManagerOptions";

        public bool Enabled { get; init; } = true;
        public string? DefaultContainer { get; init; }
        public AzureBlobContainerPublicAccess PublicAccess { get; init; } = AzureBlobContainerPublicAccess.None;
        public IReadOnlyList<string> RequiredContainers { get; init; } = Array.Empty<string>();
        public bool CreateIfNotExists { get; init; }
        public IReadOnlyDictionary<string, string> DefaultMetadata { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "BlobContainerManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
