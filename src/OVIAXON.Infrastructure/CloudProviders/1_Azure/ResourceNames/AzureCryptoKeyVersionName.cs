using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Azure
{

    
    /// <summary>
    /// Azure Key Vault cryptographic key version reference.
    /// </summary>
    internal readonly record struct AzureCryptoKeyVersionName : IKeysCloudResourceName
    {
        public Uri VaultUri { get; }
        public string KeyName { get; }
        public string? VersionId { get; }

        public CloudProvider Provider => CloudProvider.Azure;

        public AzureCryptoKeyVersionName(
            string vaultUri,
            string keyName,
            string? versionId = null)
        {
            VaultUri = AzureResourceNameValidators.RequireVaultUri(vaultUri, nameof(vaultUri));
            KeyName = CommonResourceNamesValidators.RequireNonBlank(keyName, nameof(keyName));
            VersionId = string.IsNullOrWhiteSpace(versionId) ? null : versionId.Trim();
            
            if (!AzureResourceNameValidators.IsValidObjectName(KeyName))
                throw new ArgumentException(
                    $"KeyName '{KeyName}' is invalid (1-127 chars of A-Z, a-z, 0-9, -).",
                    nameof(keyName));

            if (VersionId is not null && !AzureResourceNameValidators.IsValidVersionId(VersionId))
                throw new ArgumentException(
                    $"VersionId '{VersionId}' must be a 32-char hex string.",
                    nameof(versionId));
        }

        public Uri ToUri()
        {
            var baseUri = $"{VaultUri.ToString().TrimEnd('/')}/keys/{KeyName}";
            return string.IsNullOrEmpty(VersionId)
                ? new Uri(baseUri)
                : new Uri($"{baseUri}/{VersionId}");
        }

        public string ToFullyQualifiedName()
            => ToUri().ToString();

        public static AzureCryptoKeyVersionName Parse(string uri)
        {
            ArgumentNullException.ThrowIfNull(uri);
            
            if (KeyVaultKeyIdentifier.TryCreate(new Uri(uri), out var identifier))
            {
                return new AzureCryptoKeyVersionName(
                    identifier.VaultUri.ToString(),
                    identifier.Name,
                    identifier.Version);
            }

            throw new FormatException($"'{uri}' is not a valid Key Vault key URI.");

        }
        

    }

}
