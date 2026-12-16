
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class SecretCertificateExtensions
    {
        public static async Task<X509Certificate2> GetPkcs12CertificateAsync(
            this ISecretValueLeaseReader reader, SecretId id, string? password = null,
            X509KeyStorageFlags flags = X509KeyStorageFlags.EphemeralKeySet,
            SecretVersionSelector? selector = null, CancellationToken cancellationToken = default)
        {
            using var lease = await reader.GetSecretValueLeaseAsync(id, selector, cancellationToken).ConfigureAwait(false);
            if (lease.Length == 0) throw new CryptographicException("The secret is empty.");
            return X509CertificateLoader.LoadPkcs12(lease.Span, password, flags);
        }

        public static async Task<X509Certificate2> GetPemCertificateAsync(
            this ISecretValueLeaseReader reader, SecretId id, string? keyPassword = null,
            SecretVersionSelector? selector = null, CancellationToken cancellationToken = default)
        {
            using var lease = await reader.GetSecretValueLeaseAsync(id, selector, cancellationToken).ConfigureAwait(false);
            var chars = ArrayPool<char>.Shared.Rent(Encoding.UTF8.GetMaxCharCount(lease.Length));
            try
            {
                var count = Encoding.UTF8.GetChars(lease.Span, chars);
                var pem = chars.AsSpan(0, count);

                if (!PemHasLabel(pem, "ENCRYPTED PRIVATE KEY") && !PemHasPrivateKey(pem))
                    return X509Certificate2.CreateFromPem(pem);

                return PemHasLabel(pem, "ENCRYPTED PRIVATE KEY")
                    ? X509Certificate2.CreateFromEncryptedPem(pem, pem,
                          keyPassword ?? throw new CryptographicException("An encrypted PEM private key requires a password."))
                    : X509Certificate2.CreateFromPem(pem, pem);
            }
            finally
            {
                Array.Clear(chars, 0, chars.Length);
                ArrayPool<char>.Shared.Return(chars);
            }
        }

        private static bool PemHasLabel(ReadOnlySpan<char> pem, string label)
        {
            var rest = pem;
            while (PemEncoding.TryFind(rest, out var fields))
            {
                if (rest[fields.Label].SequenceEqual(label))
                    return true;
                rest = rest[fields.Location.End..];
            }
            return false;
        }

        private static bool PemHasPrivateKey(ReadOnlySpan<char> pem) =>
            PemHasLabel(pem, "PRIVATE KEY") || PemHasLabel(pem, "RSA PRIVATE KEY") || PemHasLabel(pem, "EC PRIVATE KEY");
    }
}
