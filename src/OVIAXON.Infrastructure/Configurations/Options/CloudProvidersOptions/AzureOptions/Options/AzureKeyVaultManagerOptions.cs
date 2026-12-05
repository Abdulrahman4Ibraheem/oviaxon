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
    internal sealed class AzureKeyVaultManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.KeyVaultManager;

        /// <summary>Master switch for the entire Azure Key Vault integration.</summary>
        public bool Enabled { get; init; } = true;

        /// <summary>
        /// Shared connection settings (VaultBaseUri, auth, endpoint security).
        /// All three clients inherit from this connection.
        /// </summary>
        public AzureKeyVaultConnectionOptions ConnectionOptions { get; init; } = new();

        /// <summary>SecretClient — plaintext secrets (passwords, connection strings, API keys).</summary>
        public AzureKeyVaultSecretsManagerOptions SecretsManagerOptions { get; init; } = new();

        /// <summary>KeyClient + CryptographyClient — cryptographic keys (encrypt/decrypt/sign/wrap).</summary>
        public AzureKeyVaultKeysManagerOptions KeysManagerOptions { get; init; } = new();

        /// <summary>CertificateClient — X.509 certificates (PEM/PFX, chains, mTLS).</summary>
        public AzureKeyVaultCertificatesManagerOptions CertificatesManagerOptions { get; init; } = new();

    

        public override string SectionKeyName => "KeyVaultManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(ConnectionOptions, fullSectionName, nameof(ConnectionOptions));
            InitializeChild(SecretsManagerOptions, fullSectionName, nameof(SecretsManagerOptions));
            InitializeChild(KeysManagerOptions, fullSectionName, nameof(KeysManagerOptions));
            InitializeChild(CertificatesManagerOptions, fullSectionName, nameof(CertificatesManagerOptions));
        }
    }
}
