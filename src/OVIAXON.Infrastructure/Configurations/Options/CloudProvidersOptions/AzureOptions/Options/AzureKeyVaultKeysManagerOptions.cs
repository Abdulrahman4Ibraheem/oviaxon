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
    internal sealed class AzureKeyVaultKeysManagerOptions : OptionsNodeBase {

        public AzureKeyVaultKeyClientSdkOptions ClientOptions { get; init; } = new();

        public const string SectionName = AzureKeyVaultManagerOptions.SectionName + ":KeysManagerOptions";

        public bool Enabled { get; init; }

        /// <summary>Prefix filter for keys.</summary>
        public string? KeysPrefix { get; init; }

        /// <summary>key types allowed to be loaded (RSA, EC, oct-HSM…).</summary>
        public IReadOnlySet<string> AllowedKeyTypes { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "RSA", "RSA-HSM", "EC", "EC-HSM", "oct", "oct-HSM" };

        /// <summary>Allowed key sizes (e.g., 2048, 3072, 4096).</summary>
        public IReadOnlySet<int> AllowedKeySizes { get; init; } = new HashSet<int> { 2048, 3072, 4096 };

        /// <summary>Allowed operations (encrypt, decrypt, sign, verify, wrapKey, unwrapKey).</summary>
        public IReadOnlySet<string> AllowedOperations { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
            "encrypt", "decrypt", "sign", "verify", "wrapKey", "unwrapKey"
            };

        public bool EnableAutoKeyRotation { get; init; }
        public TimeSpan? KeyRotationPeriod { get; init; }

        /// <summary>CryptographyClient options (local vs remote operations).</summary>
        public AzureCryptographyManagerOptions CryptographyManagerOptions { get; init; } = new();

        public CachingOptions CachingOptions { get; init; } = new();
        public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
        public int MaxRetryAttempts { get; init; } = 3;
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();

        public IReadOnlyList<string> RequiredKeys { get; init; } = Array.Empty<string>();
    

        public override string SectionKeyName => "KeysManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(ClientOptions, fullSectionName, nameof(ClientOptions));
            InitializeChild(CryptographyManagerOptions, fullSectionName, nameof(CryptographyManagerOptions));
            InitializeChild(CachingOptions, fullSectionName, nameof(CachingOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
