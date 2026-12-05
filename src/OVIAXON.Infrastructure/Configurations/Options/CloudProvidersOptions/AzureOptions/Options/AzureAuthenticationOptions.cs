using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{


    // --- AzureAuthenticationOptions.cs ---
    internal sealed class AzureAuthenticationOptions : OptionsNodeBase
    {

        public AzureDefaultAzureCredentialOptions DefaultAzureCredentialOptions { get; init; } = new();
        public AzureIdentityTokenOptions TokenOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.Authentication;

        public AzureCredentialSource Source { get; init; } = AzureCredentialSource.Default;
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeEnvironmentCredential { get; init; }
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeWorkloadIdentityCredential { get; init; }
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeManagedIdentityCredential { get; init; }
        // ExcludeSharedTokenCacheCredential was removed from the current DefaultAzureCredentialOptions surface.
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeVisualStudioCredential { get; init; }
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeVisualStudioCodeCredential { get; init; }
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeAzureCliCredential { get; init; }
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeAzurePowerShellCredential { get; init; }
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeAzureDeveloperCliCredential { get; init; }
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeInteractiveBrowserCredential { get; init; } = true;
        [Obsolete("Move to DefaultAzureCredentialOptions.")]
        public bool ExcludeBrokerCredential { get; init; }

        [Obsolete("Move to DefaultAzureCredentialOptions.CredentialProcessTimeout.")]
        public TimeSpan? CredentialProcessTimeout { get; init; }
        public TimeSpan? AcquisitionTimeout { get; init; }
        public bool CacheCredentials { get; init; } = true;
        public TimeSpan? RefreshAhead { get; init; } = TimeSpan.FromMinutes(5);

        public AzureAuthorityOptions AuthorityOptions { get; init; } = new();
        public AzureManagedIdentityOptions ManagedIdentityOptions { get; init; } = new();
        public AzureClientSecretOptions ClientSecretOptions { get; init; } = new();
        public AzureClientCertificateOptions ClientCertificateOptions { get; init; } = new();
        public AzureClientAssertionOptions ClientAssertionOptions { get; init; } = new();
        public AzureWorkloadIdentityOptions WorkloadIdentityOptions { get; init; } = new();
        public AzurePipelinesOptions PipelinesOptions { get; init; } = new();
        public AzureDeviceCodeOptions DeviceCodeOptions { get; init; } = new();
        public AzureInteractiveBrowserOptions InteractiveBrowserOptions { get; init; } = new();
        public Dictionary<string, AzureAdditionalQueryParameterOptions> AdditionalQueryParameters
        { get; init; } = new(StringComparer.OrdinalIgnoreCase);



        public override string SectionKeyName => "AuthenticationOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(DefaultAzureCredentialOptions, fullSectionName, nameof(DefaultAzureCredentialOptions));
            InitializeChild(TokenOptions, fullSectionName, nameof(TokenOptions));
            InitializeChild(AuthorityOptions, fullSectionName, nameof(AuthorityOptions));
            InitializeChild(ManagedIdentityOptions, fullSectionName, nameof(ManagedIdentityOptions));
            InitializeChild(ClientSecretOptions, fullSectionName, nameof(ClientSecretOptions));
            InitializeChild(ClientCertificateOptions, fullSectionName, nameof(ClientCertificateOptions));
            InitializeChild(ClientAssertionOptions, fullSectionName, nameof(ClientAssertionOptions));
            InitializeChild(WorkloadIdentityOptions, fullSectionName, nameof(WorkloadIdentityOptions));
            InitializeChild(PipelinesOptions, fullSectionName, nameof(PipelinesOptions));
            InitializeChild(DeviceCodeOptions, fullSectionName, nameof(DeviceCodeOptions));
            InitializeChild(InteractiveBrowserOptions, fullSectionName, nameof(InteractiveBrowserOptions));
        }
    }


}
