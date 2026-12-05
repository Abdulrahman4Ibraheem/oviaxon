using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Security.Secrets
{


    /// <summary>
    /// Converts provider-native resource identifiers (ARN / GCP resource name / Azure KV URI)
    /// <b>or</b> secret-reference URIs into a fully validated <see cref="SecretReference"/>.
    /// Every returned reference is guaranteed to be consumable by the matching
    /// <c>*SecretVersionName.ParseFromSecretReference</c>.
    /// </summary>
    internal static class SecretReferenceMappers
    {
        // ─────────────────────────────────────────────────────────────────────────
        // GOOGLE
        // ─────────────────────────────────────────────────────────────────────────
        public static SecretReference MapGoogle(string input, int maxLength = SecretReferenceParser.DefaultMaxLength)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(input);
            var trimmed = input.Trim();

            if (StartsWithScheme(trimmed, SecretReferenceSchemes.GoogleSecretManager))
            {
                var reference = SecretReferenceParser.Parse(trimmed, maxLength);
                _ = GoogleSecretVersionName.ParseFromSecretReference(reference); // must succeed
                return reference;
            }

            // Native GCP resource name — validated by the zero-alloc parser
            if (!GoogleSecretVersionNameRules.TryParse(trimmed, out var parsed) || !parsed.HasValue)
                throw new SecretReferenceFormatException(
                    $"Invalid Google Secret Manager resource name: '{trimmed}'.");

            var uri = $"{SecretReferenceSchemes.GoogleSecretManager}:///{trimmed}";
            var result = SecretReferenceParser.Parse(uri, maxLength);
            _ = GoogleSecretVersionName.ParseFromSecretReference(result);
            return result;
        }

        // ─────────────────────────────────────────────────────────────────────────
        // AZURE
        // ─────────────────────────────────────────────────────────────────────────
        public static SecretReference MapAzure(string input, int maxLength = SecretReferenceParser.DefaultMaxLength)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(input);
            var trimmed = input.Trim();

            if (StartsWithScheme(trimmed, SecretReferenceSchemes.AzureKeyVault))
            {
                var reference = SecretReferenceParser.Parse(trimmed, maxLength);
                _ = AzureSecretVersionName.ParseFromSecretReference(reference);
                return reference;
            }

            // Native Azure Key Vault HTTPS URI: https://{vault}.vault.azure.net/secrets/{secret}[/{version}]
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) ||
                !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                throw new SecretReferenceFormatException(
                    "Azure Key Vault input must be an https URI (or an azure-kv:// reference).");
            }

            if (!AzureResourceNameValidators.IsValidVaultHost(uri.Host))
                throw new SecretReferenceFormatException(
                    $"'{uri.Host}' is not a valid Azure Key Vault host.");

            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length < 2 ||
                !segments[0].Equals("secrets", StringComparison.OrdinalIgnoreCase))
            {
                throw new SecretReferenceFormatException(
                    $"Invalid Azure Key Vault path '{uri.AbsolutePath}'. " +
                    "Expected '/secrets/{secret}[/{version}]'.");
            }

            var secret = Uri.UnescapeDataString(segments[1]);
            var version = segments.Length >= 3 ? Uri.UnescapeDataString(segments[2]) : null;

            // Preserve full host (works for azure.net / azure.cn / usgovcloudapi.net / microsoftazure.de)
            var referenceUri =
                $"{SecretReferenceSchemes.AzureKeyVault}://{uri.Host}/secrets/{Uri.EscapeDataString(secret)}";

            if (!string.IsNullOrEmpty(version))
                referenceUri += $"?version={Uri.EscapeDataString(version)}";

            var result = SecretReferenceParser.Parse(referenceUri, maxLength);
            _ = AzureSecretVersionName.ParseFromSecretReference(result);
            return result;
        }

        // ─────────────────────────────────────────────────────────────────────────
        // AWS
        // ─────────────────────────────────────────────────────────────────────────
        public static SecretReference MapAws(string input, int maxLength = SecretReferenceParser.DefaultMaxLength)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(input);
            var trimmed = input.Trim();

            if (StartsWithScheme(trimmed, SecretReferenceSchemes.AwsSecretsManager))
            {
                var reference = SecretReferenceParser.Parse(trimmed, maxLength);
                _ = AwsSecretVersionName.ParseFromSecretReference(reference);
                return reference;
            }

            // Native ARN → path-form to dodge the "arn:aws:…" authority ambiguity
            if (AwsResourceNameValidators.IsValidSecretsManagerArn(trimmed))
            {
                var uri = $"{SecretReferenceSchemes.AwsSecretsManager}:///{trimmed}";
                var result = SecretReferenceParser.Parse(uri, maxLength);
                _ = AwsSecretVersionName.ParseFromSecretReference(result);
                return result;
            }

            // Bare secret name → also valid (Region/AccountId must be supplied via query params
            // on the aws-sm:// form if you want ToFullyQualifiedName to succeed).
            if (AwsResourceNameValidators.IsValidSecretName(trimmed))
            {
                var uri = $"{SecretReferenceSchemes.AwsSecretsManager}:///{trimmed}";
                var result = SecretReferenceParser.Parse(uri, maxLength);
                _ = AwsSecretVersionName.ParseFromSecretReference(result);
                return result;
            }

            throw new SecretReferenceFormatException(
                "AWS input must be a secret name, a Secrets Manager ARN, " +
                "or an aws-sm:// reference.");
        }

        // ─────────────────────────────────────────────────────────────────────────
        // Helper
        // ─────────────────────────────────────────────────────────────────────────
        private static bool StartsWithScheme(string input, string scheme) =>
            input.StartsWith(scheme, StringComparison.OrdinalIgnoreCase) &&
            input.Length > scheme.Length &&
            input[scheme.Length] == ':';
    
    }

}
