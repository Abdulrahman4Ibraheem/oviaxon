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
    /// <summary>Configuration projection of Azure.Identity.DefaultAzureCredentialOptions.</summary>
    internal sealed class AzureDefaultAzureCredentialOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "DefaultAzureCredentialOptions";
        public bool? ExcludeEnvironmentCredential { get; init; }
        public bool? ExcludeWorkloadIdentityCredential { get; init; }
        public bool? ExcludeManagedIdentityCredential { get; init; }
        public bool? ExcludeVisualStudioCredential { get; init; }
        public bool? ExcludeVisualStudioCodeCredential { get; init; }
        public bool? ExcludeAzureCliCredential { get; init; }
        public bool? ExcludeAzurePowerShellCredential { get; init; }
        public bool? ExcludeAzureDeveloperCliCredential { get; init; }
        public bool? ExcludeInteractiveBrowserCredential { get; init; }
        public bool? ExcludeBrokerCredential { get; init; }
        public TimeSpan? CredentialProcessTimeout { get; init; }
        public string? InteractiveBrowserCredentialClientId { get; init; }
        public string? ManagedIdentityClientId { get; init; }
        public string? ManagedIdentityResourceId { get; init; }
        public string? WorkloadIdentityClientId { get; init; }
        public string? TenantId { get; init; }
        /// <summary>TokenCredentialOptions.Transport is runtime-only; resolve it through DI.</summary>
        public string? TransportRegistrationKey { get; init; }
        public IReadOnlyList<string> AdditionallyAllowedTenants { get; init; } = Array.Empty<string>();
        public AzureIdentityTokenOptions TokenOptions { get; init; } = new();
        protected override void InitializeChildren(string fullSectionName) =>
            InitializeChild(TokenOptions, fullSectionName, nameof(TokenOptions));
    }
}
