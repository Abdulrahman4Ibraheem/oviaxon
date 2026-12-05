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
    internal sealed class AzureKeyVaultConnectionOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.KeyVaultManager + ":ConnectionOptions";

        /// <summary>Vault URI, e.g. "https://my-vault.vault.azure.net/".</summary>
        public string VaultUri { get; init; } = string.Empty;

        /// <summary>Optional logical vault name (for multi-vault routing).</summary>
        public string? DefaultVaultName { get; set; }

        /// <summary>Optional explicit Azure region override.</summary>
        public string? Region { get; init; }

        /// <summary>How the client authenticates to the vault.</summary>
        public AzureKeyVaultAuthMode AuthMode { get; init; } = AzureKeyVaultAuthMode.InheritFromRoot;

        /// <summary>Optional challenge-based authentication (true = required, false = disabled).</summary>
        public bool? DisableChallengeResourceVerification { get; init; }

        /// <summary>ServiceEndpointOptions security policy specific to Key Vault.</summary>
        public AzureKeyVaultEndpointSecurityOptions EndpointSecurityOptions { get; init; } = new();

        /// <summary>Health check for the vault connection itself (independent of each client).</summary>
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();

        /// <summary>Multi-region failover for the vault connection.</summary>
        public AzureMultiRegionOptions MultiRegionOptions { get; init; } = new();
    
    

        public override string SectionKeyName => "ConnectionOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(EndpointSecurityOptions, fullSectionName, nameof(EndpointSecurityOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
            InitializeChild(MultiRegionOptions, fullSectionName, nameof(MultiRegionOptions));
        }
    }
}
