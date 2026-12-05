
using OVIAXON.Infrastructure.CloudProviders.Google._3_CertificatesManager;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal static class CertificateMaterialParser
    {
        public static CertificateMaterial Parse(ReadOnlySpan<byte> bytes, string? password)
        {
            if (bytes.IndexOf("-----BEGIN "u8) >= 0)
                return ParsePem(Encoding.UTF8.GetString(bytes), password);

            X509Certificate2Collection collection = X509CertificateLoader.LoadPkcs12Collection(bytes, password, X509KeyStorageFlags.EphemeralKeySet);
            if (collection.Count == 0) throw new CryptographicException("PKCS#12 contains no certificates.");
            X509Certificate2? leaf = collection.Cast<X509Certificate2>().FirstOrDefault(c => c.HasPrivateKey);
            if (leaf is null) throw new CryptographicException("PKCS#12 contains no certificate with a private key.");
            StringBuilder chain = new();
            chain.AppendLine(leaf.ExportCertificatePem());
            foreach (X509Certificate2 certificate in collection)
                if (!ReferenceEquals(certificate, leaf)) chain.AppendLine(certificate.ExportCertificatePem());
            return new CertificateMaterial(chain.ToString(), leaf.ExportPkcs8PrivateKeyPem());
        }

        private static CertificateMaterial ParsePem(string pem, string? password)
        {
            string certificatePem = GooglePem.Extract(pem, "CERTIFICATE")
                ?? throw new CryptographicException("PEM contains no CERTIFICATE block.");
            X509Certificate2Collection certificates = new();
            certificates.ImportFromPem(pem);
            if (certificates.Count == 0) throw new CryptographicException("PEM contains no certificates.");

            string? encrypted = GooglePem.Extract(pem, "ENCRYPTED PRIVATE KEY");
            string? key = GooglePem.Extract(pem, "PRIVATE KEY", "RSA PRIVATE KEY", "EC PRIVATE KEY");
            string privateKeyPem;
            if (encrypted is not null)
            {
                if (password is null) throw new CryptographicException("Encrypted PEM private key requires a password.");
                using X509Certificate2 loaded = X509Certificate2.CreateFromEncryptedPem(certificatePem, password, encrypted);
                privateKeyPem = loaded.ExportPkcs8PrivateKeyPem();
            }
            else
            {
                if (key is null) 
                    throw new CryptographicException("PEM contains no private key.");
                using X509Certificate2 loaded = X509Certificate2.CreateFromPem(certificatePem, key);
                privateKeyPem = loaded.ExportPkcs8PrivateKeyPem();
            }

            StringBuilder chain = new();
            foreach (X509Certificate2 certificate in certificates) chain.AppendLine(certificate.ExportCertificatePem());
            return new CertificateMaterial(chain.ToString(), privateKeyPem);
        }

        public static void ValidateUnencryptedPrivateKey(string pem)
        {
            if (string.IsNullOrWhiteSpace(pem)) throw new ArgumentException("Private key PEM cannot be empty.", nameof(pem));
            if (GooglePem.Extract(pem, "ENCRYPTED PRIVATE KEY") is not null)
                throw new CryptographicException("Certificate Manager self-managed private keys must be unencrypted PEM.");
        }
    }


}
