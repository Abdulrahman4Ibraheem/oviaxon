

namespace OVIAXON.Infrastructure.Cloud.Google
{


    internal sealed class GoogleExternalAccountConfigBuilder : IGoogleExternalAccountConfigBuilder
    {
        private const string GenerateAccessTokenSuffix = ":generateAccessToken";

        // RFC 9110 "token" special characters (letters and digits are checked separately).
        private const string HttpTokenSpecialChars = "!#$%&'*+-.^_`|~";

        private static readonly bool IsWindows = OperatingSystem.IsWindows();


        private readonly IGoogleExternalAccountSecurityValidator _securityValidator;

        public GoogleExternalAccountConfigBuilder(IGoogleExternalAccountSecurityValidator securityValidator)
            => _securityValidator = securityValidator
                ?? throw new ArgumentNullException(nameof(securityValidator));

        public string Build(GoogleExternalAccountOptions external, string stsTokenUrl)
        {
            ArgumentNullException.ThrowIfNull(external);
            ArgumentException.ThrowIfNullOrWhiteSpace(stsTokenUrl);

            _securityValidator.Validate(external, stsTokenUrl);

            var audience = RequireText(
                external.Audience, nameof(external.Audience),
                "AuthenticationOptions:ExternalAccountOptions:Audience is required.");

            var subjectTokenType = RequireText(
                external.SubjectTokenType, nameof(external.SubjectTokenType),
                "AuthenticationOptions:ExternalAccountOptions:SubjectTokenType is required.");

            if (!GoogleSubjectTokenTypes.IsKnown(subjectTokenType))
                throw new InvalidOperationException($"Unknown SubjectTokenType: '{subjectTokenType}'.");

            EnsureSubjectTokenTypeMatchesSource(subjectTokenType, external.SourceType);

            var credentialSource = BuildCredentialSource(external);

            var root = new JsonObject
            {
                [GoogleExternalAccountJsonFields.Type] = GoogleCredentialConstants.ExternalAccountType,
                [GoogleExternalAccountJsonFields.Audience] = audience,
                [GoogleExternalAccountJsonFields.SubjectTokenType] = subjectTokenType,
                [GoogleExternalAccountJsonFields.TokenUrl] = stsTokenUrl,
                [GoogleExternalAccountJsonFields.CredentialSource] = credentialSource
            };

            ApplyServiceAccountImpersonation(root, external);
            ApplyWorkforceSettings(root, external);

            // The result may embed secrets (e.g. SourceUrlHeaders): never log it.
            return root.ToJsonString();
        }

        // ─────────────────────────────────────────────────────────────────
        // Top-level blocks
        // ─────────────────────────────────────────────────────────────────

        private static void EnsureSubjectTokenTypeMatchesSource(
            string subjectTokenType,
            GoogleExternalAccountSourceType sourceType)
        {
            var isAwsToken = string.Equals(subjectTokenType, GoogleExternalAccountProtocol.AwsSubjectTokenType, StringComparison.Ordinal);

            if (sourceType == GoogleExternalAccountSourceType.Aws && !isAwsToken)
                throw new InvalidOperationException(
                    $"AWS source requires SubjectTokenType '{GoogleExternalAccountProtocol.AwsSubjectTokenType}'.");
            
            if (sourceType != GoogleExternalAccountSourceType.Aws && isAwsToken)
                throw new InvalidOperationException(
                    $"SubjectTokenType '{GoogleExternalAccountProtocol.AwsSubjectTokenType}' is only valid with the AWS source.");
        }

        private static void ApplyServiceAccountImpersonation(JsonObject root, GoogleExternalAccountOptions external)
        {
            var hasUrl = !string.IsNullOrWhiteSpace(external.ServiceAccountImpersonationUrl);
            var lifetime = external.ServiceAccountTokenLifetime;

            // Service-account impersonation block: the lifetime is meaningless without its URL.
            if (lifetime.HasValue && !hasUrl)
            {
                throw new InvalidOperationException(
                    "ServiceAccountTokenLifetime is set but ServiceAccountImpersonationUrl is missing. " +
                    "Both must be configured together.");
            }

            if (hasUrl)
            {
                var url = ParseHttpUrl(
                    external.ServiceAccountImpersonationUrl,
                    nameof(external.ServiceAccountImpersonationUrl),
                    httpsOnly: true);

                if (!url.AbsolutePath.EndsWith(GenerateAccessTokenSuffix, StringComparison.Ordinal))
                    throw new InvalidOperationException(
                        $"ServiceAccountImpersonationUrl must end with '{GenerateAccessTokenSuffix}'.");

                root[GoogleExternalAccountJsonFields.ServiceAccountImpersonationUrl] =
                    external.ServiceAccountImpersonationUrl;
            }

            if (lifetime is TimeSpan value)
            {
                if (value < TimeSpan.FromSeconds(GoogleExternalAccountLimits.MinImpersonationLifetimeSeconds)
                    || value > TimeSpan.FromSeconds(GoogleExternalAccountLimits.MaxImpersonationLifetimeSeconds))
                {
                    throw new InvalidOperationException(
                        $"ServiceAccountTokenLifetime must be between {GoogleExternalAccountLimits.MinImpersonationLifetimeSeconds} " +
                        $"and {GoogleExternalAccountLimits.MaxImpersonationLifetimeSeconds} seconds (10 minutes to 12 hours).");
                }

                root[GoogleExternalAccountJsonFields.ServiceAccountImpersonation] = new JsonObject
                {
                    [GoogleServiceAccountImpersonationJsonFields.TokenLifetimeSeconds] = (int)value.TotalSeconds
                };
            }
        }

