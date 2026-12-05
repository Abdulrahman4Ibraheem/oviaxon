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
    internal sealed class AzureManagedIdentityOptions : OptionsNodeBase {

        public bool EnableMtlsProofOfPossession { get; init; } = true;
        public AzureIdentityTokenOptions TokenOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.ManagedIdentity;
        public AzureManagedIdentityType Type { get; init; } = AzureManagedIdentityType.SystemAssigned;
        public string? ClientId { get; init; }
        public string? ResourceId { get; init; }
        public bool IsUnsafeSupportLoggingEnabled { get; init; }
        public int? MaxApplicationIdLength { get; init; }
        public AzureRetryOptions RetryOptions { get; init; } = new();
        public AzureNetworkOptions NetworkTransportOptions { get; init; } = new();
        public AzureDiagnosticsOptions DiagnosticsOptions { get; init; } = new();
        public string[] AdditionallyAllowedTenants { get; init; } = Array.Empty<string>();
    

        public override string SectionKeyName => "ManagedIdentityOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(TokenOptions, fullSectionName, nameof(TokenOptions));
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
            InitializeChild(NetworkTransportOptions, fullSectionName, nameof(NetworkTransportOptions));
            InitializeChild(DiagnosticsOptions, fullSectionName, nameof(DiagnosticsOptions));
        }
    }
}
