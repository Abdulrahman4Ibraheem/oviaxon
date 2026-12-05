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

    // --- AzureAppConfigurationOptions.cs ---
    internal sealed class AzureAppConfigurationOptions : OptionsNodeBase
    {

        public IReadOnlyList<AzureAppConfigurationSelectorOptions> Selectors { get; init; }
            = Array.Empty<AzureAppConfigurationSelectorOptions>();
        public AzureAppConfigurationRefreshOptions RefreshOptions { get; init; } = new();
        public AzureAppConfigurationFeatureFlagOptions FeatureFlagOptions { get; init; } = new();
        public AzureAppConfigurationKeyVaultOptions KeyVaultOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.AppConfiguration;
        public bool Enabled { get; init; }
        public string? Endpoint { get; init; }
        public SecretReferenceOptions ConnectionStringSecretReference { get; init; } = new();
        public string? Label { get; init; }
        public bool Optional { get; init; }
        [Obsolete("Use RefreshOptions.Enabled.")]
        public bool RefreshEnabled { get; init; }
        [Obsolete("Use RefreshOptions.Registrations with the sentinel key and label.")]
        public string? SentinelKey { get; init; }
        [Obsolete("Use RefreshOptions.RefreshInterval.")]
        public TimeSpan RefreshInterval { get; init; } = TimeSpan.FromSeconds(30);
        [Obsolete("Use RefreshOptions.RegisterAll.")]
        public bool RefreshAll { get; init; }
        [Obsolete("Use FeatureFlagOptions.Enabled.")]
        public bool UseFeatureFlags { get; init; }
        [Obsolete("Use FeatureFlagOptions.Selectors.")]
        public string? FeatureFlagLabel { get; init; }
        [Obsolete("Use FeatureFlagOptions.RefreshInterval.")]
        public TimeSpan FeatureFlagRefreshInterval { get; init; } = TimeSpan.FromSeconds(30);
        public CachingOptions CachingOptions { get; init; } = new();
        public string[] TrimKeyPrefixes { get; init; } = Array.Empty<string>();
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();


        public override string SectionKeyName => "AppConfigurationOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(RefreshOptions, fullSectionName, nameof(RefreshOptions));
            InitializeChild(FeatureFlagOptions, fullSectionName, nameof(FeatureFlagOptions));
            InitializeChild(KeyVaultOptions, fullSectionName, nameof(KeyVaultOptions));
            InitializeChild(ConnectionStringSecretReference, fullSectionName, nameof(ConnectionStringSecretReference));
            InitializeChild(CachingOptions, fullSectionName, nameof(CachingOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
            for (int i = 0; i < Selectors.Count; i++)
                InitializeChild(Selectors[i], fullSectionName, $"{nameof(Selectors)}:{i}");
        }
    }


}
