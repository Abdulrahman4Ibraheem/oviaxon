using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Azure
{
    
    // ─────────────────────────────────────────────────────────────
    // Azure · Certificate Version
    // ─────────────────────────────────────────────────────────────
    internal readonly record struct AzureCertificateVersionName : ICertificatesCloudResourceName
    {
        public Uri VaultBaseUri { get; }
        public string CertificateName { get; }
        public string? VersionId { get; }

        public CloudProvider Provider => CloudProvider.Azure;

        public AzureCertificateVersionName(string vaultUri, string certificateName, string? versionId = null)
        {
            VaultBaseUri = AzureResourceNameValidators.RequireVaultUri(vaultUri, nameof(vaultUri));
            CertificateName = CommonResourceNamesValidators.RequireNonBlank(certificateName, nameof(certificateName));
            VersionId = string.IsNullOrWhiteSpace(versionId) ? null : versionId.Trim();

            if (!AzureResourceNameValidators.IsValidObjectName(CertificateName))
                throw new ArgumentException(
                    $"CertificateName '{CertificateName}' is invalid.", nameof(certificateName));

            if (VersionId is not null && !AzureResourceNameValidators.IsValidVersionId(VersionId))
                throw new ArgumentException(
                    $"VersionId '{VersionId}' must be a 32-char hex string.", nameof(versionId));
        }

        public Uri ToUri()
        {
            var baseUri = $"{VaultBaseUri.ToString().TrimEnd('/')}/certificates/{CertificateName}";
            return string.IsNullOrEmpty(VersionId)
                ? new Uri(baseUri)
                : new Uri($"{baseUri}/{VersionId}");
        }

        public string ToFullyQualifiedName() 
            => ToUri().ToString();

        public static AzureCertificateVersionName Parse(string uri)
        {
            ArgumentNullException.ThrowIfNull(uri);

            if (KeyVaultCertificateIdentifier.TryCreate(new Uri(uri), out var identifier))
            {
                return new AzureCertificateVersionName(
                    identifier.VaultUri.ToString(),
                    identifier.Name,
                    identifier.Version);
            }

            throw new FormatException($"'{uri}' is not a valid Key Vault certificate URI.");
        }

    }


}
