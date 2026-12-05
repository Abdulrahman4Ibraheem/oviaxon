
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed class GoogleCredentialFileReader : IGoogleCredentialFileReader
    {
        // Hard ceiling applied when MaxFileSizeBytes is not configured (a service-account key is ~2-3 KB).
        private const long DefaultMaxFileSizeBytes = 1L * 1024 * 1024;

        // Linux/FreeBSD file systems are case-sensitive; Windows/macOS defaults are not.
        private static readonly StringComparison PathComparison =
            OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

        private static readonly UTF8Encoding StrictUtf8 =
            new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

        private static readonly JsonDocumentOptions JsonOptions = new() { MaxDepth = 16 };

        private static ReadOnlySpan<byte> Utf8Bom => new byte[] { 0xEF, 0xBB, 0xBF };

        private readonly ILogger<GoogleCredentialFileReader> _logger;

        public GoogleCredentialFileReader(ILogger<GoogleCredentialFileReader> logger)
        {
            ArgumentNullException.ThrowIfNull(logger);
            _logger = logger;
        }

        public async Task<string> ReadServiceAccountFileAsync(
            string? path,
            GoogleCredentialFileSecurityOptions security,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(security);
            cancellationToken.ThrowIfCancellationRequested();

            // ── Phase 1: path-only checks (no file system access) ─────────────────────

            // 1. Required
            if (string.IsNullOrWhiteSpace(path))
                throw Reject(GoogleCredentialFileFailure.PathRequired,
                    "AuthenticationOptions:ServiceAccountOptions:FilePath is required.");

            // 2. Embedded NUL (classic path-truncation trick)
            if (path.Contains('\0'))
                throw Reject(GoogleCredentialFileFailure.InvalidPath,
                    "Credential FilePath contains an invalid character.");

            // 3. Absolute path
            if (security.RequireAbsolutePath && !System.IO.Path.IsPathFullyQualified(path))
                throw Reject(GoogleCredentialFileFailure.NotAbsolute,
                    $"Credential FilePath must be an absolute path. Got: '{path}'.");

            // 4. Directory traversal (must run on the RAW input: GetFullPath would normalize '..' away)
            if (security.RejectDirectoryTraversal && ContainsTraversal(path))
                throw Reject(GoogleCredentialFileFailure.DirectoryTraversal,
                    "Credential FilePath must not contain directory traversal sequences ('..').");

            string fullPath;
            try
            {
                fullPath = System.IO.Path.GetFullPath(path);
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                throw Reject(GoogleCredentialFileFailure.InvalidPath,
                    $"Credential FilePath is not a valid path: '{path}'.", null, ex);
            }

            // 5. Windows device paths / alternate data streams
            RejectWindowsSpecialPaths(fullPath);

            // 6. Allowed directories (case sensitivity follows the platform)
            string? trustedRoot = null;
            if (security.AllowedDirectories.Count > 0)
            {
                var directory = System.IO.Path.GetDirectoryName(fullPath) ?? string.Empty;
                trustedRoot = FindAllowedRoot(directory, security.AllowedDirectories);

                if (trustedRoot is null)
                    throw Reject(GoogleCredentialFileFailure.NotInAllowedDirectory,
                        $"Credential file directory is not in AllowedDirectories: '{directory}'.", fullPath);
            }

            // ── Phase 2: path-based pre-checks (defense in depth; the handle checks in phase 3 are authoritative) ──

            // 7. Existence / type
            if (System.IO.Directory.Exists(fullPath))
                throw Reject(GoogleCredentialFileFailure.NotRegularFile,
                    $"Credential path is a directory, not a regular file: '{fullPath}'.", fullPath);

            if (!System.IO.File.Exists(fullPath))
            {
                GoogleCredentialFactoryLog.FileNotFound(_logger, fullPath);
                throw new FileNotFoundException(
                    "Google Cloud service-account credential file not found.", fullPath);
            }

            // 8. Symlinks: the file AND every parent directory (below the trusted root, if any). Fails CLOSED.
            if (security.RejectSymlinks)
                EnsureNoSymbolicLinks(fullPath, trustedRoot);

            // 9. Read-only attribute
            if (security.RequireReadOnlyFile)
            {
                var attributes = new FileInfo(fullPath).Attributes;
                if ((attributes & FileAttributes.ReadOnly) == 0)
                    throw Reject(GoogleCredentialFileFailure.NotReadOnly,
                        $"Credential file must be marked read-only: '{fullPath}'.", fullPath);
            }

            // ── Phase 3: open ONCE, then check and read through the same handle (no TOCTOU) ──

            await using var stream = OpenForRead(fullPath);

            // 10. Regular file: FIFOs, character devices and sockets are not seekable.
            if (!stream.CanSeek)
                throw Reject(GoogleCredentialFileFailure.NotRegularFile,
                    $"Credential path is not a regular file: '{fullPath}'.", fullPath);

            // 11. Size (always bounded)
            var limit = Math.Min(security.MaxFileSizeBytes ?? DefaultMaxFileSizeBytes, Array.MaxLength);
            var length = stream.Length;

            if (length == 0)
                throw Reject(GoogleCredentialFileFailure.Empty,
                    $"Credential file is empty: '{fullPath}'.", fullPath);

            if (length > limit)
                throw Reject(GoogleCredentialFileFailure.TooLarge,
                    $"Credential file exceeds MaxFileSizeBytes ({limit} bytes). Actual: {length} bytes.", fullPath);

            // 12. Owner-only permissions, evaluated on the open handle
            if (security.RequireOwnerOnlyPermissions)
                EnforceOwnerOnlyPermissions(stream, fullPath);

            // 13. Read exactly what we measured, detect growth, decode strictly, validate
            var buffer = new byte[length];
            try
            {
                try
                {
                    await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
                }
                catch (EndOfStreamException ex)
                {
                    throw Reject(GoogleCredentialFileFailure.ChangedDuringRead,
                        $"Credential file shrank while being read: '{fullPath}'.", fullPath, ex);
                }

                var probe = new byte[1];
                if (await stream.ReadAsync(probe, cancellationToken).ConfigureAwait(false) > 0)
                    throw Reject(GoogleCredentialFileFailure.ChangedDuringRead,
                        $"Credential file grew while being read: '{fullPath}'.", fullPath);

                var content = buffer.AsMemory();
                if (content.Span.StartsWith(Utf8Bom))
                    content = content[Utf8Bom.Length..];

                string json;
                try
                {
                    json = StrictUtf8.GetString(content.Span);
                }
                catch (DecoderFallbackException ex)
                {
                    throw Reject(GoogleCredentialFileFailure.InvalidEncoding,
                        $"Credential file is not valid UTF-8: '{fullPath}'.", fullPath, ex);
                }

                if (string.IsNullOrWhiteSpace(json))
                    throw Reject(GoogleCredentialFileFailure.Empty,
                        $"Credential file is empty: '{fullPath}'.", fullPath);

                // 14. JSON + minimal service-account structure
                if (security.ValidateJsonContent)
                    ValidateServiceAccountJson(content, fullPath);

                GoogleCredentialFileReaderLog.ReadSucceeded(_logger, length);
                return json;
            }
            finally
            {
                // Best effort: wipes the raw bytes. The returned string cannot be wiped (immutable).
                CryptographicOperations.ZeroMemory(buffer);
            }
        }

        // ─────────────────────────────────────────────────────────────────
        // Path helpers
        // ─────────────────────────────────────────────────────────────────

        private static bool ContainsTraversal(string path)
        {
            var parts = path.Split(
                [System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar],
                StringSplitOptions.RemoveEmptyEntries);

            return parts.Any(static p => p == "..");
        }

        private void RejectWindowsSpecialPaths(string fullPath)
        {
            if (!OperatingSystem.IsWindows())
                return;

            if (fullPath.StartsWith(@"\\.\", StringComparison.Ordinal))
                throw Reject(GoogleCredentialFileFailure.InvalidPath,
                    "Windows device paths are not allowed.", fullPath);

            var span = fullPath.AsSpan();
            if (span.StartsWith(@"\\?\".AsSpan(), StringComparison.Ordinal))
                span = span[4..];

            // After the drive letter ("C:"), any further ':' denotes an alternate data stream.
            if (span.Length > 2 && span[2..].Contains(':'))
                throw Reject(GoogleCredentialFileFailure.InvalidPath,
                    "Alternate data streams are not allowed in the credential path.", fullPath);
        }

        /// <summary>Returns the most specific allowed root that contains <paramref name="directory"/>, or null.</summary>
        private static string? FindAllowedRoot(string directory, IEnumerable<string> allowedDirectories)
        {
            string? best = null;

            foreach (var allowed in allowedDirectories)
            {
                if (string.IsNullOrWhiteSpace(allowed))
                    continue;

                var root = System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(allowed));
                if (IsSameOrUnder(root, directory) && (best is null || root.Length > best.Length))
                    best = root;
            }

            return best;
        }

        private static bool IsSameOrUnder(string root, string candidate)
        {
            candidate = System.IO.Path.TrimEndingDirectorySeparator(candidate);

            if (candidate.Equals(root, PathComparison))
                return true;

            var prefix = System.IO.Path.EndsInDirectorySeparator(root) ? root : root + System.IO.Path.DirectorySeparatorChar;
            return candidate.StartsWith(prefix, PathComparison);
        }

        /// <summary>
        /// Walks from the file up through its parents and rejects any symbolic link.
        /// Stops at <paramref name="trustedRoot"/> (an operator-configured allowed directory) without checking it.
        /// Any inability to inspect a node is treated as a failure (fail closed).
        /// </summary>
        private void EnsureNoSymbolicLinks(string fullPath, string? trustedRoot)
        {
            FileSystemInfo node = new FileInfo(fullPath);

            while (true)
            {
                if (trustedRoot is not null
                    && System.IO.Path.TrimEndingDirectorySeparator(node.FullName).Equals(trustedRoot, PathComparison))
                {
                    return;
                }

                try
                {
                    if (node.LinkTarget is not null)
                        throw Reject(GoogleCredentialFileFailure.SymbolicLink,
                            $"Credential path must not contain symbolic links: '{node.FullName}'.", fullPath);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    throw Reject(GoogleCredentialFileFailure.CannotInspect,
                        $"Cannot verify that '{node.FullName}' is not a symbolic link.", fullPath, ex);
                }

                var parent = node is FileInfo file ? file.Directory : ((DirectoryInfo)node).Parent;
                if (parent is null)
                    return;

                node = parent;
            }
        }

        // ─────────────────────────────────────────────────────────────────
        // Open / permissions / content validation
        // ─────────────────────────────────────────────────────────────────

        private FileStream OpenForRead(string fullPath)
        {
            try
            {
                return new FileStream(fullPath, new FileStreamOptions
                {
                    Mode = FileMode.Open,
                    Access = FileAccess.Read,
                    Share = FileShare.Read,
                    Options = FileOptions.Asynchronous | FileOptions.SequentialScan
                });
            }
            catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
            {
                GoogleCredentialFactoryLog.FileNotFound(_logger, fullPath);
                throw new FileNotFoundException(
                    "Google Cloud service-account credential file not found.", fullPath, ex);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw Reject(GoogleCredentialFileFailure.CannotRead,
                    $"Cannot open credential file: '{fullPath}'.", fullPath, ex);
            }
        }

        private void EnforceOwnerOnlyPermissions(FileStream stream, string fullPath)
        {
            // Platform guard INSIDE the method — the analyzer recognizes OperatingSystem.IsXxx().
            if (!OperatingSystem.IsLinux()
                && !OperatingSystem.IsMacOS()
                && !OperatingSystem.IsFreeBSD())
            {
                // Not silent anymore: operators must know this requirement is not being enforced.
                GoogleCredentialFileReaderLog.OwnerOnlyNotEnforced(_logger, RuntimeInformation.OSDescription);
                return;
            }

            try
            {
                var mode = File.GetUnixFileMode(stream.SafeFileHandle);
                const UnixFileMode forbidden =
                    UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute |
                    UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute;

                if ((mode & forbidden) != 0)
                {
                    var octal = Convert.ToString((int)mode, 8).PadLeft(4, '0');
                    throw Reject(GoogleCredentialFileFailure.InsecurePermissions,
                        $"Credential file must have owner-only permissions (0600). Actual mode: {octal}. Path: '{fullPath}'.",
                        fullPath);
                }
            }
            catch (PlatformNotSupportedException)
            {
                GoogleCredentialFileReaderLog.OwnerOnlyNotEnforced(_logger, RuntimeInformation.OSDescription);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw Reject(GoogleCredentialFileFailure.CannotInspect,
                    $"Cannot inspect Unix file permissions for '{fullPath}'.", fullPath, ex);
            }
        }

        private void ValidateServiceAccountJson(ReadOnlyMemory<byte> utf8Json, string fullPath)
        {
            JsonDocument document;
            try
            {
                document = JsonDocument.Parse(utf8Json, JsonOptions);
            }
            catch (JsonException ex)
            {
                throw Reject(GoogleCredentialFileFailure.InvalidJson,
                    $"Credential file is not valid JSON: '{fullPath}'.", fullPath, ex);
            }

            using (document)
            {
                var root = document.RootElement;

                // ValueEquals compares without materializing strings, so the private key is not copied again.
                var valid =
                    root.ValueKind == JsonValueKind.Object
                    && root.TryGetProperty("type", out var type)
                    && type.ValueKind == JsonValueKind.String
                    && type.ValueEquals("service_account"u8)
                    && HasNonEmptyString(root, "client_email")
                    && HasNonEmptyString(root, "private_key");

                if (!valid)
                    throw Reject(GoogleCredentialFileFailure.InvalidServiceAccountContent,
                        $"Credential file is not a valid service-account key (type/client_email/private_key): '{fullPath}'.",
                        fullPath);

            }
        }

        private static bool HasNonEmptyString(JsonElement root, string name)
            => root.TryGetProperty(name, out var value)
               && value.ValueKind == JsonValueKind.String
               && !value.ValueEquals(""u8);

        // ─────────────────────────────────────────────────────────────────
        // Failure helper: logs the rejection and builds the exception
        // ─────────────────────────────────────────────────────────────────

        private GoogleCredentialFileException Reject(
            GoogleCredentialFileFailure reason,
            string message,
            string? path = null,
            Exception? inner = null)
        {
            GoogleCredentialFileReaderLog.Rejected(_logger, reason, path ?? "(n/a)");
            return new GoogleCredentialFileException(reason, message, inner);
        }

    }

}
