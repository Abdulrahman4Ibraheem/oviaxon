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
    internal sealed class AzureKeyVaultCertificatesManagerOptions : OptionsNodeBase {

        public AzureKeyVaultCertificateClientSdkOptions ClientOptions { get; init; } = new();

        public const string SectionName = AzureKeyVaultManagerOptions.SectionName + ":CertificatesManagerOptions";

        public bool Enabled { get; init; }

        /// <summary>Prefix filter for certificates.</summary>
        public string? CertificatesPrefix { get; init; }

        /// <summary>Allowed certificate formats to load.</summary>
        public IReadOnlySet<AzureCertificateFormat> AllowedFormats { get; init; } =
            new HashSet<AzureCertificateFormat> { AzureCertificateFormat.Pfx, AzureCertificateFormat.Pem };

        /// <summary>Require the certificate to have a private key.</summary>
        public bool RequirePrivateKey { get; init; }

        /// <summary>Load the full chain (leaf + intermediates + root).</summary>
        public bool LoadFullChain { get; init; } = true;

        /// <summary>Verify the chain against trusted roots.</summary>
        public bool VerifyChain { get; init; } = true;

        /// <summary>Optional revocation checking (OCSP/CRL).</summary>
        public bool CheckRevocation { get; init; }

        /// <summary>SecretRotationOptions policy for certificates.</summary>
        public AzureCertificateRotationOptions CertificateRotationOptions { get; init; } = new();

        public CachingOptions CachingOptions { get; init; } = new();
        public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
        public int MaxRetryAttempts { get; init; } = 3;
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();

        public IReadOnlyList<string> RequiredCertificates { get; init; } = Array.Empty<string>();
    
    

        public override string SectionKeyName => "CertificatesManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(ClientOptions, fullSectionName, nameof(ClientOptions));
            InitializeChild(CertificateRotationOptions, fullSectionName, nameof(CertificateRotationOptions));
            InitializeChild(CachingOptions, fullSectionName, nameof(CachingOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
