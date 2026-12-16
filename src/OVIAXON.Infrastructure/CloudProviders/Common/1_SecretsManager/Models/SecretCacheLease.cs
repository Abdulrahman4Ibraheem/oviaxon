
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// A borrowed view of a cached secret. Dispose exactly once (copying the struct and disposing
    /// both copies over-releases). Do not store the span past disposal.
    /// </summary>
    public readonly struct SecretCacheLease : IDisposable
    {
        private readonly ISecretLeaseOwner? _owner;

        /// <summary>
        /// Initializes a new instance of the <see cref="SecretCacheLease"/> struct.
        /// </summary>
        /// <param name="owner">The owner of the secret lease.</param>
        public SecretCacheLease(ISecretLeaseOwner owner)
        {
            ArgumentNullException.ThrowIfNull(owner);
            _owner = owner;
        }

        /// <summary>
        /// Gets the span of the cached secret.
        /// </summary>
        public ReadOnlySpan<byte> Span => _owner is null ? default : _owner.Span;

        /// <summary>
        /// Gets a value indicating whether the cached secret is empty.
        /// </summary>
        public bool IsEmpty => _owner is null || _owner.Span.IsEmpty;

        /// <summary>
        /// disposes the cached secret lease, releasing the underlying resources.
        /// </summary>
        public void Dispose() => _owner?.Release();

    }
}
