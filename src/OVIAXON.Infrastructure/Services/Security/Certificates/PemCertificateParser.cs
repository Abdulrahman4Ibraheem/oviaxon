
namespace OVIAXON.Infrastructure.Services.Security.Certificates
{
    public static class PemCertificateLoader
    {
        public static X509Certificate2Collection LoadWithPrivateKeys(this X509Certificate2Collection collection,
            string pemString)
        {
            ArgumentException.ThrowIfNullOrEmpty(pemString);

            var certificates = new List<X509Certificate2>();
            var privateKeys = new List<AsymmetricAlgorithm>();

            ReadOnlySpan<char> remaining = pemString.AsSpan();

            // ============================================================
            // 1. Enumerate all PEM blocks exactly once.
            // ============================================================

            while (PemEncoding.TryFind(remaining, out PemFields fields))
            {

                ReadOnlySpan<char> block = remaining[fields.Location];
                ReadOnlySpan<char> label = remaining[fields.Label];

                if (label.SequenceEqual("CERTIFICATE"))
                {
                    certificates.Add(
                        X509Certificate2.CreateFromPem(block));
                }
                else if (label.SequenceEqual("PRIVATE KEY") ||
                         label.SequenceEqual("RSA PRIVATE KEY") ||
                         label.SequenceEqual("EC PRIVATE KEY"))
                {
                    privateKeys.Add(
                        ImportPrivateKey(block, label));
                }

                (_, int length) = fields.Location.GetOffsetAndLength(remaining.Length);
                remaining = remaining[length..];
            }

            if (certificates.Count == 0)
                throw new CryptographicException(
                    "The PEM input does not contain any certificates.");

            if (privateKeys.Count == 0)
            {
                // CertificatesManagerOptions without private keys are still valid.
                var result = new X509Certificate2Collection();

                foreach (var certificate in certificates)
                    result.Add(certificate);

                return result;
            }

            // ============================================================
            // 2. Index private keys by their public-key fingerprint.
            // ============================================================

            var keyMap =
                new Dictionary<PublicKeyFingerprint, AsymmetricAlgorithm>(
                    privateKeys.Count);

            foreach (var privateKey in privateKeys)
            {
                PublicKeyFingerprint fingerprint =
                    CalculateFingerprint(privateKey);

                if (!keyMap.TryAdd(fingerprint, privateKey))
                {
                    privateKey.Dispose();

                    throw new CryptographicException(
                        "Multiple private keys contain the same public key.");
                }
            }

            // ============================================================
            // 3. Match certificates to private keys cryptographically.
            // ============================================================

            var resultCollection =
                new X509Certificate2Collection();

            try
            {
                foreach (var certificate in certificates)
                {
                    PublicKeyFingerprint fingerprint =
                        CalculateFingerprint(certificate);

                    if (!keyMap.TryGetValue(fingerprint, out var privateKey))
                    {
                        // Certificate does not have a corresponding
                        // private key in the PEM input.
                        resultCollection.Add(certificate);
                        continue;
                    }

                    X509Certificate2 certificateWithKey =
                        AttachPrivateKey(
                            certificate,
                            privateKey);

                    resultCollection.Add(certificateWithKey);
                }

                return resultCollection;
            }
            catch
            {
                foreach (var certificate in resultCollection)
                {
                    certificate.Dispose();
                }
                throw;
            }
            finally
            {
                // The keys are no longer needed after CopyWithPrivateKey().
                foreach (var privateKey in privateKeys)
                    privateKey.Dispose();
            }
        }


        // ====================================================================
        // Private-key import
        // ====================================================================

        private static AsymmetricAlgorithm ImportPrivateKey(
            ReadOnlySpan<char> pem,
            ReadOnlySpan<char> label)
        {
            if (label.SequenceEqual("RSA PRIVATE KEY"))
            {
                var rsa = RSA.Create();

                try
                {
                    rsa.ImportFromPem(pem);
                    return rsa;
                }
                catch
                {
                    rsa.Dispose();
                    throw;
                }
            }

            if (label.SequenceEqual("EC PRIVATE KEY"))
            {
                var ecdsa = ECDsa.Create();

                try
                {
                    ecdsa.ImportFromPem(pem);
                    return ecdsa;
                }
                catch
                {
                    ecdsa.Dispose();
                    throw;
                }
            }

            // PRIVATE KEY = PKCS#8.
            //
            // PKCS#8 does not reveal its algorithm in the PEM label,
            // therefore try the supported algorithms.

            Exception? lastException = null;

            {
                var rsa = RSA.Create();

                try
                {
                    rsa.ImportFromPem(pem);
                    return rsa;
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    rsa.Dispose();
                }
            }

            {
                var ecdsa = ECDsa.Create();

                try
                {
                    ecdsa.ImportFromPem(pem);
                    return ecdsa;
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    ecdsa.Dispose();
                }
            }

            {
                var dsa = DSA.Create();

                try
                {
                    dsa.ImportFromPem(pem);
                    return dsa;
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    dsa.Dispose();
                }
            }

            throw new CryptographicException(
                "The PEM private key is not a supported RSA, ECDSA, or DSA private key.",
                lastException);
        }


        // ====================================================================
        // Fingerprint
        // ====================================================================

        private static PublicKeyFingerprint CalculateFingerprint(
            X509Certificate2 certificate)
        {
            byte[] subjectPublicKeyInfo =
                certificate.PublicKey.ExportSubjectPublicKeyInfo();

            return PublicKeyFingerprint.Create(subjectPublicKeyInfo);
        }


        private static PublicKeyFingerprint CalculateFingerprint(
            AsymmetricAlgorithm privateKey)
        {
            byte[] subjectPublicKeyInfo =
                privateKey.ExportSubjectPublicKeyInfo();

            return PublicKeyFingerprint.Create(subjectPublicKeyInfo);
        }


        // ====================================================================
        // Attach key
        // ====================================================================

        private static X509Certificate2 AttachPrivateKey(
            X509Certificate2 certificate,
            AsymmetricAlgorithm privateKey)
        {
            if (privateKey is RSA rsa)
            {
                return certificate.CopyWithPrivateKey(rsa);
            }

            if (privateKey is ECDsa ecdsa)
            {
                return certificate.CopyWithPrivateKey(ecdsa);
            }

            if (privateKey is DSA dsa)
            {
                return certificate.CopyWithPrivateKey(dsa);
            }

            throw new CryptographicException(
                $"Unsupported private-key algorithm: {privateKey.GetType().FullName}");
        }


        // ====================================================================
        // Fixed-size SHA-256 fingerprint
        // ====================================================================

        private readonly record struct PublicKeyFingerprint(
            ulong A,
            ulong B,
            ulong C,
            ulong D)
        {
            public static PublicKeyFingerprint Create(
                ReadOnlySpan<byte> subjectPublicKeyInfo)
            {
                Span<byte> hash = stackalloc byte[32];

                SHA256.HashData(
                    subjectPublicKeyInfo,
                    hash);

                return new PublicKeyFingerprint(
                    BitConverter.ToUInt64(hash[0..8]),
                    BitConverter.ToUInt64(hash[8..16]),
                    BitConverter.ToUInt64(hash[16..24]),
                    BitConverter.ToUInt64(hash[24..32]));
            }
        }

    }

}

