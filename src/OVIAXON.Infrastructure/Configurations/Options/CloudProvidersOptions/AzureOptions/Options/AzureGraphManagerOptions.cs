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
    internal sealed class AzureGraphManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":GraphManagerOptions";
        public bool Enabled { get; init; }
        public string? BaseUrl { get; init; } = "https://graph.microsoft.com/v1.0";
        public string? TenantId { get; init; }
        public string? ClientId { get; init; }
        public SecretReferenceOptions ClientSecretReference { get; init; } = new();
        public IReadOnlyList<string> DefaultScopes { get; init; } = new[] { "https://graph.microsoft.com/.default" };
        public AzureRetryOptions RetryOptions { get; init; } = new();
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "GraphManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(ClientSecretReference, fullSectionName, nameof(ClientSecretReference));
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
