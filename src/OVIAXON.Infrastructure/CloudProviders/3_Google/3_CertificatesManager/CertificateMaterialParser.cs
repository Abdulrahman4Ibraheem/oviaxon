
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal static class CertificateMaterialParser
    {
        public static CertificateMaterial Parse(ReadOnlySpan<byte> bytes, string? password)
        {
            // 1. تحويل البايتات إلى char باستخدام ArrayPool (تخصيص واحد فقط)
            char[] rented = ArrayPool<char>.Shared.Rent(bytes.Length);
            try
            {
                int charCount = Encoding.UTF8.GetChars(bytes, rented);
                ReadOnlySpan<char> pemChars = rented.AsSpan(0, charCount);

                // 2. البحث عن أول كتلة PEM باستخدام TryFind (يعمل على char)
                if (PemEncoding.TryFind(pemChars, out PemFields firstFields))
                    return ParsePem(pemChars, firstFields, password);

                // 3. مسار PKCS#12 (لا يحتاج تحويل إلى char)
                X509Certificate2Collection collection = X509CertificateLoader.LoadPkcs12Collection(
                    bytes, password, X509KeyStorageFlags.EphemeralKeySet);
                if (collection.Count == 0)
                    throw new CryptographicException("PKCS#12 contains no certificates.");

                X509Certificate2? leaf = null;
                for (int i = 0; i < collection.Count; i++)
                {
                    if (collection[i].HasPrivateKey) { leaf = collection[i]; break; }
                }
                if (leaf is null)
                    throw new CryptographicException("PKCS#12 contains no certificate with a private key.");

                // 4. بناء سلسلة الشهادات باستخدام SpanStringBuilder (بدون تخصيص على الكومة)
                Span<char> buffer = stackalloc char[4096];
                var sb = new SpanStringBuilder(buffer);
                sb.Append(leaf.ExportCertificatePem());
                sb.Append('\n');

                for (int i = 0; i < collection.Count; i++)
                {
                    if (!ReferenceEquals(collection[i], leaf))
                    {
                        sb.Append(collection[i].ExportCertificatePem());
                        sb.Append('\n');
                    }
                }

                string chainPem = sb.ToString(); // تخصيص واحد فقط للنص النهائي

                // 5. تصدير المفتاح الخاص بالطريقة الصحيحة (بدون PrivateKey المهجورة)
                using AsymmetricAlgorithm? key = leaf.GetRSAPrivateKey()
                    ?? (AsymmetricAlgorithm?)leaf.GetECDsaPrivateKey();
                if (key is null)
                    throw new CryptographicException("No supported private key found.");

                string privateKeyPem = key.ExportPkcs8PrivateKeyPem();
                return new CertificateMaterial(chainPem, privateKeyPem);
            }
            finally
            {
                ArrayPool<char>.Shared.Return(rented);
            }
        }

        private static CertificateMaterial ParsePem(
            ReadOnlySpan<char> pemChars,
            PemFields firstFields,
            string? password)
        {
            // 1. استخراج الشهادة الأولى (leaf) من أول كتلة وجدها TryFind
            ReadOnlySpan<char> certPem = pemChars[firstFields.Location];

            // 2. البحث عن المفتاح (مشفر أو غير مشفر) في بقية النص
            ReadOnlySpan<char> remaining = pemChars[firstFields.Location.End..];
            ReadOnlySpan<char> encryptedKey = default;
            ReadOnlySpan<char> unencryptedKey = default;

            while (PemEncoding.TryFind(remaining, out PemFields fields))
            {
                ReadOnlySpan<char> label = remaining[fields.Label];
                if (label.Equals("ENCRYPTED PRIVATE KEY", StringComparison.Ordinal))
                    encryptedKey = remaining[fields.Location];
                else if (label.Equals("PRIVATE KEY", StringComparison.Ordinal) ||
                         label.Equals("RSA PRIVATE KEY", StringComparison.Ordinal) ||
                         label.Equals("EC PRIVATE KEY", StringComparison.Ordinal))
                    unencryptedKey = remaining[fields.Location];

                remaining = remaining[fields.Location.End..];
            }

            // 3. تحميل الشهادة والمفتاح باستخدام CreateFromPem (كلاهما يقبل ReadOnlySpan<char>)
            X509Certificate2 loaded;
            if (!encryptedKey.IsEmpty)
            {
                if (password is null)
                    throw new CryptographicException("Encrypted PEM private key requires a password.");
                loaded = X509Certificate2.CreateFromEncryptedPem(certPem, encryptedKey, password);
            }
            else if (!unencryptedKey.IsEmpty)
            {
                loaded = X509Certificate2.CreateFromPem(certPem, unencryptedKey);
            }
            else
            {
                throw new CryptographicException("PEM contains no private key.");
            }

            using (loaded)
            {
                // 4. تصدير المفتاح بالطريقة الصحيحة
                using AsymmetricAlgorithm? key = loaded.GetRSAPrivateKey()
                    ?? (AsymmetricAlgorithm?)loaded.GetECDsaPrivateKey();
                if (key is null)
                    throw new CryptographicException("No supported private key found.");

                string privateKeyPem = key.ExportPkcs8PrivateKeyPem();

                // 5. سلسلة الشهادات: نستخدم الشهادة المحملة (التي تحتوي على المفتاح)
                //    ونضيف أي شهادات أخرى موجودة في النص الأصلي.
                Span<char> buffer = stackalloc char[4096];
                var sb = new SpanStringBuilder(buffer);
                sb.Append(loaded.ExportCertificatePem());
                sb.Append('\n');

                // إعادة البحث عن كتل CERTIFICATE الأخرى في النص الأصلي
                ReadOnlySpan<char> scan = pemChars;
                while (PemEncoding.TryFind(scan, out PemFields f))
                {
                    if (scan[f.Label].Equals("CERTIFICATE", StringComparison.Ordinal))
                    {
                        string cert = scan[f.Location].ToString();
                        // تجنب تكرار الشهادة الأولى (leaf)
                        if (!cert.AsSpan().SequenceEqual(certPem))
                        {
                            sb.Append(cert);
                            sb.Append('\n');
                        }
                    }
                    scan = scan[f.Location.End..];
                }

                return new CertificateMaterial(sb.ToString(), privateKeyPem);
            }
        }

        // بديل خفيف لـ ValueStringBuilder يعمل على Span<char> مخصص على المكدس
        private ref struct SpanStringBuilder
        {
            private readonly Span<char> _buffer;
            private int _pos;

            public SpanStringBuilder(Span<char> buffer)
                => _buffer = buffer;

            public void Append(ReadOnlySpan<char> value)
            {
                if (_pos + value.Length > _buffer.Length)
                    throw new InvalidOperationException("Buffer too small.");
                value.CopyTo(_buffer.Slice(_pos));
                _pos += value.Length;
            }

            public void Append(char c)
            {
                if (_pos >= _buffer.Length)
                    throw new InvalidOperationException("Buffer too small.");
                _buffer[_pos++] = c;
            }

            public override string ToString() => _buffer[.._pos].ToString();

        }

    }

}
