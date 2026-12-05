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

    internal static class AzureValidationHelpers
    {
        public static void Require(string? value, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value)) errors.Add($"{path} is required.");
        }

        public static void RequireReference(SecretReferenceOptions reference, string path, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(reference);
            if (reference.Required && string.IsNullOrWhiteSpace(reference.Reference))
                errors.Add($"{path}:Reference is required.");
        }

        public static void ValidateHttpsUri(string? value, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value)) { errors.Add($"{path} is required."); return; }
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)) { errors.Add($"{path} must be an absolute URI."); return; }
            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                errors.Add($"{path} must use HTTPS.");
        }

        public static void ValidateHostOnly(string? value, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            if (value.Contains("://", StringComparison.Ordinal) ||
                value.Contains('/', StringComparison.Ordinal) ||
                value.Contains('?', StringComparison.Ordinal) ||
                value.Contains('#', StringComparison.Ordinal))
                errors.Add($"{path} must be a host only (no scheme, path, or query).");
        }

        public static void ValidatePositive(TimeSpan value, string path, ICollection<string> errors)
        {
            if (value <= TimeSpan.Zero) errors.Add($"{path} must be positive.");
        }

        public static void ValidateOptionalPositive(TimeSpan? value, string path, ICollection<string> errors)
        {
            if (value is TimeSpan t && t <= TimeSpan.Zero)
                errors.Add($"{path} must be positive when specified.");
        }

        public static void ValidateGuidIfSpecified(string? value, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            if (!Guid.TryParse(value, out _)) errors.Add($"{path} must be a valid GUID.");
        }

        public static void ValidateResourceId(string? value, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value)) { errors.Add($"{path} is required."); return; }
            // Azure Resource ID shape check without depending on Azure SDK here.
            if (!value.StartsWith("/subscriptions/", StringComparison.OrdinalIgnoreCase) &&
                !value.StartsWith("/providers/", StringComparison.OrdinalIgnoreCase))
                errors.Add($"{path} is not a valid Azure Resource ID.");
        }

        public static void ValidateRetry(RetryOptions retry, string path, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(retry);
            if (retry.MaxRetries < 0) errors.Add($"{path}:MaxRetries cannot be negative.");
            if (retry.BaseDelay < TimeSpan.Zero) errors.Add($"{path}:BaseDelay cannot be negative.");
            if (retry.MaxDelay < TimeSpan.Zero) errors.Add($"{path}:MaxDelay cannot be negative.");
            if (retry.MaxDelay < retry.BaseDelay) errors.Add($"{path}:MaxDelay must be >= BaseDelay.");
            if (retry.NetworkTimeout <= TimeSpan.Zero) errors.Add($"{path}:NetworkTimeout must be positive.");
        }

        public static void ValidateTenantSet(IEnumerable<string>? tenants, string path, ICollection<string> errors)
        {
            if (tenants is null) return;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var tenant in tenants)
            {
                if (string.IsNullOrWhiteSpace(tenant)) { errors.Add($"{path} contains an empty tenant."); continue; }
                if (!seen.Add(tenant)) errors.Add($"{path} contains duplicate tenant '{tenant}'.");
                if (tenant == "*") continue;
                ValidateGuidIfSpecified(tenant, path, errors);
            }
        }

        public static void ValidateCredentialFile(string filePath, AzureCredentialFileSecurityOptions security, string path, ICollection<string> errors)
        {
            try
            {
                var fullPath = Path.GetFullPath(filePath);
                if (security.RequireAbsolutePath && !Path.IsPathRooted(fullPath))
                {
                    errors.Add($"{path} must be an absolute path.");
                    return;
                }
                if (!File.Exists(fullPath))
                {
                    if (security.RequireExistingFile) errors.Add($"{path} does not exist.");
                    return;
                }
                var fi = new FileInfo(fullPath);
                if (security.RejectSymlinks && fi.LinkTarget is not null)
                    errors.Add($"{path} must not be a symlink.");
                if (security.RequireRegularFile && (fi.Attributes & FileAttributes.Directory) != 0)
                    errors.Add($"{path} must point to a regular file.");
                if (security.MaxFileSizeBytes.HasValue && fi.Length > security.MaxFileSizeBytes.Value)
                    errors.Add($"{path} exceeds maximum size of {security.MaxFileSizeBytes.Value} bytes.");
                if (security.RequireReadOnlyFile && !fi.IsReadOnly)
                    errors.Add($"{path} must be read-only.");
            }
            catch (Exception ex)
            {
                errors.Add($"{path} could not be accessed: {ex.Message}");
            }
        }

        internal static void ValidateManagedIdentity(AzureManagedIdentityOptions options, string path, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(options);
            switch (options.Type)
            {
                case AzureManagedIdentityType.SystemAssigned:
                    if (!string.IsNullOrWhiteSpace(options.ClientId))
                        errors.Add($"{path}:ClientId must be empty when Type is SystemAssigned.");
                    if (!string.IsNullOrWhiteSpace(options.ResourceId))
                        errors.Add($"{path}:ResourceId must be empty when Type is SystemAssigned.");
                    break;
                case AzureManagedIdentityType.UserAssignedClientId:
                    Require(options.ClientId, $"{path}:ClientId", errors);
                    ValidateGuidIfSpecified(options.ClientId, $"{path}:ClientId", errors);
                    if (!string.IsNullOrWhiteSpace(options.ResourceId))
                        errors.Add($"{path}:ResourceId must be empty when Type is UserAssignedClientId.");
                    break;
                case AzureManagedIdentityType.UserAssignedResourceId:
                    ValidateResourceId(options.ResourceId, $"{path}:ResourceId", errors);
                    if (!string.IsNullOrWhiteSpace(options.ClientId))
                        errors.Add($"{path}:ClientId must be empty when Type is UserAssignedResourceId.");
                    break;
                default:
                    errors.Add($"{path}:Type contains unsupported value '{options.Type}'.");
                    break;
            }
            if (options.MaxApplicationIdLength is <= 0)
                errors.Add($"{path}:MaxApplicationIdLength must be greater than zero.");
            ValidateRetry(options.RetryOptions, $"{path}:RetryOptions", errors);
            ValidateTenantSet(options.AdditionallyAllowedTenants, $"{path}:AdditionallyAllowedTenants", errors);
        }
    }

}
