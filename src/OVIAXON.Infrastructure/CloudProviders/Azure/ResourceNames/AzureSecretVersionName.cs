using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Azure
{

    // ─────────────────────────────────────────────────────────────
    // Azure · Secret Version
    // ─────────────────────────────────────────────────────────────

    internal readonly record struct AzureSecretVersionName : ISecretsCloudResourceName
    {
        public Uri VaultBaseUri { get; }
        public string SecretName { get; }
        public string? VersionId { get; }

        public CloudProvider Provider => CloudProvider.Azure;

        // ═══ Constructor (unchanged) ════════════════════════════════════════════
        public AzureSecretVersionName(string vaultUri, string secretName, string? versionId = null)
        {
            VaultBaseUri = AzureResourceNameValidators.RequireVaultUri(vaultUri, nameof(vaultUri));
            SecretName = CommonResourceNamesValidators.RequireNonBlank(secretName, nameof(secretName));
            VersionId = string.IsNullOrWhiteSpace(versionId) ? null : versionId.Trim();

            if (!AzureResourceNameValidators.IsValidObjectName(SecretName))
                throw new ArgumentException(
                    $"SecretName '{SecretName}' is invalid (1-127 chars of A-Z, a-z, 0-9, -).", nameof(secretName));

            if (VersionId is not null && !AzureResourceNameValidators.IsValidVersionId(VersionId))
                throw new ArgumentException(
                    $"VersionId '{VersionId}' must be a 32-char hex string.", nameof(versionId));
        }

        // ═══ URI projection ═════════════════════════════════════════════════════
        public Uri ToUri()
        {
            var baseUri = $"{VaultBaseUri.ToString().TrimEnd('/')}/secrets/{SecretName}";
            var finalUri = string.IsNullOrEmpty(VersionId) ? baseUri : $"{baseUri}/{VersionId}";

            if (!Uri.TryCreate(finalUri, UriKind.Absolute, out var result))
                throw new InvalidOperationException($"Generated URI is invalid: {finalUri}");
            return result;
        }

        // ═══ ✨ NEW: Parent resource name (feature ported from Google) ══════════
        /// <summary>Vault authority without path — the container of all secrets in this vault.</summary>
        public string ToParentResourceName()
            => VaultBaseUri.ToString().TrimEnd('/');

        // ═══ Unified projections ════════════════════════════════════════════════
        public string ToResourceName() => ToFullyQualifiedName();
        public string ToFullyQualifiedName() => ToUri().ToString();

        // ═══ ✨ NEW: SecretReference projection ═════════════════════════════════
        public SecretReference ToSecretReference()
        {
            var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrEmpty(VersionId))
                parameters["version"] = VersionId;

            // Emit full host to preserve Azure cloud context (public/china/gov/germany)
            return new SecretReference(
                SecretReferenceSchemes.AzureKeyVault,
                $"{VaultBaseUri.Host}/secrets/{SecretName}",
                parameters);
        }

        // ═══ ✨ NEW: Parsing entry-points ═══════════════════════════════════════
        public static AzureSecretVersionName Parse(string resourceName)
            => AzureSecretVersionNameParser.TryParse(resourceName, out var v) && v.HasValue
                ? v.Value
                : throw new FormatException(
                    $"Invalid Azure Key Vault secret resource name: '{resourceName}'.");

        public static bool TryParse(string? resourceName,
            [NotNullWhen(true)] out AzureSecretVersionName? value)
            => AzureSecretVersionNameParser.TryParse(resourceName, out value);

        // ═══ SecretReference → Azure (now delegates structural parsing to the parser) ═══
        public static AzureSecretVersionName ParseFromSecretReference(SecretReference reference)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference.Resource);

            if (!string.Equals(reference.Scheme,
                               SecretReferenceSchemes.AzureKeyVault,
                               StringComparison.OrdinalIgnoreCase))
                throw new SecretReferenceFormatException(
                    $"Expected scheme '{SecretReferenceSchemes.AzureKeyVault}' but got '{reference.Scheme}'.");

            var resource = reference.Resource.Trim('/');
            var queryVersion = reference["version"];

            if (!AzureSecretVersionNameParser.TryParseResource(resource, out var baseName) || !baseName.HasValue)
                throw new SecretReferenceFormatException(
                    $"Invalid Azure Key Vault resource: '{resource}'. " +
                    "Expected '<vault>[/secrets]/<secret>[/<version>]'.");

            // Query-string version wins over path version (documented precedence)
            if (!string.IsNullOrEmpty(queryVersion)
                && !string.Equals(queryVersion, baseName.Value.VersionId, StringComparison.Ordinal))
            {
                return new AzureSecretVersionName(
                    baseName.Value.VaultBaseUri.ToString(),
                    baseName.Value.SecretName,
                    queryVersion);
            }

            return baseName.Value;
        }

        public static bool TryParseFromSecretReference(SecretReference reference,
            [NotNullWhen(true)] out AzureSecretVersionName? value)
        {
            value = null;
            try { value = ParseFromSecretReference(reference); return true; }
            catch (SecretReferenceFormatException) { return false; }
            catch (ArgumentException) { return false; }
            catch (FormatException) { return false; }
        }
    }

}
