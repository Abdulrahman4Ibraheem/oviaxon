using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Azure
{

    /// <summary>
    /// Parses both Azure Key Vault secret resource-name forms:
    ///   Resource : {vault}[/secrets]/{secret}[/{version}]   (vault = name or full host)
    ///   HTTPS URI: https://{vault}.vault.{cloud}/secrets/{secret}[/{version}]
    /// Disambiguates "secrets/" keyword case-insensitively; all other segments are whitelist-validated.
    /// </summary>
    internal static class AzureSecretVersionNameParser
    {
        private const int MaxResourceNameLength = 1024;
        private const int MaxSecretNameLength = 127;
        private const int VersionIdLength = 32;   // GUID in "N" format

        /// <summary>Auto-detects URI vs resource form. Prefer the explicit overloads when you know the shape.</summary>
        public static bool TryParse(string? input, [NotNullWhen(true)] out AzureSecretVersionName? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            var trimmed = input.AsSpan().TrimStart();
            return (trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                 || trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                ? TryParseUri(input, out value)
                : TryParseResource(input, out value);
        }

        // ── Resource form (no scheme, no authority) ─────────────────────────────
        public static bool TryParseResource(string? resourceName,
            [NotNullWhen(true)] out AzureSecretVersionName? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(resourceName))
                return false;

            var span = resourceName.AsSpan().Trim();
            if (span.Length > MaxResourceNameLength)
                return false;

            while (!span.IsEmpty && span[0] == '/') span = span[1..];
            while (!span.IsEmpty && span[^1] == '/') span = span[..^1];
            if (span.IsEmpty)
                return false;

            Span<Range> segs = stackalloc Range[4];
            var count = Split(span, segs, '/');
            if (count < 2 || count > 4)
                return false;

            var vaultSeg = span[segs[0]];
            if (vaultSeg.IsEmpty)
                return false;

            ReadOnlySpan<char> secretSeg;
            ReadOnlySpan<char> versionSeg = default;

            var hasSecretsKeyword = count >= 3 && IsSecretKeyword(span[segs[1]]);

            if (hasSecretsKeyword)
            {
                secretSeg = span[segs[2]];
                if (count == 4) versionSeg = span[segs[3]];
            }
            else
            {
                if (count == 4)
                    return false;           // {vault}/{a}/{b}/{c} without keyword → invalid
                secretSeg = span[segs[1]];
                versionSeg = count == 3 ? span[segs[2]] : default;
            }

            if (!IsValidObjectName(secretSeg))
                return false;

            string vaultHost;
            if (IsValidVaultHost(vaultSeg))
                vaultHost = vaultSeg.ToString();
            else if (IsValidVaultName(vaultSeg))
                vaultHost = $"{vaultSeg.ToString()}.vault.azure.net";
            else
                return false;

            string? versionId = null;
            if (!versionSeg.IsEmpty)
            {
                if (!IsValidVersionId(versionSeg))
                    return false;
                versionId = versionSeg.ToString();
            }

            try
            {
                value = new AzureSecretVersionName($"https://{vaultHost}", secretSeg.ToString(), versionId);
                return true;
            }
            catch (ArgumentException)
            { return false; }
        }

        // ── HTTPS URI form ──────────────────────────────────────────────────────
        public static bool TryParseUri(string? uriString,
            [NotNullWhen(true)] out AzureSecretVersionName? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(uriString)) return false;

            if (!Uri.TryCreate(uriString, UriKind.Absolute, out var uri)) return false;
            if (!string.Equals(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase)) return false;
            if (!string.IsNullOrEmpty(uri.UserInfo)
             || !string.IsNullOrEmpty(uri.Query)
             || !string.IsNullOrEmpty(uri.Fragment)) return false;

            if (!IsValidVaultHost(uri.Host.AsSpan())) return false;

            // Path: /secrets/{name}[/{version}]
            var path = uri.AbsolutePath.AsSpan();
            if (path.IsEmpty || path[0] != '/') return false;
            path = path[1..];

            Span<Range> segs = stackalloc Range[3];
            var count = Split(path, segs, '/');
            if (count < 2 || count > 3) return false;
            if (!IsSecretKeyword(path[segs[0]])) return false;

            var secretSeg = path[segs[1]];
            if (!IsValidObjectName(secretSeg)) return false;

            string? versionId = null;
            if (count == 3)
            {
                var versionSeg = path[segs[2]];
                if (!IsValidVersionId(versionSeg)) return false;
                versionId = versionSeg.ToString();
            }

            try
            {
                value = new AzureSecretVersionName(uri.GetLeftPart(UriPartial.Authority),
                                                   secretSeg.ToString(), versionId);
                return true;
            }
            catch (ArgumentException) { return false; }
        }

        // ── Helpers ─────────────────────────────────────────────────────────────
        private static int Split(ReadOnlySpan<char> text, Span<Range> segments, char separator)
        {
            var count = 0;
            var start = 0;
            for (var i = 0; i <= text.Length; i++)
            {
                if (i < text.Length && text[i] != separator) continue;
                if (count >= segments.Length) return -1;
                segments[count++] = new Range(start, i);
                start = i + 1;
            }
            return count;
        }

        private static bool IsSecretKeyword(ReadOnlySpan<char> segment)
            => segment.Equals("secrets", StringComparison.OrdinalIgnoreCase);

        // Mirrors: \A[A-Za-z0-9-]{1,127}\z
        private static bool IsValidObjectName(ReadOnlySpan<char> value)
        {
            if (value.Length < 1 || value.Length > MaxSecretNameLength) return false;
            foreach (var c in value)
                if (!char.IsAsciiLetterOrDigit(c) && c != '-') return false;
            return true;
        }

        // Mirrors: \A[A-Za-z][A-Za-z0-9-]{1,22}[A-Za-z0-9]\z
        private static bool IsValidVaultName(ReadOnlySpan<char> value)
        {
            if (value.Length < 3 || value.Length > 24) return false;
            if (!char.IsAsciiLetter(value[0])) return false;
            if (!char.IsAsciiLetterOrDigit(value[^1])) return false;
            foreach (var c in value[1..^1])
                if (!char.IsAsciiLetterOrDigit(c) && c != '-') return false;
            return true;
        }

        // Mirrors: {vaultName}\.vault\.(azure.net|azure.cn|usgovcloudapi.net|microsoftazure.de)
        private static bool IsValidVaultHost(ReadOnlySpan<char> value)
        {
            const int sepLen = 7; // ".vault."
            var sepIdx = value.IndexOf(".vault.".AsSpan(), StringComparison.OrdinalIgnoreCase);
            if (sepIdx < 0) return false;

            if (!IsValidVaultName(value[..sepIdx])) 
                return false;

            var domain = value[(sepIdx + sepLen)..];
            return domain.Equals("azure.net", StringComparison.OrdinalIgnoreCase)
                || domain.Equals("azure.cn", StringComparison.OrdinalIgnoreCase)
                || domain.Equals("usgovcloudapi.net", StringComparison.OrdinalIgnoreCase)
                || domain.Equals("microsoftazure.de", StringComparison.OrdinalIgnoreCase);
        }

        // 32 hex chars (Guid "N" format)
        private static bool IsValidVersionId(ReadOnlySpan<char> value)
        {
            if (value.Length != VersionIdLength) 
                return false;
            foreach (var c in value)
                if (!char.IsAsciiHexDigit(c)) 
                    return false;

            return true;

        }

    }

}
