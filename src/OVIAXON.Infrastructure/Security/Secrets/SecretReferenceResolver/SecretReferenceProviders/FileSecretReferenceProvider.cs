
using Microsoft.Win32.SafeHandles;

namespace OVIAXON.Infrastructure.Security.Secrets
{
    /// <summary>
    /// Reads secrets from files, restricted to an allow-list of approved directories.
    ///
    /// Defence in depth:
    ///  1. Syntactic validation of the reference (NUL/control chars, UNC, ADS).
    ///  2. Pre-open canonicalisation (component-wise symlink resolution) so that
    ///     obviously foreign paths are rejected before any open() is attempted.
    ///  3. The file is opened, and the *authoritative* path is then read from the
    ///     open handle (Windows: GetFinalPathNameByHandle, Linux: /proc/self/fd).
    ///     Containment is verified against that path, which closes the
    ///     check-then-open (TOCTOU) window.
    ///  4. The handle must be a regular disk file (Windows: GetFileType, Linux: statx).
    ///  5. Reading is hard-bounded; the pooled buffer holding the secret is zeroed.
    ///
    /// Supported platforms: Linux and Windows.
    /// </summary>
    internal sealed class FileSecretReferenceProvider : ISecretReferenceProvider
    {
        private const int MaxSymlinkFollows = 40;
        private const int MaxUtf8BytesPerChar = 4;
        private const string LinuxDeletedSuffix = " (deleted)";

        private static readonly char[] PathSeparators =
            Path.DirectorySeparatorChar == Path.AltDirectorySeparatorChar
                ? new[] { Path.DirectorySeparatorChar }
                : new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };

        private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

        private readonly SecretResolverOptions _options;
        private readonly ILogger<FileSecretReferenceProvider> _logger;
        private readonly string[] _approvedDirectories;   // real paths, trailing separator
        private readonly StringComparison _pathComparison;

        public FileSecretReferenceProvider(
            IOptions<SecretResolverOptions> options,
            ILogger<FileSecretReferenceProvider> logger)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(logger);

            if (!OperatingSystem.IsLinux() && !OperatingSystem.IsWindows() && !OperatingSystem.IsMacOS())
                throw new PlatformNotSupportedException(
                    "FileSecretReferenceProvider is supported on Linux, Windows, and macOS only.");

            if (OperatingSystem.IsLinux()) 
                LinuxHandleInfo.EnsureAvailable();
            else if (OperatingSystem.IsMacOS())
                MacHandleInfo.EnsureAvailable();

            _options = options.Value;
            _logger = logger;
            _pathComparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            var approved = new List<string>();

            foreach (var directory in _options.ApprovedFileDirectories ?? [])
            {
                if (string.IsNullOrWhiteSpace(directory))
                    continue;

                if (!Path.IsPathFullyQualified(directory))
                    throw new InvalidOperationException(
                        $"Approved secret directory '{SecretLogSanitizer.Sanitize(directory, 256)}' must be an absolute path.");

                string real;
                try
                {
                    real = ResolveRealPath(directory);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        $"Approved secret directory '{SecretLogSanitizer.Sanitize(directory, 256)}' could not be resolved.", ex);
                }

                if (!System.IO.Directory.Exists(real))
                    throw new InvalidOperationException(
                        $"Approved secret directory '{SecretLogSanitizer.Sanitize(directory, 256)}' does not exist.");

                var normalized = NormalizeDirectoryPath(real);
                var root = NormalizeDirectoryPath(Path.GetPathRoot(normalized)!);

                if (string.Equals(normalized, root, _pathComparison))
                    throw new InvalidOperationException(
                        "The filesystem root cannot be an approved secret directory.");

                if (!OperatingSystem.IsWindows() &&
                    (File.GetUnixFileMode(real) & UnixFileMode.OtherWrite) != 0)
                {
                    _logger.LogWarning(
                        "Approved secret directory {Directory} is world-writable; this weakens the file secret provider.",
                        SecretLogSanitizer.Sanitize(real, 256));
                }