        private static void ApplyWorkforceSettings(JsonObject root, GoogleExternalAccountOptions external)
        {
            var hasUserProject = !string.IsNullOrWhiteSpace(external.WorkforcePoolUserProject);

            if (external.Kind == GoogleExternalAccountKind.Workforce)
            {
                if (!hasUserProject)
                    throw new InvalidOperationException(
                        "WorkforcePoolUserProject is required for Workforce Identity Federation.");

                root[GoogleExternalAccountJsonFields.WorkforcePoolUserProject] = RequireText(
                    external.WorkforcePoolUserProject, nameof(external.WorkforcePoolUserProject),
                    "WorkforcePoolUserProject is required for Workforce Identity Federation.");
            }
            else if (hasUserProject)
            {
                throw new InvalidOperationException(
                    "WorkforcePoolUserProject is only valid when Kind = Workforce.");
            }
        }

        // ─────────────────────────────────────────────────────────────────
        // Credential sources
        // ─────────────────────────────────────────────────────────────────

        private static JsonObject BuildCredentialSource(GoogleExternalAccountOptions external)
            => external.SourceType switch
            {
                GoogleExternalAccountSourceType.File => BuildFileSource(external),
                GoogleExternalAccountSourceType.Url => BuildUrlSource(external),
                GoogleExternalAccountSourceType.Aws => BuildAwsSource(external),
                GoogleExternalAccountSourceType.Executable => BuildExecutableSource(external),
                _ => throw new ArgumentOutOfRangeException(
                    nameof(external), external.SourceType,
                    "Unsupported external-account source type.")
            };

        private static JsonObject BuildFileSource(GoogleExternalAccountOptions external)
        {
            var file = RequireText(
                external.SourceFilePath, nameof(external.SourceFilePath),
                "SourceFilePath is required for File source.");

            var source = new JsonObject
            {
                [GoogleExternalAccountCredentialSourceFields.File] = file
            };

            ApplyFormat(source, external);
            return source;
        }

        private static JsonObject BuildUrlSource(GoogleExternalAccountOptions external)
        {
            if (string.IsNullOrWhiteSpace(external.SourceUrl))
                throw new InvalidOperationException("SourceUrl is required for URL source.");

            ParseHttpUrl(external.SourceUrl, nameof(external.SourceUrl), httpsOnly: false);

            var source = new JsonObject
            {
                [GoogleExternalAccountCredentialSourceFields.Url] = external.SourceUrl
            };

            if (external.SourceUrlHeaders is { Count: > 0 })
                source[GoogleExternalAccountCredentialSourceFields.Headers] = BuildHeaders(external.SourceUrlHeaders);

            ApplyFormat(source, external);
            return source;
        }

        private static JsonObject BuildHeaders(IEnumerable<KeyValuePair<string, string>> headers)
        {
            var result = new JsonObject();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var (key, value) in headers)
            {
                if (string.IsNullOrWhiteSpace(key) || !key.All(IsHttpTokenChar))
                    throw new InvalidOperationException("SourceUrlHeaders contains an invalid header name.");

                if (!seen.Add(key))
                    throw new InvalidOperationException($"SourceUrlHeaders contains a duplicate header: '{key}'.");

                if (value is null || value.Any(static c => (c < 0x20 && c != '\t') || c == 0x7F))
                    throw new InvalidOperationException(
                        $"SourceUrlHeaders value for '{key}' is null or contains control characters.");

                result[key] = value;
            }

            return result;
        }

