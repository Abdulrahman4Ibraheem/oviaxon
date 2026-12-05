using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: ValidationOptions Helpers
    // ==============================================================================================

    internal static class AwsValidationHelpers
    {
        public static void Require(string? value, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value))
                errors.Add($"{path} is required.");
        }

        public static void RequireReference(SecretReferenceOptions? reference, string path, ICollection<string> errors)
        {
            if (reference is null || (reference.Required && string.IsNullOrWhiteSpace(reference.Reference)))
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

        public static void ValidateRetry(RetryOptions retry, string path, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(retry);
            if (retry.MaxRetries < 0) errors.Add($"{path}:MaxRetries cannot be negative.");
            if (retry.BaseDelay < TimeSpan.Zero) errors.Add($"{path}:BaseDelay cannot be negative.");
            if (retry.MaxDelay < TimeSpan.Zero) errors.Add($"{path}:MaxDelay cannot be negative.");
            if (retry.MaxDelay < retry.BaseDelay) errors.Add($"{path}:MaxDelay must be >= BaseDelay.");
            if (retry.NetworkTimeout <= TimeSpan.Zero) errors.Add($"{path}:NetworkTimeout must be positive.");
        }

        /// <summary>
        /// Validates an AWS Region format (e.g., "us-east-1", "eu-west-2", "ap-southeast-3",
        /// "us-gov-west-1", "cn-north-1", "il-central-1").
        /// </summary>
        public static void ValidateRegionFormat(string? region, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(region)) return;

            // AWS region regex — covers standard, China, GovCloud, ISO, and future partitions.
            // Pattern: {geo}-{direction}-{number} with optional partition prefix.
            var pattern = @"^[a-z]{2}(-gov)?-[a-z]+-\d{1,2}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(region, pattern))
                errors.Add($"{path} '{region}' is not a valid AWS region format.");
        }

        /// <summary>
        /// Validates an AWS Account ID (exactly 12 digits).
        /// </summary>
        public static void ValidateAccountId(string? accountId, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(accountId)) return;
            if (accountId.Length != 12 || !accountId.All(char.IsDigit))
                errors.Add($"{path} must be exactly 12 digits.");
        }

        /// <summary>
        /// Validates an AWS ARN shape (arn:partition:service:region:account-id:resource).
        /// </summary>
        public static void ValidateArn(string? arn, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(arn)) return;
            if (!arn.StartsWith("arn:", StringComparison.Ordinal))
            {
                errors.Add($"{path} must start with 'arn:'.");
                return;
            }
            var parts = arn.Split(':', 6);
            if (parts.Length < 6)
                errors.Add($"{path} is not a valid ARN (expected at least 6 segments).");
        }

        /// <summary>
        /// Validates a KMS SecretId Id: either a UUID, an ARN, an alias ("alias/..."), or a raw key id.
        /// </summary>
        public static void ValidateKmsKeyId(string? keyId, string path, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(keyId)) return;
            if (keyId.StartsWith("arn:", StringComparison.Ordinal)) { ValidateArn(keyId, path, errors); return; }
            if (keyId.StartsWith("alias/", StringComparison.Ordinal)) return;
            if (Guid.TryParse(keyId, out _)) return;
            if (keyId.Length >= 1 && keyId.Length <= 2048) return;
            errors.Add($"{path} is not a valid KMS key identifier.");
        }

        /// <summary>
        /// Validates an IAM role session duration is within AWS limits (900s to 43200s).
        /// </summary>
        public static void ValidateRoleSessionDuration(int? seconds, string path, ICollection<string> errors)
        {
            if (seconds is null) return;
            if (seconds < AwsDefaults.MinRoleSessionDurationSeconds || seconds > AwsDefaults.MaxRoleSessionDurationSeconds)
                errors.Add($"{path} must be between {AwsDefaults.MinRoleSessionDurationSeconds} and {AwsDefaults.MaxRoleSessionDurationSeconds} seconds.");
        }

        public static bool IsPathWithinDirectory(string fullPath, string directory)
        {
            var canonicalDir = Path.GetFullPath(directory)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            var canonicalPath = Path.GetFullPath(fullPath);
            return canonicalPath.StartsWith(canonicalDir, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(canonicalPath, canonicalDir.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
        }

        public static void ValidateCredentialFile(
            string filePath,
            AwsCredentialFileSecurityOptions security,
            string path,
            ICollection<string> errors)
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
                if (security.AllowedDirectories.Count > 0)
                {
                    var allowed = security.AllowedDirectories.Any(dir =>
                        IsPathWithinDirectory(fullPath, dir));
                    if (!allowed && security.RequireAllowedDirectory)
                        errors.Add($"{path} is not under an allowed directory.");
                }

                if (security.EnforceStrictUnixPermissions &&
                    !OperatingSystem.IsWindows())
                {
                    try
                    {
                        var mode = File.GetUnixFileMode(fullPath);
                        var forbidden =
                            UnixFileMode.GroupWrite |
                            UnixFileMode.OtherWrite |
                            UnixFileMode.OtherRead;
                        if ((mode & forbidden) != 0)
                            errors.Add($"{path} has overly-permissive Unix permissions.");
                    }
                    catch
                    {
                        // Non-fatal on platforms that don't expose Unix modes.
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add($"{path} could not be accessed: {ex.Message}");
            }
        }
    }
}