                if (!approved.Contains(normalized, StringComparer.FromComparison(_pathComparison)))
                    approved.Add(normalized);
            }

            _approvedDirectories = approved.ToArray();
        }

        public string Scheme => SecretReferenceSchemes.File;

        public async ValueTask<string?> ResolveAsync(
            SecretReference reference,
            CancellationToken cancellationToken = default)
        {

            cancellationToken.ThrowIfCancellationRequested();

            if (_approvedDirectories.Length == 0)
                throw new SecretResolutionException(
                    "File secret references are enabled, but no approved file directories are configured.");

            var path = ValidateReferencePath(reference.Resource);

            // Stage 2: canonical pre-check (cheap early rejection, never authoritative).
            string candidate;
            try
            {
                candidate = ResolveRealPath(path);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Failed to canonicalise secret file path for {FileName}.",
                    SecretLogSanitizer.FileName(path));
                throw new SecretResolutionException("Unable to resolve the secret file path.", ex);
            }

            if (!IsWithinApprovedDirectory(candidate))
            {
                RejectOutsideApproved(candidate);
            }

            var fileName = SecretLogSanitizer.FileName(candidate);

            try
            {
                // Stage 3: open the canonical path (no symlinks left to follow, which
                // minimises the race), then trust only what the OS reports for the handle.
                await using var stream = new FileStream(
                    candidate,
                    new FileStreamOptions
                    {
                        Mode = FileMode.Open,
                        Access = FileAccess.Read,
                        Share = FileShare.Read | FileShare.Delete,
                        BufferSize = 0,
                        Options = FileOptions.Asynchronous | FileOptions.SequentialScan,
                    });

                var handle = stream.SafeFileHandle;

                var realPath = GetFinalPath(handle);
                if (!IsWithinApprovedDirectory(realPath))
                    RejectOutsideApproved(realPath);

                // Stage 4: only regular files.
                if (_options.RequireRegularFile && !IsRegularFile(handle))
                    throw new SecretResolutionException("The secret file reference must point to a regular file.");

                // Stage 5: hard-bounded read.
                var maxBytes = checked(_options.MaxSecretLength * MaxUtf8BytesPerChar + 1);

                if (stream.CanSeek && stream.Length >= maxBytes)
                    throw new SecretResolutionException("Secret file exceeds the configured maximum size.");

                var buffer = ArrayPool<byte>.Shared.Rent(maxBytes);
                var total = 0;

                try
                {
                    int read;
                    while (total < maxBytes &&
                           (read = await stream.ReadAsync(
                               buffer.AsMemory(total, maxBytes - total),
                               cancellationToken).ConfigureAwait(false)) > 0)
                    {
                        total += read;
                    }

                    if (total >= maxBytes)
                        throw new SecretResolutionException("Secret file exceeds the configured maximum size.");

                    // Skip a UTF-8 BOM if present.
                    var offset = total >= 3 && buffer[0] == 0xEF && buffer[1] == 0xBB && buffer[2] == 0xBF ? 3 : 0;
                    var content = StrictUtf8.GetString(buffer, offset, total - offset);

                    if (content.Length > _options.MaxSecretLength)
                        throw new SecretResolutionException("Secret file exceeds the configured maximum size.");

                    // Only strip trailing newlines (Kubernetes/Docker secret files end with "\n");
                    // never trim spaces, which may be part of the secret.
                    if (_options.TrimTrailingNewlines)
                        content = content.TrimEnd('\r', '\n');

                    return content;
                }
                finally
                {
                    CryptographicOperations.ZeroMemory(buffer.AsSpan());
                    ArrayPool<byte>.Shared.Return(buffer);
                }
            }
            catch (FileNotFoundException ex)
            {
                _logger.LogWarning("Secret file not found: {FileName}", fileName);
                throw new SecretResolutionException("Secret file not found.", ex);
            }
            catch (DirectoryNotFoundException ex)
            {
                _logger.LogWarning("Secret file directory not found for: {FileName}", fileName);
                throw new SecretResolutionException("Secret file not found.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Access denied to secret file: {FileName}", fileName);
                throw new SecretResolutionException("Access denied to secret file.", ex);
            }
            catch (DecoderFallbackException ex)
            {
                _logger.LogError("Secret file {FileName} is not valid UTF-8.", fileName);
                throw new SecretResolutionException("Secret file is not valid UTF-8.", ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException and not SecretResolutionException)
            {
                _logger.LogError(ex, "Unexpected error reading secret file: {FileName}", fileName);
                throw new SecretResolutionException("Failed to read secret file.", ex);
            }
        }

        // ───────────────────────── validation ─────────────────────────

        private string ValidateReferencePath(string? resource)
        {
            var path = resource?.Trim();

            if (string.IsNullOrWhiteSpace(path))
                throw new SecretReferenceFormatException("File secret reference cannot be empty.");

            foreach (var c in path)
            {
                if (char.IsControl(c))
                    throw new SecretReferenceFormatException("Invalid file path.");
            }

            if (OperatingSystem.IsWindows())
            {
                // UNC, \\?\ and \\.\ device paths (UNC access can leak NTLM credentials).
                if (path.StartsWith(@"\\", StringComparison.Ordinal) ||
                    path.StartsWith("//", StringComparison.Ordinal))
                    throw new SecretReferenceFormatException("UNC and device paths are not allowed.");

                // Only a drive-letter colon is allowed (blocks NTFS alternate data streams).
                var firstColon = path.IndexOf(':');
                if (firstColon >= 0 && (firstColon != 1 || !char.IsAsciiLetter(path[0]) || path.IndexOf(':', 2) >= 0))
                    throw new SecretReferenceFormatException("Invalid file path.");
            }

            if (_options.RequireAbsoluteFilePath && !Path.IsPathFullyQualified(path))
                throw new SecretReferenceFormatException("File secret references must use absolute paths.");

            try
            {
                return Path.GetFullPath(path);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                _logger.LogWarning(ex, "Invalid file path format provided.");
                throw new SecretReferenceFormatException("Invalid file path.");
            }

        }

        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
        private void RejectOutsideApproved(string path)
        {
            _logger.LogError(
                "Security block: attempted read of secret file {FileName} outside the approved directories.",
                SecretLogSanitizer.FileName(path));

            throw new SecretResolutionException(
                "The requested secret file is outside the approved secret-file directories.");
        }

        // ───────────────────────── path handling ─────────────────────────

        private static string NormalizeDirectoryPath(string path)
        {
            var full = Path.GetFullPath(path);
            return Path.TrimEndingDirectorySeparator(full) + Path.DirectorySeparatorChar;
        }

        private bool IsWithinApprovedDirectory(string candidate)
        {
            if (!Path.IsPathFullyQualified(candidate))
                return false;

            // Windows: UNC results must never match an approved local directory.
            if (OperatingSystem.IsWindows() && candidate.StartsWith(@"\\", StringComparison.Ordinal))
                return false;

            // Trailing separator so "/approved" never matches "/approved-evil".
            var withSeparator = Path.TrimEndingDirectorySeparator(candidate) + Path.DirectorySeparatorChar;

            foreach (var directory in _approvedDirectories)
            {
                if (withSeparator.Length > directory.Length &&
                    withSeparator.StartsWith(directory, _pathComparison))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// POSIX-style realpath: resolves every symbolic link / junction in every path
        /// component (including components produced by link targets), with a bounded
        /// number of follows. A non-existent tail is tolerated (the later open reports it).
        /// </summary>
        private static string ResolveRealPath(string path)
        {
            var full = Path.GetFullPath(path);
            var root = Path.GetPathRoot(full)!;
            var resolved = root;
            var pending = new Stack<string>();
            PushComponents(pending, full[root.Length..]);

            var follows = 0;

            while (pending.Count > 0)
            {
                var part = pending.Pop();

                if (part == ".")
                    continue;

                if (part == "..")
                {
                    var parent = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(resolved));
                    resolved = string.IsNullOrEmpty(parent) ? root : parent;
                    continue;
                }

                var next = Path.Combine(resolved, part);
                var target = new FileInfo(next).LinkTarget;

                if (target is null)
                {
                    resolved = next;
                    continue;
                }

                if (++follows > MaxSymlinkFollows)
                    throw new IOException("Too many levels of symbolic links.");

                target = StripNtPrefix(target);

                if (Path.IsPathRooted(target))
                {
                    root = Path.GetPathRoot(target)!;
                    resolved = root;
                    PushComponents(pending, target[root.Length..]);
                }
                else
                {
                    // Relative link targets are relative to the directory containing the link.
                    PushComponents(pending, target);
                }
            }

            return resolved;
        }

        private static void PushComponents(Stack<string> stack, string path)
        {
            var parts = path.Split(PathSeparators, StringSplitOptions.RemoveEmptyEntries);
            for (var i = parts.Length - 1; i >= 0; i--)
                stack.Push(parts[i]);
        }

        private static string StripNtPrefix(string target)
        {
            if (!OperatingSystem.IsWindows())
                return target;

            if (target.StartsWith(@"\??\", StringComparison.Ordinal))
                return target[4..];

            if (target.StartsWith(@"\\?\", StringComparison.Ordinal) &&
                !target.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase))
                return target[4..];

            return target;
        }

        // ───────────────────────── handle inspection ─────────────────────────

        private static string GetFinalPath(SafeFileHandle handle)
        {
            if (OperatingSystem.IsWindows())
                return WindowsHandlePath.GetFinalPath(handle);
            if (OperatingSystem.IsLinux())
            {
                var path = LinuxHandleInfo.GetFinalPath(handle);

                // The file was unlinked after being opened: do not trust it.
                if (path.EndsWith(LinuxDeletedSuffix, StringComparison.Ordinal))
                    throw new IOException("The secret file was removed while being opened.");

                return path;
            }
            if (OperatingSystem.IsMacOS())
                return MacHandleInfo.GetFinalPath(handle);
            
            throw new PlatformNotSupportedException();
        }

        private static bool IsRegularFile(SafeFileHandle handle)
        {
            if (OperatingSystem.IsWindows())
                return WindowsHandlePath.IsDiskFile(handle);

            if (OperatingSystem.IsLinux())
                return LinuxHandleInfo.IsRegularFile(handle);

            if (OperatingSystem.IsMacOS())
                return MacHandleInfo.IsRegularFile(handle);

            throw new PlatformNotSupportedException();
        }

    }

}

