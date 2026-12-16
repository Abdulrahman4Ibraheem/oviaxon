
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// Provider-agnostic metadata describing a cloud-managed TLS/SSL certificate.
    /// Fully immutable, structurally comparable, and safe to share across
    /// infrastructure adapters (Google Cloud, Azure Key Vault, AWS ACM, …).
    /// </summary>
    /// <remarks>
    /// Instances can only be created through the public constructor, which
    /// enforces all invariants and normalizes the tag collection into an
    /// <see cref="ImmutableDictionary{TKey, TValue}"/>. This guarantees that
    /// the compiler-generated <c>Equals</c>/<c>GetHashCode</c> behave
    /// structurally (not by reference) and that consumers cannot mutate state.
    /// </remarks>
    [DebuggerDisplay(
        "CertificateProperties { IsEnabled = {IsEnabled}, ExpiresOn = {ExpiresOn}, Tags = {Tags.Count} }")]
    internal sealed record CertificateProperties
    {
        /// <summary>Maximum number of tags allowed on a certificate resource.</summary>
        public const int MaxTagCount = 50;

        /// <summary>Maximum length (in characters) of a tag key.</summary>
        public const int MaxTagKeyLength = 128;

        /// <summary>Maximum length (in characters) of a tag value.</summary>
        public const int MaxTagValueLength = 256;

        /// <summary>
        /// Initializes a validated, immutable <see cref="CertificateProperties"/>.
        /// </summary>
        /// <param name="isEnabled">
        /// Whether the certificate is currently enabled for TLS termination.
        /// A disabled certificate MUST NOT be trusted by downstream consumers.
        /// </param>
        /// <param name="expiresOn">
        /// Absolute expiration (<c>NotAfter</c>) of the certificate.
        /// UTC is strongly recommended. <c>null</c> means the provider reports
        /// no expiration (strongly discouraged for production workloads).
        /// </param>
        /// <param name="tags">
        /// User-defined tags attached to the resource.
        /// <c>null</c> is normalized to an empty dictionary.
        /// Keys must be non-null/non-whitespace and ≤ <see cref="MaxTagKeyLength"/> characters.
        /// Values must be ≤ <see cref="MaxTagValueLength"/> characters.
        /// Comparison is <see cref="StringComparer.Ordinal"/> (case-sensitive).
        /// </param>
        /// <exception cref="ArgumentException">
        /// Thrown when any tag constraint is violated.
        /// </exception>
        public CertificateProperties(
            bool isEnabled,
            DateTimeOffset? expiresOn,
            IReadOnlyDictionary<string, string>? tags = null)
        {
            IsEnabled = isEnabled;
            ExpiresOn = expiresOn;
            Tags = NormalizeTags(tags);
        }

        /// <summary>Gets whether the certificate is enabled for use.</summary>
        public bool IsEnabled { get; }

        /// <summary>
        /// Gets the absolute expiration (<c>NotAfter</c>) of the certificate,
        /// or <c>null</c> if the provider reports no expiration.
        /// </summary>
        public DateTimeOffset? ExpiresOn { get; }

        /// <summary>
        /// Gets the immutable, ordinal-compared tag dictionary associated
        /// with the certificate. Never <c>null</c>.
        /// </summary>
        public IReadOnlyDictionary<string, string> Tags { get; }

        /// <summary>
        /// Gets a value indicating whether the certificate has expired
        /// as of the supplied instant.
        /// </summary>
        /// <param name="asOf">Reference timestamp (UTC recommended).</param>
        /// <returns>
        /// <c>true</c> when <see cref="ExpiresOn"/> has a value and is less than
        /// or equal to <paramref name="asOf"/>; otherwise <c>false</c>.
        /// </returns>
        public bool IsExpired(DateTimeOffset asOf) =>
            ExpiresOn.HasValue && ExpiresOn.Value <= asOf;

        /// <summary>
        /// Gets a value indicating whether the certificate is both enabled
        /// and not yet expired as of the supplied instant.
        /// </summary>
        /// <param name="asOf">Reference timestamp (UTC recommended).</param>
        public bool IsActiveAt(DateTimeOffset asOf) =>
            IsEnabled && !IsExpired(asOf);

        /// <summary>
        /// Deconstructs the record into its components for pattern matching.
        /// </summary>
        public void Deconstruct(
            out bool isEnabled,
            out DateTimeOffset? expiresOn,
            out IReadOnlyDictionary<string, string> tags)
        {
            isEnabled = IsEnabled;
            expiresOn = ExpiresOn;
            tags = Tags;
        }

        private static ImmutableDictionary<string, string> NormalizeTags(
            IReadOnlyDictionary<string, string>? tags)
        {
            if (tags is null || tags.Count == 0)
                return ImmutableDictionary<string, string>.Empty;

            if (tags.Count > MaxTagCount)
                throw new ArgumentException(
                    $"A certificate may have at most {MaxTagCount} tags.",
                    nameof(tags));

            var builder = ImmutableDictionary.CreateBuilder<string, string>(
                StringComparer.Ordinal);

            foreach (var (key, value) in tags)
            {
                if (string.IsNullOrWhiteSpace(key))
                    throw new ArgumentException(
                        "Tag keys must not be null, empty, or whitespace.",
                        nameof(tags));

                if (key.Length > MaxTagKeyLength)
                    throw new ArgumentException(
                        $"Tag key '{key}' exceeds {MaxTagKeyLength} characters.",
                        nameof(tags));

                var safeValue = value ?? string.Empty;
                if (safeValue.Length > MaxTagValueLength)
                    throw new ArgumentException(
                        $"Tag value for key '{key}' exceeds {MaxTagValueLength} characters.",
                        nameof(tags));

                builder.Add(key, safeValue);
            }

            return builder.ToImmutable();
        }
    }

}