        private static JsonObject BuildExecutableSource(GoogleExternalAccountOptions external)
        {
            RejectFormat(external, "Executable");

            var path = RequireText(
                external.ExecutablePath, nameof(external.ExecutablePath),
                "AuthenticationOptions:ExternalAccountOptions:ExecutablePath is required for Executable source.");

            if (!Path.IsPathFullyQualified(path))
                throw new InvalidOperationException($"ExecutablePath must be an absolute path. Got: '{path}'.");

            RejectTraversal(path, nameof(external.ExecutablePath));

            var command = BuildCommandLine(path, external.ExecutableArguments);

            // Google's spec nests every executable setting under credential_source.executable.
            var executable = new JsonObject
            {
                [GoogleExecutableCredentialSourceFields.Command] = command
            };

            if (external.ExecutableTimeout is TimeSpan timeout)
            {
                if (timeout < TimeSpan.FromMilliseconds(GoogleExternalAccountLimits.MinExecutableTimeoutMs)
                    || timeout > TimeSpan.FromMilliseconds(GoogleExternalAccountLimits.MaxExecutableTimeoutMs))
                {
                    throw new InvalidOperationException("ExecutableTimeout must be between 5 and 120 seconds.");
                }

                executable[GoogleExecutableCredentialSourceFields.TimeoutMillis] = (int)timeout.TotalMilliseconds;
            }

            if (!string.IsNullOrWhiteSpace(external.ExecutableOutputFile))
            {
                var outputFile = RequireText(
                    external.ExecutableOutputFile, nameof(external.ExecutableOutputFile), "unreachable");

                if (!Path.IsPathFullyQualified(outputFile))
                    throw new InvalidOperationException(
                        $"ExecutableOutputFile must be an absolute path. Got: '{outputFile}'.");

                RejectTraversal(outputFile, nameof(external.ExecutableOutputFile));
                executable[GoogleExecutableCredentialSourceFields.OutputFile] = outputFile;
            }

            if (external.ExecutableInteractiveTimeout is TimeSpan interactive)
            {
                if (interactive <= TimeSpan.Zero)
                    throw new InvalidOperationException("ExecutableInteractiveTimeout must be greater than zero.");

                if (interactive.TotalMilliseconds > int.MaxValue)
                    throw new InvalidOperationException("ExecutableInteractiveTimeout is too large.");

                executable[GoogleExecutableCredentialSourceFields.InteractiveTimeoutMillis] =
                    (int)interactive.TotalMilliseconds;
            }

            return new JsonObject
            {
                [GoogleExternalAccountCredentialSourceFields.Executable] = executable
            };
        }

