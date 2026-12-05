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
    internal sealed class AzureInteractiveBrowserOptions : OptionsNodeBase {

        public IReadOnlyList<string> AdditionallyAllowedTenants { get; init; } = Array.Empty<string>();
        public string? LoginHint { get; init; }
        public string? RedirectUri { get; init; }
        public AzureIdentityTokenOptions TokenOptions { get; init; } = new();
        /// <summary>BrowserCustomization and AuthenticationRecord are runtime-only SDK objects.</summary>
        public string? RuntimeExtensionRegistrationKey { get; init; }

        public const string SectionName = AzureConfigurationPaths.InteractiveBrowser;
        public string? TenantId { get; init; }
        public string? ClientId { get; init; }
        public bool DisableAutomaticAuthentication { get; init; }
        // UseEmbeddedWebView is not a property on the current InteractiveBrowserCredentialOptions API.
    

        public override string SectionKeyName => "InteractiveBrowserOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(TokenOptions, fullSectionName, nameof(TokenOptions));
        }
    }
}
