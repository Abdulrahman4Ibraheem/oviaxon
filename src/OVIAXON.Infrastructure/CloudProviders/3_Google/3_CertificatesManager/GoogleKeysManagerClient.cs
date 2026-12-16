
using System.Formats.Asn1;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    // =================================================================================================
    // GOOGLE CLOUD KMS
    // =================================================================================================

    public sealed class GoogleKeysManagerClient : IKeysClient<GoogleCryptoKeyName>
    {
        private const int MaxPlaintextBytes = 64 * 1024;
        private readonly KeyManagementServiceClient _client;
        private readonly GoogleKeysManagerOptions _options;
        private readonly ILogger<GoogleKeysManagerClient> _logger;
        private bool _disposed;

        internal GoogleKeysManagerClient(
            KeyManagementServiceClient client,
            GoogleKeysManagerOptions options,
            ILogger<GoogleKeysManagerClient> logger)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<byte[]> SymmetricEncryptAsync(GoogleCryptoKeyName keyName, byte[] plaintext, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ValidatePlaintext(plaintext);
            try
            {
                EncryptResponse response = await _client.EncryptAsync(
                    new EncryptRequest { Name = keyName.ToResourceName(), Plaintext = ByteString.CopyFrom(plaintext) },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
                return response.Ciphertext.ToByteArray();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Google KMS symmetric encryption failed for '{keyName.ToResourceName()}'.", ex);
            }
        }

        public async Task<byte[]> SymmetricDecryptAsync(GoogleCryptoKeyName keyName, byte[] ciphertext, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ArgumentNullException.ThrowIfNull(ciphertext);
            if (ciphertext.Length == 0) throw new ArgumentException("Ciphertext cannot be empty.", nameof(ciphertext));
            try
            {
                DecryptResponse response = await _client.DecryptAsync(
                    new DecryptRequest { Name = keyName.ToResourceName(), Ciphertext = ByteString.CopyFrom(ciphertext) },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
                return response.Plaintext.ToByteArray();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Google KMS symmetric decryption failed for '{keyName.ToResourceName()}'.", ex);
            }
        }

        public async Task<byte[]> AsymmetricEncryptAsync(GoogleCryptoKeyName keyName, byte[] plaintext, CancellationToken cancellationToken = default)
        {
            GoogleCryptoKeyVersionName version = await ResolveUsableVersionAsync(keyName, cancellationToken).ConfigureAwait(false);
            return await AsymmetricEncryptAsync(version, plaintext, cancellationToken).ConfigureAwait(false);
        }

        public async Task<byte[]> AsymmetricDecryptAsync(GoogleCryptoKeyName keyName, byte[] ciphertext, CancellationToken cancellationToken = default)
        {
            GoogleCryptoKeyVersionName version = await ResolveUsableVersionAsync(keyName, cancellationToken).ConfigureAwait(false);
            return await AsymmetricDecryptAsync(version, ciphertext, cancellationToken).ConfigureAwait(false);
        }

        public async Task<byte[]> AsymmetricEncryptAsync(GoogleCryptoKeyVersionName keyVersionName, byte[] plaintext, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ValidatePlaintext(plaintext);
            try
            {
                AsymmetricEncryptResponse response = await _client.AsymmetricEncryptAsync(
                    new AsymmetricEncryptRequest { Name = keyVersionName.ToResourceName(), Plaintext = ByteString.CopyFrom(plaintext) },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
                return response.Ciphertext.ToByteArray();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Google KMS asymmetric encryption failed for '{keyVersionName.ToResourceName()}'.", ex);
            }
        }

        public async Task<byte[]> AsymmetricDecryptAsync(GoogleCryptoKeyVersionName keyVersionName, byte[] ciphertext, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ArgumentNullException.ThrowIfNull(ciphertext);
            try
            {
                AsymmetricDecryptResponse response = await _client.AsymmetricDecryptAsync(
                    new AsymmetricDecryptRequest { Name = keyVersionName.ToResourceName(), Ciphertext = ByteString.CopyFrom(ciphertext) },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
                return response.Plaintext.ToByteArray();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Google KMS asymmetric decryption failed for '{keyVersionName.ToResourceName()}'.", ex);
            }
        }

        public async Task<byte[]> SignAsync(GoogleCryptoKeyName keyName, byte[] digest, CancellationToken cancellationToken = default)
        {
            GoogleCryptoKeyVersionName version = await ResolveUsableVersionAsync(keyName, cancellationToken).ConfigureAwait(false);
            return await SignAsync(version, digest, cancellationToken).ConfigureAwait(false);
        }

        public async Task<byte[]> SignAsync(GoogleCryptoKeyVersionName keyVersionName, byte[] digest, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ArgumentNullException.ThrowIfNull(digest);
            CryptoKeyVersion version = await GetVersionAsync(keyVersionName, cancellationToken).ConfigureAwait(false);
            Digest kmsDigest = BuildDigest(version.Algorithm, digest);
            try
            {
                AsymmetricSignResponse response = await _client.AsymmetricSignAsync(
                    new AsymmetricSignRequest { Name = keyVersionName.ToResourceName(), Digest = kmsDigest },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
                return response.Signature.ToByteArray();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Google KMS asymmetric signing failed for '{keyVersionName.ToResourceName()}'.", ex);
            }
        }

        public async Task<bool> VerifySignatureAsync(GoogleCryptoKeyName keyName, byte[] data, byte[] signature, CancellationToken cancellationToken = default)
        {
            GoogleCryptoKeyVersionName version = await ResolveUsableVersionAsync(keyName, cancellationToken).ConfigureAwait(false);
            return await VerifySignatureAsync(version, data, signature, cancellationToken).ConfigureAwait(false);
        }

        public async Task<bool> VerifySignatureAsync(GoogleCryptoKeyVersionName keyVersionName, byte[] data, byte[] signature, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ArgumentNullException.ThrowIfNull(data); ArgumentNullException.ThrowIfNull(signature);
            CryptoKeyVersion version = await GetVersionAsync(keyVersionName, cancellationToken).ConfigureAwait(false);
            string algorithmName = version.Algorithm.ToString();
            HashAlgorithmName hash = ResolveHash(algorithmName);
            byte[] digest = Hash(hash, data);

            PublicKey publicKey = await _client.GetPublicKeyAsync(
                new GetPublicKeyRequest { Name = keyVersionName.ToResourceName() },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);

            if (algorithmName.Contains("RSA_SIGN", StringComparison.OrdinalIgnoreCase))
            {
                using RSA rsa = RSA.Create();
                rsa.ImportFromPem(publicKey.Pem);
                RSASignaturePadding padding = algorithmName.Contains("PSS", StringComparison.OrdinalIgnoreCase)
                    ? RSASignaturePadding.Pss
                    : RSASignaturePadding.Pkcs1;
                return rsa.VerifyHash(digest, signature, hash, padding);
            }

            if (algorithmName.Contains("EC_SIGN", StringComparison.OrdinalIgnoreCase))
            {
                using ECDsa ecdsa = ECDsa.Create();
                ecdsa.ImportFromPem(publicKey.Pem);
                byte[] p1363 = EcdsaDerToP1363(signature, ecdsa.KeySize);
                return ecdsa.VerifyHash(digest, p1363, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
            }

            throw new NotSupportedException($"ClientOptions-side verification is not implemented for KMS algorithm '{algorithmName}'.");
        }

        public async Task<byte[]> GetPublicKeyAsync(GoogleCryptoKeyName keyName, CancellationToken cancellationToken = default)
        {
            GoogleCryptoKeyVersionName version = await ResolveUsableVersionAsync(keyName, cancellationToken).ConfigureAwait(false);
            return await GetPublicKeyAsync(version, cancellationToken).ConfigureAwait(false);
        }

        public async Task<byte[]> GetPublicKeyAsync(GoogleCryptoKeyVersionName keyVersionName, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            PublicKey response = await _client.GetPublicKeyAsync(
                new GetPublicKeyRequest { Name = keyVersionName.ToResourceName() },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            return Encoding.ASCII.GetBytes(response.Pem);
        }

        public async Task<IReadOnlyDictionary<GoogleCryptoKeyName, KeyResult>> EncryptBulkAsync(
            IEnumerable<GoogleCryptoKeyName> keysNames,
            IEnumerable<byte[]> plaintexts,
            int maxDegreeOfParallelism = 10,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ArgumentNullException.ThrowIfNull(keysNames); ArgumentNullException.ThrowIfNull(plaintexts);
            ValidateParallelism(maxDegreeOfParallelism);
            GoogleCryptoKeyName[] keys = keysNames.ToArray();
            byte[][] values = plaintexts.ToArray();
            if (keys.Length != values.Length) throw new ArgumentException("keysNames and plaintexts must have equal lengths.");
            if (keys.Distinct().Count() != keys.Length) throw new ArgumentException("EncryptBulkAsync requires unique key names because the result is a dictionary.");

            ConcurrentDictionary<GoogleCryptoKeyName, KeyResult> result = new();
            ParallelOptions options = new() { MaxDegreeOfParallelism = maxDegreeOfParallelism, CancellationToken = cancellationToken };
            await Parallel.ForEachAsync(Enumerable.Range(0, keys.Length), options, async (index, ct) =>
            {
                try
                {
                    byte[] ciphertext = await SymmetricEncryptAsync(keys[index], values[index], ct).ConfigureAwait(false);
                    result[keys[index]] = new KeyResult(ciphertext);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Bulk KMS encryption failed for key {KeyId}.", keys[index].CryptoKeyId);
                    result[keys[index]] = new KeyResult(ex);
                }
            }).ConfigureAwait(false);
            return new ReadOnlyDictionary<GoogleCryptoKeyName, KeyResult>(result);
        }

        public async Task<GoogleCryptoKeyName> CreateKeyAsync(GoogleCryptoKeyName keyName, Abstractions.KeyProperties? properties = null, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            if (properties?.ExpiresOn is not null)
                throw new NotSupportedException("Cloud KMS CryptoKey does not expose a generic ExpiresOn field.");
            CryptoKey key = new()
            {
                Purpose = _options.DefaultPurpose,
                VersionTemplate = new CryptoKeyVersionTemplate
                {
                    Algorithm = _options.DefaultAlgorithm,
                    ProtectionLevel = _options.DefaultProtectionLevel
                }
            };
            if (properties?.Tags is not null)
                foreach ((string keyNamePart, string value) in properties.Tags) key.Labels[keyNamePart] = value ?? string.Empty;

            if (_options.DefaultRotationPeriod is not null)
            {
                if (_options.DefaultPurpose != CryptoKey.Types.CryptoKeyPurpose.EncryptDecrypt)
                    throw new InvalidOperationException("Automatic KMS rotation is supported only for ENCRYPT_DECRYPT keys.");
                key.RotationPeriod = Duration.FromTimeSpan(_options.DefaultRotationPeriod.Value);
                key.NextRotationTime = Timestamp.FromDateTime(DateTime.UtcNow.Add(_options.DefaultRotationPeriod.Value));
            }

            try
            {
                CryptoKey created = await _client.CreateCryptoKeyAsync(
                    new CreateCryptoKeyRequest { Parent = keyName.ToKeyRingResourceName(), CryptoKeyId = keyName.CryptoKeyId, CryptoKey = key },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);

                if (properties is not null && !properties.IsEnabled && !string.IsNullOrWhiteSpace(created.Primary?.Name))
                    await DisableKeyVersionAsync(ParseVersion(created.Primary.Name), cancellationToken).ConfigureAwait(false);
                return keyName;
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.AlreadyExists)
            {
                return keyName;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to create Google KMS key '{keyName.ToResourceName()}'.", ex);
            }
        }

        public async Task<GoogleCryptoKeyName> RotateKeyAsync(GoogleCryptoKeyName keyName, CancellationToken cancellationToken = default)
        {
            CryptoKey key = await GetKeyAsync(keyName, cancellationToken).ConfigureAwait(false);
            CryptoKeyVersion version = await _client.CreateCryptoKeyVersionAsync(
                new CreateCryptoKeyVersionRequest { Parent = keyName.ToResourceName(), CryptoKeyVersion = new CryptoKeyVersion() },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            GoogleCryptoKeyVersionName newVersion = ParseVersion(version.Name);
            if (key.Purpose == CryptoKey.Types.CryptoKeyPurpose.EncryptDecrypt)
                await _client.UpdateCryptoKeyPrimaryVersionAsync(
                    new UpdateCryptoKeyPrimaryVersionRequest { Name = keyName.ToResourceName(), CryptoKeyVersionId = newVersion.CryptoKeyVersionId },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            return keyName;
        }

        public async Task DeleteKeyAsync(GoogleCryptoKeyName keyName, bool purgeImmediately = false, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            if (purgeImmediately)
            {
                try
                {
                    await _client.DeleteCryptoKeyAsync(
                        new DeleteCryptoKeyRequest { Name = keyName.ToResourceName() },
                        CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
                    return;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    throw ProviderException($"Permanent deletion of KMS key '{keyName.ToResourceName()}' failed. Child versions may need permanent deletion first.", ex);
                }
            }

            await foreach (CryptoKeyVersion version in _client.ListCryptoKeyVersionsAsync(
                               new ListCryptoKeyVersionsRequest { Parent = keyName.ToResourceName() },
                               CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false))
            {
                if (version.State is CryptoKeyVersion.Types.CryptoKeyVersionState.Destroyed or CryptoKeyVersion.Types.CryptoKeyVersionState.DestroyScheduled)
                    continue;
                if (version.State == CryptoKeyVersion.Types.CryptoKeyVersionState.Enabled)
                    await DisableKeyVersionAsync(ParseVersion(version.Name), cancellationToken).ConfigureAwait(false);
                await _client.DestroyCryptoKeyVersionAsync(
                    new DestroyCryptoKeyVersionRequest { Name = version.Name },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            }
        }

        public async Task UpdateKeyPropertiesAsync(GoogleCryptoKeyName keyName, Abstractions.KeyProperties properties, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(properties);

            if (properties.ExpiresOn is not null)
                throw new NotSupportedException("Cloud KMS CryptoKey has no generic ExpiresOn metadata.");

            if (!properties.IsEnabled)
                throw new NotSupportedException("Use DisableKeyVersionAsync for exact KMS version state changes.");

            CryptoKey key = await GetKeyAsync(keyName, cancellationToken).ConfigureAwait(false);

            key.Labels.Clear();

            if (properties.Tags is not null)
                foreach ((string keyNamePart, string value) in properties.Tags) key.Labels[keyNamePart] = value ?? string.Empty;
            try
            {
                await _client.UpdateCryptoKeyAsync(
                    new UpdateCryptoKeyRequest
                    {
                        CryptoKey = key,
                        UpdateMask = new FieldMask { Paths = { "labels" } }
                    },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to update KMS key '{keyName.ToResourceName()}'.", ex);
            }
        }

        public async IAsyncEnumerable<GoogleCryptoKeyName> ListKeysAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            string parent = _options.KeyRing ?? throw new InvalidOperationException("DefaultKeyRingResourceName is required for ListKeysAsync.");
            await foreach (CryptoKey key in _client.ListCryptoKeysAsync(
                               new ListCryptoKeysRequest { Parent = parent },
                               CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false))
            {
                yield return ParseKey(key.Name);
            }
        }

        // Exact version-oriented helpers, because KMS asymmetric/sign operations operate on CryptoKeyVersion.
        public Task<CryptoKey> GetKeyMetadataAsync(GoogleCryptoKeyName keyName, CancellationToken cancellationToken = default) => GetKeyAsync(keyName, cancellationToken);
        public Task<CryptoKeyVersion> GetKeyVersionMetadataAsync(GoogleCryptoKeyVersionName keyVersionName, CancellationToken cancellationToken = default) => GetVersionAsync(keyVersionName, cancellationToken);
        public async Task DisableKeyVersionAsync(GoogleCryptoKeyVersionName version, CancellationToken cancellationToken = default)
            => await UpdateVersionStateAsync(version, CryptoKeyVersion.Types.CryptoKeyVersionState.Disabled, cancellationToken).ConfigureAwait(false);
        public async Task EnableKeyVersionAsync(GoogleCryptoKeyVersionName version, CancellationToken cancellationToken = default)
            => await UpdateVersionStateAsync(version, CryptoKeyVersion.Types.CryptoKeyVersionState.Enabled, cancellationToken).ConfigureAwait(false);
        public async Task DestroyKeyVersionAsync(GoogleCryptoKeyVersionName version, CancellationToken cancellationToken = default)
        {
            await _client.DestroyCryptoKeyVersionAsync(new DestroyCryptoKeyVersionRequest { Name = version.ToResourceName() }, CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
        }

        public async Task<GoogleCryptoKeyVersionName> RotateKeyVersionAsync(GoogleCryptoKeyName keyName, bool makePrimaryForSymmetricKey, CancellationToken cancellationToken = default)
        {
            CryptoKeyVersion created = await _client.CreateCryptoKeyVersionAsync(
                new CreateCryptoKeyVersionRequest { Parent = keyName.ToResourceName(), CryptoKeyVersion = new CryptoKeyVersion() },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            GoogleCryptoKeyVersionName version = ParseVersion(created.Name);
            if (makePrimaryForSymmetricKey)
            {
                CryptoKey key = await GetKeyAsync(keyName, cancellationToken).ConfigureAwait(false);
                if (key.Purpose != CryptoKey.Types.CryptoKeyPurpose.EncryptDecrypt)
                    throw new InvalidOperationException("Only ENCRYPT_DECRYPT KMS keys can have a primary version.");
                await _client.UpdateCryptoKeyPrimaryVersionAsync(
                    new UpdateCryptoKeyPrimaryVersionRequest { Name = keyName.ToResourceName(), CryptoKeyVersionId = version.CryptoKeyVersionId },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            }
            return version;
        }

        private async Task UpdateVersionStateAsync(GoogleCryptoKeyVersionName version, CryptoKeyVersion.Types.CryptoKeyVersionState state, CancellationToken cancellationToken)
        {
            await _client.UpdateCryptoKeyVersionAsync(
                new CryptoKeyVersion { Name = version.ToResourceName(), State = state },
                new FieldMask { Paths = { "state" } },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
        }

        private async Task<GoogleCryptoKeyVersionName> ResolveUsableVersionAsync(GoogleCryptoKeyName keyName, CancellationToken cancellationToken)
        {
            CryptoKey key = await GetKeyAsync(keyName, cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(key.Primary?.Name)) return ParseVersion(key.Primary.Name);
            await foreach (CryptoKeyVersion version in _client.ListCryptoKeyVersionsAsync(
                               new ListCryptoKeyVersionsRequest { Parent = keyName.ToResourceName(), Filter = "state:ENABLED" },
                               CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false))
            {
                if (version.State == CryptoKeyVersion.Types.CryptoKeyVersionState.Enabled) return ParseVersion(version.Name);
            }
            throw new InvalidOperationException($"No enabled KMS key version is available for '{keyName.ToResourceName()}'.");
        }

        private async Task<CryptoKey> GetKeyAsync(GoogleCryptoKeyName keyName, CancellationToken cancellationToken)
            => await _client.GetCryptoKeyAsync(new GetCryptoKeyRequest { Name = keyName.ToResourceName() }, CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);

        private async Task<CryptoKeyVersion> GetVersionAsync(GoogleCryptoKeyVersionName version, CancellationToken cancellationToken)
            => await _client.GetCryptoKeyVersionAsync(new GetCryptoKeyVersionRequest { Name = version.ToResourceName() }, CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);

        private static Digest BuildDigest(CryptoKeyVersion.Types.CryptoKeyVersionAlgorithm algorithm, ReadOnlySpan<byte> digest)
        {
            string name = algorithm.ToString();
            if (name.Contains("SHA256", StringComparison.OrdinalIgnoreCase))
            {
                if (digest.Length != 32) throw new ArgumentException("SHA-256 digest must be 32 bytes.", nameof(digest));
                return new Digest { Sha256 = ByteString.CopyFrom(digest.ToArray()) };
            }
            if (name.Contains("SHA384", StringComparison.OrdinalIgnoreCase))
            {
                if (digest.Length != 48) throw new ArgumentException("SHA-384 digest must be 48 bytes.", nameof(digest));
                return new Digest { Sha384 = ByteString.CopyFrom(digest.ToArray()) };
            }
            if (name.Contains("SHA512", StringComparison.OrdinalIgnoreCase))
            {
                if (digest.Length != 64) throw new ArgumentException("SHA-512 digest must be 64 bytes.", nameof(digest));
                return new Digest { Sha512 = ByteString.CopyFrom(digest.ToArray()) };
            }
            if (name.Contains("MLDSA", StringComparison.OrdinalIgnoreCase) || name.Contains("ML_DSA", StringComparison.OrdinalIgnoreCase))
                return new Digest { ExternalMu = ByteString.CopyFrom(digest.ToArray()) };
            throw new NotSupportedException($"Digest-based signing is not supported for KMS algorithm '{name}'.");
        }

        private static HashAlgorithmName ResolveHash(string algorithmName)
        {
            if (algorithmName.Contains("SHA256", StringComparison.OrdinalIgnoreCase)) return HashAlgorithmName.SHA256;
            if (algorithmName.Contains("SHA384", StringComparison.OrdinalIgnoreCase)) return HashAlgorithmName.SHA384;
            if (algorithmName.Contains("SHA512", StringComparison.OrdinalIgnoreCase)) return HashAlgorithmName.SHA512;
            throw new NotSupportedException($"No standard .NET hash mapping exists for KMS algorithm '{algorithmName}'.");
        }

        private static byte[] Hash(HashAlgorithmName algorithm, ReadOnlySpan<byte> data)
            => algorithm == HashAlgorithmName.SHA256 ? SHA256.HashData(data)
             : algorithm == HashAlgorithmName.SHA384 ? SHA384.HashData(data)
             : algorithm == HashAlgorithmName.SHA512 ? SHA512.HashData(data)
             : throw new NotSupportedException();

        private static byte[] EcdsaDerToP1363(ReadOnlySpan<byte> der, int keySize)
        {
            int size = (keySize + 7) / 8;
            AsnReader reader = new(der, AsnEncodingRules.DER);
            AsnReader sequence = reader.ReadSequence();
            ReadOnlySpan<byte> r = sequence.ReadIntegerBytes().Span;
            ReadOnlySpan<byte> s = sequence.ReadIntegerBytes().Span;
            sequence.ThrowIfNotEmpty(); reader.ThrowIfNotEmpty();
            byte[] output = new byte[size * 2];
            CopyInteger(r, output.AsSpan(0, size)); CopyInteger(s, output.AsSpan(size, size));
            return output;
        }

        private static void CopyInteger(ReadOnlySpan<byte> source, Span<byte> destination)
        {
            while (source.Length > 1 && source[0] == 0) source = source[1..];
            if (source.Length > destination.Length) throw new CryptographicException("ECDSA integer is too large for the key size.");
            destination.Clear(); source.CopyTo(destination[(destination.Length - source.Length)..]);
        }

        private static void ValidatePlaintext(byte[] plaintext)
        {
            ArgumentNullException.ThrowIfNull(plaintext);
            if (plaintext.Length == 0) throw new ArgumentException("Plaintext cannot be empty.", nameof(plaintext));
            if (plaintext.Length > MaxPlaintextBytes) throw new ArgumentOutOfRangeException(nameof(plaintext), $"Plaintext exceeds {MaxPlaintextBytes} bytes.");
        }

        private void ValidateParallelism(int value)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            if (value > _options.BulkMaxDegreeOfParallelism) throw new ArgumentOutOfRangeException(nameof(value), $"Parallelism cannot exceed {_options.BulkMaxDegreeOfParallelism}.");
        }

        private static GoogleCryptoKeyVersionName ParseVersion(string resourceName)
        {
            return new GoogleCryptoKeyName(
                Part(resourceName, "projects"), Part(resourceName, "locations"), Part(resourceName, "keyRings"), Part(resourceName, "cryptoKeys"))
                .ToCryptoKeyVersionName(Part(resourceName, "cryptoKeyVersions"));
        }

        private static GoogleCryptoKeyName ParseKey(string resourceName)
            => new(Part(resourceName, "projects"), Part(resourceName, "locations"), Part(resourceName, "keyRings"), Part(resourceName, "cryptoKeys"));

        private static string Part(string resourceName, string segment)
        {
            string[] parts = resourceName.Split('/', StringSplitOptions.RemoveEmptyEntries);
            int index = Array.IndexOf(parts, segment);
            if (index < 0 || index + 1 >= parts.Length) throw new FormatException($"Invalid Google resource name '{resourceName}'.");
            return parts[index + 1];
        }

        private static SecretProviderException ProviderException(string message, Exception inner) => new(message, inner);
        private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
    }


}