        private static JsonObject BuildAwsSource(GoogleExternalAccountOptions external)
        {
            RejectFormat(external, "AWS");

            var aws = external.AwsCredentialSourceOptions
                ?? throw new InvalidOperationException(
                    "AuthenticationOptions:ExternalAccountOptions:AwsCredentialSourceOptions is required for AWS source.");

            var environmentId = RequireText(
                Coalesce(aws.EnvironmentId, GoogleExternalAccountDefaults.AwsEnvironmentId),
                nameof(aws.EnvironmentId), "unreachable");

            var regionUrl = Coalesce(aws.RegionUrl, GoogleExternalAccountDefaults.AwsRegionUrlDefault);
            var credentialUrl = Coalesce(aws.CredentialUrl, GoogleExternalAccountDefaults.AwsCredentialUrlDefault);
            var verificationUrl = Coalesce(
                aws.RegionalCredentialVerificationUrl,
                GoogleExternalAccountDefaults.AwsRegionalCredentialVerificationUrlDefault);

            // IMDS endpoints are plain http link-local addresses: http(s) is allowed, credentials in the URL are not.
            ParseHttpUrl(regionUrl, nameof(aws.RegionUrl), httpsOnly: false);
            ParseHttpUrl(credentialUrl, nameof(aws.CredentialUrl), httpsOnly: false);

            // Contains a "{region}" placeholder, so it is NOT a parseable absolute URI: check it as text.
            RequireText(verificationUrl, nameof(aws.RegionalCredentialVerificationUrl), "unreachable");
            if (!verificationUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("RegionalCredentialVerificationUrl must use HTTPS.");

            var source = new JsonObject
            {
                [GoogleExternalAccountCredentialSourceFields.EnvironmentId] = environmentId,
                [GoogleExternalAccountCredentialSourceFields.RegionUrl] = regionUrl,
                [GoogleExternalAccountCredentialSourceFields.Url] = credentialUrl,
                [GoogleExternalAccountCredentialSourceFields.RegionalCredentialVerificationUrl] = verificationUrl
            };

            // Respect RequireImdsv2: only emit the IMDSv2 session-token URL when required.
            if (aws.RequireImdsv2)
            {
                var imdsv2Url = Coalesce(
                    aws.Imdsv2SessionTokenUrl,
                    GoogleExternalAccountDefaults.AwsImdsv2SessionTokenUrlDefault);

                ParseHttpUrl(imdsv2Url, nameof(aws.Imdsv2SessionTokenUrl), httpsOnly: false);
                source[GoogleExternalAccountCredentialSourceFields.Imdsv2SessionTokenUrl] = imdsv2Url;
            }

            return source;
        }

        // ─────────────────────────────────────────────────────────────────
        // Command line (executable source)
        // ─────────────────────────────────────────────────────────────────

        /// <summary>
        /// Builds the executable command string. Google's client libraries do NOT parse it the same way
        /// (some split on whitespace, some use POSIX shell-word rules, some hand it to a shell), so quoting cannot be
        /// relied upon. Instead every token must be made only of characters that mean the same thing in all of them;
        /// anything else is rejected, so the result is unambiguous everywhere.
        /// </summary>
        private static string BuildCommandLine(string path, IReadOnlyList<string> arguments)
        {
            EnsureSafeCommandToken(path, "ExecutablePath");

            var tokens = new List<string>(arguments.Count + 1) { path };

            for (var i = 0; i < arguments.Count; i++)
            {
                var argument = arguments[i];
                EnsureSafeCommandToken(argument, $"ExecutableArguments[{i}]");
                tokens.Add(argument);
            }

            return string.Join(' ', tokens);
        }

        private static void EnsureSafeCommandToken(string? token, string fieldName)
        {
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException($"{fieldName} must not be null or empty.");

            foreach (var c in token)
            {
                if (!IsSafeCommandChar(c))
                    throw new InvalidOperationException(
                        $"{fieldName} contains a character (U+{(int)c:X4}) that is not allowed in an executable command line. " +
                        "Whitespace, quotes and shell metacharacters are rejected because Google's client libraries " +
                        "parse the command differently; use a path/argument without them (e.g. a wrapper script).");
            }
        }

        private static bool IsSafeCommandChar(char c)
            => char.IsAsciiLetterOrDigit(c)
               || c is '_' or '-' or '.' or '/' or ':' or '@' or '=' or '+' or ','
               || (IsWindows && c == '\\');

        // ─────────────────────────────────────────────────────────────────
        // Format (only meaningful for File and Url sources)
        // ─────────────────────────────────────────────────────────────────

        private static void ApplyFormat(JsonObject source, GoogleExternalAccountOptions external)
        {
            switch (external.Format)
            {
                case GoogleExternalAccountCredentialFormat.Text:
                    // Text is the default in the Google spec: no "format" object is emitted.
                    break;

                case GoogleExternalAccountCredentialFormat.Json:
                    var fieldName = RequireText(
                        external.SubjectTokenFieldName, nameof(external.SubjectTokenFieldName),
                        "SubjectTokenFieldName is required when Format = Json.");

                    source[GoogleExternalAccountCredentialSourceFields.Format] = new JsonObject
                    {
                        [GoogleExternalAccountFormatFields.Type] = GoogleCredentialConstants.JsonFormatType,
                        [GoogleExternalAccountFormatFields.SubjectTokenFieldName] = fieldName
                    };
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported credential format: {external.Format}");
            }
        }

        private static void RejectFormat(GoogleExternalAccountOptions external, string sourceName)
        {
            if (external.Format != GoogleExternalAccountCredentialFormat.Text)
                throw new InvalidOperationException(
                    $"Format is not supported for the {sourceName} source (it applies to File and Url sources only).");
        }

        // ─────────────────────────────────────────────────────────────────
        // Validation helpers
        // ─────────────────────────────────────────────────────────────────

        private static string RequireText(string? value, string fieldName, string missingMessage)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException(missingMessage);

            if (value.Any(char.IsControl))
                throw new InvalidOperationException($"{fieldName} contains control characters.");

            return value;
        }

        private static Uri ParseHttpUrl(string? value, string fieldName, bool httpsOnly)
        {
            var expected = httpsOnly ? "HTTPS" : "HTTP(S)";

            if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsControl)
                || !Uri.TryCreate(value, UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttps && (httpsOnly || uri.Scheme != Uri.UriSchemeHttp)))
            {
                throw new InvalidOperationException($"{fieldName} must be an absolute {expected} URL.");
            }

            if (!string.IsNullOrEmpty(uri.UserInfo))
                throw new InvalidOperationException($"{fieldName} must not contain embedded credentials.");

            return uri;
        }

        private static void RejectTraversal(string path, string fieldName)
        {
            if (path.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries).Any(static p => p == ".."))
                throw new InvalidOperationException($"{fieldName} must not contain directory traversal sequences ('..').");
        }

        private static bool IsHttpTokenChar(char c)
            => char.IsAsciiLetterOrDigit(c) || HttpTokenSpecialChars.Contains(c);

        private static string Coalesce(string? value, string fallback)
            => string.IsNullOrWhiteSpace(value) ? fallback : value;
    
    }

}
