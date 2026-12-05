namespace OVIAXON.Infrastructure.Security.Secrets
{


    /// <summary>
    /// Enterprise-grade, allocation-conscious parser for SecretReference URIs.
    /// Validates against SSRF, ReDoS, length-based DoS, and malformed authority.
    /// </summary>
    internal static class SecretReferenceParser
    {
        public const int DefaultMaxLength = 4096;
        private const int MaxQueryLength = 2048;
        private const int MaxResourceLength = 3072;
        private const int MaxParameters = 64;

        public static SecretReference Parse(string reference, int maxLength = DefaultMaxLength)
        {
            // 1. Input validation
            if (string.IsNullOrWhiteSpace(reference))
                throw new SecretReferenceFormatException("Secret reference cannot be null or empty.");

            if (maxLength is <= 0 or > 65536)
                throw new ArgumentOutOfRangeException(nameof(maxLength),
                    "Max length must be between 1 and 65536.");

            var trimmed = reference.Trim();
            if (trimmed.Length > maxLength)
                throw new SecretReferenceFormatException(
                    $"Secret reference exceeds the maximum allowed length of {maxLength} characters.");

            // 2. Reject control chars (header injection / log forging / NUL bytes)
            foreach (var c in trimmed)
            {
                if (char.IsControl(c))
                    throw new SecretReferenceFormatException(
                        "Secret reference contains invalid control characters.");
            }

            // 3. Parse as absolute URI
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
                throw new SecretReferenceFormatException(
                    "Secret reference must be a valid absolute URI-like value.");

            // 4. Security guards
            if (!string.IsNullOrEmpty(uri.UserInfo))
                throw new SecretReferenceFormatException(
                    "Secret reference must not contain user information (userinfo).");

            if (!string.IsNullOrEmpty(uri.Fragment))
                throw new SecretReferenceFormatException(
                    "Secret reference must not contain a fragment.");

            if (uri.Query.Length > MaxQueryLength)
                throw new SecretReferenceFormatException(
                    $"Secret reference query string exceeds {MaxQueryLength} characters.");

            // 5. Scheme validation (normalized to lowercase by Uri)
            var scheme = uri.Scheme;
            if (!IsAllowedScheme(scheme))
                throw new SecretReferenceFormatException(
                    $"Unsupported secret reference scheme '{scheme}'.");

            // 6. Extract components
            var parameters = ParseQuery(uri.Query);
            var resource = ExtractResource(uri, scheme);

            if (string.IsNullOrWhiteSpace(resource))
                throw new SecretReferenceFormatException(
                    $"Secret reference for scheme '{scheme}' does not contain a valid resource.");

            if (resource.Length > MaxResourceLength)
                throw new SecretReferenceFormatException(
                    $"Secret reference resource exceeds {MaxResourceLength} characters.");

            return new SecretReference(scheme, resource, parameters);
        }

        private static bool IsAllowedScheme(string scheme) =>
            scheme is SecretReferenceSchemes.AwsSecretsManager
                   or SecretReferenceSchemes.AzureKeyVault
                   or SecretReferenceSchemes.GoogleSecretManager
                   or SecretReferenceSchemes.Environment
                   or SecretReferenceSchemes.File;

        private static string ExtractResource(Uri uri, string scheme) 
            => scheme switch
        {
            SecretReferenceSchemes.Environment => ExtractEnvironmentResource(uri),
            SecretReferenceSchemes.File => ExtractFileResource(uri),
            SecretReferenceSchemes.AzureKeyVault => ExtractAzureResource(uri),
            SecretReferenceSchemes.GoogleSecretManager => ExtractPathBasedResource(uri),
            SecretReferenceSchemes.AwsSecretsManager => ExtractPathBasedResource(uri),
            _ => throw new SecretReferenceFormatException($"Unsupported scheme '{scheme}'.")
        };


        // ── Environment ────────────────────────────────────────────────────────────
        private static string ExtractEnvironmentResource(Uri uri)
        {
            // Authority يحافظ على الحالة الأصلية بدل Host الذي يـ lowercases
            // (Uri.Authority يعيد "user@host:port" لكننا منعنا userinfo مسبقاً، وقد نمنع port)
            var host = Uri.UnescapeDataString(uri.Authority);
            var path = uri.AbsolutePath.Trim('/').Replace('/', '_');

            if (string.IsNullOrEmpty(host))
                return Uri.UnescapeDataString(path);

            if (string.IsNullOrEmpty(path))
                return host;

            return host + "_" + Uri.UnescapeDataString(path);
        }

        // ── File ───────────────────────────────────────────────────────────────────
        private static string ExtractFileResource(Uri uri)
        {
            var path = uri.LocalPath;
            if (string.IsNullOrWhiteSpace(path))
                throw new SecretReferenceFormatException(
                    "File secret reference must specify a path.");

            return Uri.UnescapeDataString(path);
        }

        // ── Azure Key Vault ────────────────────────────────────────────────────────
        private static string ExtractAzureResource(Uri uri)
        {
            if (string.IsNullOrWhiteSpace(uri.Host))
                throw new SecretReferenceFormatException(
                    "Azure Key Vault reference must contain a vault name/host.");

            var vault = uri.Host;
            var path = uri.AbsolutePath.Trim('/');

            if (path.StartsWith("secrets/", StringComparison.OrdinalIgnoreCase))
                path = path["secrets/".Length..];

            if (string.IsNullOrWhiteSpace(path))
                throw new SecretReferenceFormatException(
                    "Azure Key Vault reference must contain a secret name.");

            return $"{vault}/{Uri.UnescapeDataString(path)}";
        }

        // ── Google / AWS (path-centric) ────────────────────────────────────────────
        /// <summary>
        /// Handles both:
        ///   scheme://{host}/{path}   (e.g. google-sm://projects/p/secrets/s/versions/v)
        ///   scheme:///{path}         (e.g. aws-sm:///arn:aws:secretsmanager:...)
        /// </summary>
        private static string ExtractPathBasedResource(Uri uri)
        {
            var host = uri.Host;
            var path = uri.AbsolutePath;

            // scheme:///path (empty authority)
            if (string.IsNullOrEmpty(host))
                return Uri.UnescapeDataString(path.Trim('/'));

            // scheme://host/path
            if (path is "/" or "")
                return Uri.UnescapeDataString(host);

            return Uri.UnescapeDataString(host + path);
        }


        // ── Query string ───────────────────────────────────────────────────────────
        private static IReadOnlyDictionary<string, string> ParseQuery(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var span = query.AsSpan().TrimStart('?');
            var start = 0;

            for (var i = 0; i <= span.Length; i++)
            {
                if (i < span.Length && span[i] != '&')
                    continue;

                var pair = span[start..i];
                start = i + 1;

                if (pair.IsEmpty) continue;

                var eq = pair.IndexOf('=');
                ReadOnlySpan<char> rawKey = eq < 0 ? pair : pair[..eq];
                ReadOnlySpan<char> rawVal = eq < 0 ? default : pair[(eq + 1)..];

                if (rawKey.IsEmpty) continue;

                // Per RFC 3986: '+' is literal, only %XX is decoded.
                var key = Uri.UnescapeDataString(rawKey.ToString());
                if (string.IsNullOrWhiteSpace(key)) 
                    continue;

                if (result.Count >= MaxParameters)
                    throw new SecretReferenceFormatException(
                        $"Query string exceeds the maximum of {MaxParameters} parameters.");

                var value = rawVal.IsEmpty ? string.Empty : Uri.UnescapeDataString(rawVal.ToString());

                // Last value wins (documented behavior)
                result[key] = value;
            }

            return result;
        }
        
    }

}

