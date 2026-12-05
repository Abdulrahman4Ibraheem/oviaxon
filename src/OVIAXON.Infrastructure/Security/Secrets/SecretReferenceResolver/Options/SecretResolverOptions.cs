namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// Enterprise secret-resolution policy.
    /// </summary>
    public sealed class SecretResolverOptions
    {
        /// <summary>Enables in-memory caching of resolved secret values.</summary>
        public bool EnableCache { get; init; } = true;

        /// <summary>
        /// How long a resolved secret remains cached when the provider does not
        /// provide a more specific expiration policy.
        /// </summary>
        public TimeSpan CacheDuration { get; init; } = TimeSpan.FromMinutes(2);

        /// <summary>
        /// Optional absolute cache lifetime. Zero disables the absolute cap.
        /// </summary>
        public TimeSpan AbsoluteCacheDuration { get; init; } = TimeSpan.FromMinutes(5);

        /// <summary>Maximum number of cached secret entries.</summary>
        public int SizeLimit { get; init; } = 256;

        /// <summary>
        /// Prevents a caller from resolving references longer than this length.
        /// </summary>
        public int MaxReferenceLength { get; init; } = 4096;

        /// <summary>
        /// Prevents a provider from returning an oversized secret.
        /// </summary>
        public int MaxSecretLength { get; init; } = 1_048_576;

        /// <summary>Allow environment-variable references.</summary>
        public bool AllowEnvironmentReferences { get; init; } = true;

        /// <summary>Allow file references. Disabled by default for production.</summary>
        public bool AllowFileReferences { get; init; }

        /// <summary>
        /// Absolute directories that file references may target. Empty means no
        /// directory is approved.
        /// </summary>
        public IReadOnlyList<string> ApprovedFileDirectories { get; init; }
            = Array.Empty<string>();

        /// <summary>
        /// Rejects relative file paths to reduce path traversal and ambiguity.
        /// </summary>
        public bool RequireAbsoluteFilePath { get; init; } = true;

        /// <summary>
        /// When true, file references must point to a regular file.
        /// </summary>
        public bool RequireRegularFile { get; init; } = true;

        /// <summary>
        /// Trims the resolved secret before returning it.
        /// Disable only when whitespace is semantically part of the secret.
        /// </summary>
        public bool TrimTrailingNewlines { get; init; } = false;

        /// <summary>Logs provider/reference metadata, never secret values.</summary>
        public bool EnableMetadataLogging { get; init; } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void Validate()
        {
            if (EnableCache)
            {
                if (AbsoluteCacheDuration <= TimeSpan.Zero)
                    throw new InvalidOperationException("AbsoluteCacheDuration must be positive when caching is enabled.");
                if (CacheDuration <= TimeSpan.Zero || CacheDuration > AbsoluteCacheDuration)
                    throw new InvalidOperationException("CacheDuration must be positive and not exceed AbsoluteCacheDuration.");
            }

            if (SizeLimit <= 0)
                throw new InvalidOperationException("PasswordSecretReference cache size limit must be greater than zero.");

            if (MaxReferenceLength <= 0)
                throw new InvalidOperationException("Maximum reference length must be greater than zero.");

            if (MaxSecretLength <= 0)
                throw new InvalidOperationException("Maximum secret length must be greater than zero.");

            foreach (var directory in ApprovedFileDirectories)
            {
                if (string.IsNullOrWhiteSpace(directory))
                    throw new InvalidOperationException("Approved file directories cannot contain empty entries.");

                if (!Path.IsPathFullyQualified(directory))
                    throw new InvalidOperationException($"Approved file directory '{directory}' must be absolute.");
            }

        }

    }

}
