
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public readonly record struct SecretVersionReference
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="versionId"></param>
        /// <exception cref="ArgumentException"></exception>
        public SecretVersionReference(SecretId secretId, string versionId)
        {
            if (secretId.IsDefault)
                throw new ArgumentException("Secret id must not be default.", nameof(secretId));

            // ✅ إزالة ThrowIfNullOrWhiteSpace لأننا سنفحص الطول والمحارف يدوياً (أسرع)
            if (string.IsNullOrWhiteSpace(versionId))
                throw new ArgumentException("Version id must not be null or empty.", nameof(versionId));

            var span = versionId.AsSpan();

            if (span.Length > 128 || !span.IsNotEmptyAndSafe())
                throw new ArgumentException("Invalid version id (too long or contains control characters).", nameof(versionId));

            SecretId = secretId;
            VersionId = versionId;
        }

        /// <summary>
        /// 
        /// </summary>
        public SecretId SecretId { get; }

        /// <summary>
        /// 
        /// </summary>
        public string VersionId { get; }
    }
}
