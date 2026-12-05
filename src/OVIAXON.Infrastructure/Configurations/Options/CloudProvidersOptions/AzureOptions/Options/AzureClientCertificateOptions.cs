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
    internal sealed class AzureClientCertificateOptions : OptionsNodeBase {

        public IReadOnlyList<string> AdditionallyAllowedTenants { get; init; } = Array.Empty<string>();
        public AzureIdentityTokenOptions TokenOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.ClientCertificate;
        public AzureCertificateSource Source { get; init; } = AzureCertificateSource.FilePath;
        public StoreName StoreName { get; init; } = StoreName.My;
        public StoreLocation StoreLocation { get; init; } = StoreLocation.CurrentUser;
        public AzureCertificateFormat CertificateFormat { get; init; } = AzureCertificateFormat.Pfx;
        public string? TenantId { get; init; }
        public string? ClientId { get; init; }
        public string? CertificatePath { get; init; }
        public string? Thumbprint { get; init; }
        public SecretReferenceOptions CertificateSecretReference { get; init; } = new();
        public SecretReferenceOptions PasswordSecretReference { get; init; } = new();
        public bool SendCertificateChain { get; init; }
        public bool VerifyPrivateKey { get; init; } = true;
        public AzureCredentialFileSecurityOptions CredentialFileSecurityOptions { get; init; } = new();
    
    

        public override string SectionKeyName => "ClientCertificateOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(TokenOptions, fullSectionName, nameof(TokenOptions));
            InitializeChild(CertificateSecretReference, fullSectionName, nameof(CertificateSecretReference));
            InitializeChild(PasswordSecretReference, fullSectionName, nameof(PasswordSecretReference));
            InitializeChild(CredentialFileSecurityOptions, fullSectionName, nameof(CredentialFileSecurityOptions));
        }
    }
}
