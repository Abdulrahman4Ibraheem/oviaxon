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
    /// <summary>Common configuration projection of Azure.Identity.TokenCredentialOptions.</summary>
    internal sealed class AzureIdentityTokenOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "TokenOptions";
        public string? AuthorityHost { get; init; }
        public bool? DisableInstanceDiscovery { get; init; }
        public IReadOnlyList<string> AdditionallyAllowedTenants { get; init; } = Array.Empty<string>();
        public bool? IsUnsafeSupportLoggingEnabled { get; init; }
        public int? MaxApplicationIdLength { get; init; }
        public IReadOnlyDictionary<string, string> AdditionalQueryParameters { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public AzureSdkRetryOptions RetryOptions { get; init; } = new();
        public AzureSdkDiagnosticsOptions DiagnosticsOptions { get; init; } = new();
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
            InitializeChild(DiagnosticsOptions, fullSectionName, nameof(DiagnosticsOptions));
        }
    }
}
