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
    internal sealed class AzureKeyVaultSecretsManagerOptions : OptionsNodeBase {

        public AzureKeyVaultSecretClientSdkOptions ClientOptions { get; init; } = new();

        public const string SectionName = AzureKeyVaultManagerOptions.SectionName + ":SecretsManagerOptions";

        public bool Enabled { get; init; } = true;

        /// <summary>Prefix filter for secrets loaded via Configuration provider.</summary>
        public string? SecretsPrefix { get; init; }

        /// <summary>Optional type filter (e.g., only "application/json").</summary>
        public string? ContentTypeFilter { get; init; }

        public TimeSpan? ReloadInterval { get; init; }
        public bool Optional { get; init; }

        public CachingOptions CachingOptions { get; init; } = new();
        public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
        public int MaxRetryAttempts { get; init; } = 3;

        /// <summary>SecretReference rotation policy (per-secret-type).</summary>
        public AzureSecretRotationOptions SecretRotationOptions { get; init; } = new();

        /// <summary>Health check scoped to secrets only.</summary>
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();

        /// <summary>Optional list of secret names that must exist at startup.</summary>
        public IReadOnlyList<string> RequiredSecrets { get; init; } = Array.Empty<string>();
    

        public override string SectionKeyName => "SecretsManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(ClientOptions, fullSectionName, nameof(ClientOptions));
            InitializeChild(CachingOptions, fullSectionName, nameof(CachingOptions));
            InitializeChild(SecretRotationOptions, fullSectionName, nameof(SecretRotationOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
