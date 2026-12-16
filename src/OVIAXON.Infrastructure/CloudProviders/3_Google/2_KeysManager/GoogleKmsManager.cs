
namespace OVIAXON.Domain.Secrets.Providers.GoogleCloud.KeysManager
{

    /// <summary>
    /// Exception thrown when GoogleCloud KeysManagerOptions Manager configuration is invalid.
    /// </summary>
    public sealed class GoogleKeysManagerConfigurationException : Exception
    {
        public GoogleKeysManagerConfigurationException(string message) : base(message) { }
        public GoogleKeysManagerConfigurationException(string message, Exception innerException) : base(message, innerException) { }
    }


    /// <summary>
    /// Factory responsible for creating instances of <see cref="IKeyClient"/>
    /// for GoogleCloud KeysManagerOptions Manager service.
    /// </summary>
    public class GoogleKeysManagerClientFactory
    {
        /// <summary>
        /// Creates a new instance of <see cref="ISecretClient"/> for GoogleCloud SecretReference Manager.
        /// </summary>
        /// <param name="credential">The GoogleCloud credential to use.</param>
        /// <param name="googleCloudOptions">The GoogleCloud Cloud configuration options.</param>
        /// <param name="logger">Logger for diagnostics.</param>
        /// <returns>An initialized <see cref="ISecretClient"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when any required argument is null.</exception>
        /// <exception cref="GoogleKeysManagerConfigurationException">Thrown when configuration is invalid.</exception>

        public static IKeysClient<GoogleCryptoKeyName> Create(
            GoogleCredential credential,
            IOptions<GoogleCloudOptions> googleCloudOptions,
            ILoggerFactory loggerFactory)
        {

            ArgumentNullException.ThrowIfNull(credential);
            ArgumentNullException.ThrowIfNull(googleCloudOptions);
            ArgumentNullException.ThrowIfNull(loggerFactory);
            ArgumentNullException.ThrowIfNull(googleCloudOptions.Value?.ServicesManagers.KeysManagerOptions);

            var rootOptions = googleCloudOptions.Value;
            var KmsOptions = rootOptions.ServicesManagers.KeysManagerOptions;

            var KmsClientFactoryLogger = loggerFactory.CreateLogger<GoogleKeysManagerClientFactory>();
            var KmsClientLogger = loggerFactory.CreateLogger<GoogleKeysManagerSecretClient>();

            // Validate general and KeysManagerOptions Manager options.
            ValidateConfiguration(rootOptions, KmsOptions, KmsClientFactoryLogger);

            // BuildConnectionString the underlying GoogleCloud KeysManagerOptions Manager client.
            var kmsClient = BuildKmsManagerServiceClient(credential, KmsOptions, rootOptions, KmsClientFactoryLogger);

            // Create and return the concrete client adapter.
            return new GoogleKeysManagerSecretClient(kmsClient, KmsOptions, KmsClientLogger);

        }


        private static void ValidateConfiguration(
            GoogleCloudOptions rootOptions,
            GoogleKeysManagerOptions kmsOptions,
            ILogger logger)
        {
            // Basic enabled checks
            if (!rootOptions.Enabled)
            {
                logger.LogError("GoogleCloud Cloud integration is disabled in configuration.");
                throw new GoogleKeysManagerConfigurationException("GoogleCloud Cloud integration is disabled in configuration.");
            }

            if (!kmsOptions.Enabled)
            {
                logger.LogError("GoogleCloud KeysManagerOptions Manager is disabled in configuration.");
                throw new GoogleKeysManagerConfigurationException("GoogleCloud KeysManagerOptions Manager is disabled in configuration.");
            }

            // Detailed validation using the centralized validator
            var errors = new List<string>();
            GoogleOptionsValidator.ValidateKeysManager(kmsOptions, rootOptions, errors);

            if (errors.Count > 0)
            {
                var errorMessage = string.Join(System.Environment.NewLine, errors);
                logger.LogError("GoogleCloud KeysManagerOptions Manager configuration validation failed:{NewLine}{Errors}", System.Environment.NewLine, errorMessage);
                throw new GoogleKeysManagerConfigurationException(
                    $"GoogleCloud KeysManagerOptions Manager configuration validation failed:{System.Environment.NewLine}{errorMessage}");
            }

        }


        private static KeyManagementServiceClient BuildKmsManagerServiceClient(
            GoogleCredential credential,
            GoogleKeysManagerOptions kmsOptions,
            GoogleCloudOptions rootOptions,
            ILogger logger)
        {
            var builder = new KeyManagementServiceClientBuilder
            {
                Credential = credential
            };

            // Configure custom endpoint if provided
            if (!string.IsNullOrWhiteSpace(kmsOptions.Endpoint))
            {
                // The validator already ensures this is safe, but we keep a defensive check
                if (!kmsOptions.AllowCustomEndpoint)
                {
                    logger.LogError("A custom GoogleCloud KeysManagerOptions Manager endpoint was configured, but custom endpoints are disabled.");
                    throw new GoogleKeysManagerConfigurationException(
                        "A custom GoogleCloud KeysManagerOptions Manager endpoint was configured, but custom endpoints are disabled.");
                }

                builder.Endpoint = kmsOptions.Endpoint;
                logger.LogInformation("Using custom GoogleCloud KeysManagerOptions Manager endpoint: {ServiceEndpointOptions}", kmsOptions.Endpoint);
            }

            logger.LogInformation(
                "Building GoogleCloud KeysManagerOptions Manager client for project {ManagerProjectId} (location: {ManagerLocation}).",
                kmsOptions.ProjectId ?? rootOptions.DefaultsOptions?.ProjectId,
                kmsOptions.Location ?? "global");

            return builder.Build();

        }

    }


    /// <summary>
    /// Concrete implementation of <see cref="IKeyClient"/> using GoogleCloud KeysManagerOptions Manager.
    /// </summary>
    public sealed class GoogleKeysManagerSecretClient : IKeysClient<GoogleCryptoKeyName>, IKeysClient<GoogleCryptoKeyVersionName>
    {
        private readonly KeyManagementServiceClient _kmsClient;
        private readonly GoogleKeysManagerOptions _kmsManagerOptions;
        private readonly ILogger<GoogleKeysManagerSecretClient> _logger;


        internal GoogleKeysManagerSecretClient(
            KeyManagementServiceClient kmsClient,
            GoogleKeysManagerOptions kmsManagerOptions,
            ILogger<GoogleKeysManagerSecretClient> kmsLogger)
        {
            ArgumentNullException.ThrowIfNull(kmsClient);
            ArgumentNullException.ThrowIfNull(kmsManagerOptions);
            ArgumentNullException.ThrowIfNull(kmsLogger);

            _kmsClient = kmsClient;
            _kmsManagerOptions = kmsManagerOptions;
            _logger = kmsLogger;
        }


        // ─── SecretIdOrNameOrArn Management Operations ──────────────────────────────────────────────────────────

        /// <summary>
        /// Encrypts plaintext using a Cloud KMS SecretName.
        /// </summary>
        public async Task<byte[]> SymmetricEncryptAsync(
            GoogleCryptoKeyName googleCryptoKeyName,
            byte[] plaintext,
            CancellationToken ct = default)
        {

            ArgumentNullException.ThrowIfNull(plaintext);

            // استخراج keyRing وkeyName من googleCryptoKeyName.SecretIdOrNameOrArn؟ يجب أن يحتوي المفتاح على المسار الكامل أو أجزاء.
            // سنفترض أن googleCryptoKeyName.SecretIdOrNameOrArn هو اسم المفتاح فقط، وسنستخدم الإعدادات الافتراضية للموقع.
            // يمكن تحسين ذلك ليشمل keyRing وkeyName كخصائص منفصلة في GoogleKmsKeyVersion.
            var cryptoKeyName = new CryptoKeyName(
                googleCryptoKeyName.ProjectId,
                googleCryptoKeyName.LocationId,
                googleCryptoKeyName.KeyRingId,
                googleCryptoKeyName.CryptoKeyId);

            try
            {
                var response = await _kmsClient.EncryptAsync(cryptoKeyName,
                    ByteString.CopyFrom(plaintext), cancellationToken: ct).ConfigureAwait(false);
                return response.Ciphertext.ToByteArray();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error encrypting data using googleCryptoKeyName '{CryptoKeyId}'.", googleCryptoKeyName.CryptoKeyId);
                throw new SecretProviderException($"Error encrypting data using googleCryptoKeyName '{googleCryptoKeyName.CryptoKeyId}'.", ex);
            }

        }

        /// <summary>
        /// Decrypts ciphertext using a Cloud KMS SecretIdOrNameOrArn.
        /// </summary>

        public async Task<byte[]> SymmetricDecryptAsync(
            GoogleCryptoKeyName googleCryptoKeyName,
            byte[] ciphertext,
            CancellationToken ct = default)
        {

            ArgumentNullException.ThrowIfNull(ciphertext);

            var cryptoKeyName = new CryptoKeyName(
                googleCryptoKeyName.ProjectId,
                googleCryptoKeyName.LocationId,
                googleCryptoKeyName.KeyRingId,
                googleCryptoKeyName.CryptoKeyId);


            try
            {
                var response = await _kmsClient.DecryptAsync(cryptoKeyName,
                    ByteString.CopyFrom(ciphertext), cancellationToken: ct).ConfigureAwait(false);
                return response.Plaintext.ToByteArray();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error decrypting data using googleCryptoKeyName '{CryptoKeyId}'.", googleCryptoKeyName.CryptoKeyId);
                throw new SecretProviderException($"Error decrypting data using googleCryptoKeyName '{googleCryptoKeyName.CryptoKeyId}'.", ex);
            }
        }

        public async Task<byte[]> SignAsync(
            GoogleCryptoKeyVersionName googleCryptoKeyVersionName,
            byte[] data,
            CancellationToken ct = default)
        {
            
            ArgumentNullException.ThrowIfNull(data);
            
            var keyVersionName = new CryptoKeyVersionName(
                googleCryptoKeyVersionName.ProjectId,
                googleCryptoKeyVersionName.LocationId,
                googleCryptoKeyVersionName.KeyRingId,
                googleCryptoKeyVersionName.CryptoKeyId,
                googleCryptoKeyVersionName.CryptoKeyVersionId);

            try
            {
                var request = new AsymmetricSignRequest
                {
                    Name = keyVersionName.ToString(),   // تحويل GoogleCryptoKeyName إلى string
                    Digest = new Digest { Sha256 = ByteString.CopyFrom(SHA256.HashData(data)) }
                };
                var response = await _kmsClient.AsymmetricSignAsync(request, ct).ConfigureAwait(false);
                return response.Signature.ToByteArray();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error signing data using googleCryptoKeyName '{CryptoKeyId}'.", googleCryptoKeyVersionName.CryptoKeyId);
                throw new SecretProviderException($"Error signing data using googleCryptoKeyName '{googleCryptoKeyVersionName.CryptoKeyId}'.", ex);
            }
        }

        public async Task<bool> VerifySignatureAsync(
            GoogleCryptoKeyVersionName googleCryptoKeyVersionName,
            byte[] data,
            byte[] signature,
            CancellationToken cancellationToken = default)
        {
            
            ArgumentNullException.ThrowIfNull(data);
            ArgumentNullException.ThrowIfNull(signature);

            var keyVersionName = new CryptoKeyVersionName(
                googleCryptoKeyVersionName.ProjectId,
                googleCryptoKeyVersionName.LocationId,
                googleCryptoKeyVersionName.KeyRingId,
                googleCryptoKeyVersionName.CryptoKeyId,
                googleCryptoKeyVersionName.CryptoKeyVersionId);

            try
            {
                var publicKey = await _kmsClient
                    .GetPublicKeyAsync(
                        keyVersionName,
                        cancellationToken)
                    .ConfigureAwait(false);

                using RSA rsa = RSA.Create();

                var pem = publicKey.Pem;

                var pemBytes = Encoding.UTF8.GetBytes(pem);

                rsa.ImportFromPem(pem);

                var digest = SHA256.HashData(data);

                return rsa.VerifyHash(
                    digest,
                    signature,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pss);
            }
            catch (CryptographicException ex)
            {
                _logger.LogError(
                    ex,
                    "Cryptographic error while verifying signature using KMS googleCryptoKeyName version '{KeyVersion}'.",
                    keyVersionName);

                throw new SecretProviderException(
                    $"Cryptographic error while verifying signature using KMS googleCryptoKeyName version '{keyVersionName}'.",
                    ex);
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "GoogleCloud Cloud KMS error while retrieving public googleCryptoKeyName for '{KeyVersion}'.",
                    keyVersionName);

                throw new SecretProviderException(
                    $"GoogleCloud Cloud KMS error while retrieving public googleCryptoKeyName for '{keyVersionName}'.",
                    ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while verifying signature using KMS googleCryptoKeyName version '{KeyVersion}'.",
                    keyVersionName);

                throw new SecretProviderException(
                    $"Unexpected error while verifying signature using KMS googleCryptoKeyName version '{keyVersionName}'.",
                    ex);
            }

        }

        public async Task<byte[]> GetPublicKeyAsync(
            GoogleCryptoKeyVersionName googleCryptoKeyVersionName,
            CancellationToken ct = default)
        {

            ArgumentException.ThrowIfNullOrWhiteSpace(googleCryptoKeyVersionName.CryptoKeyId);

            var keyVersionName = new CryptoKeyVersionName(
                googleCryptoKeyVersionName.ProjectId,
                googleCryptoKeyVersionName.LocationId,
                googleCryptoKeyVersionName.KeyRingId,
                googleCryptoKeyVersionName.CryptoKeyId,
                googleCryptoKeyVersionName.CryptoKeyVersionId);

            try
            {
                var response = await _kmsClient.GetPublicKeyAsync(keyVersionName.ToString(), cancellationToken: ct).ConfigureAwait(false);
                return System.Text.Encoding.UTF8.GetBytes(response.Pem);
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving public googleCryptoKeyName for KMS googleCryptoKeyName version '{KeyVersion}'.",
                    keyVersionName);

                throw new SecretProviderException(
                    $"Error retrieving public googleCryptoKeyName for KMS googleCryptoKeyName version '{keyVersionName}'.",
                    ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error retrieving public googleCryptoKeyName for googleCryptoKeyName '{CryptoKeyId}'.", googleCryptoKeyVersionName.CryptoKeyId);
                throw new SecretProviderException($"Error retrieving public googleCryptoKeyName for googleCryptoKeyName '{googleCryptoKeyVersionName.CryptoKeyId}'.", ex);
            }

        }
        
        public async Task<IReadOnlyDictionary<GoogleCryptoKeyName, KeyResult>> EncryptBulkAsync(
            IEnumerable<GoogleCryptoKeyName> googleCryptoKeysNames,
            IEnumerable<byte[]> plaintexts,
            int maxDegreeOfParallelism = 10,
            CancellationToken ct = default)
        {

            ArgumentNullException.ThrowIfNull(googleCryptoKeysNames);
            ArgumentNullException.ThrowIfNull(plaintexts);

            var keyArray = googleCryptoKeysNames.ToArray();
            var plaintextArray = plaintexts.ToArray();
            if (keyArray.Length != plaintextArray.Length)
                throw new ArgumentException("Number of googleCryptoKeysNames and plaintexts must match.");

            if (keyArray.Length == 0)
                return ReadOnlyDictionary<GoogleCryptoKeyName, KeyResult>.Empty;

            var results = new ConcurrentDictionary<GoogleCryptoKeyName, KeyResult>();
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxDegreeOfParallelism,
                CancellationToken = ct
            };

            await Parallel.ForEachAsync(Enumerable.Range(0, keyArray.Length), parallelOptions, async (index, innerCt) =>
            {
                var key = keyArray[index];
                var plaintext = plaintextArray[index];
                try
                {
                    var encrypted = await SymmetricEncryptAsync(key, plaintext, innerCt).ConfigureAwait(false);
                    results[key] = new KeyResult(encrypted);
                    _logger.LogDebug("Successfully encrypted data for googleCryptoKeyName '{CryptoKeyId}'.", key.CryptoKeyId);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Failed to encrypt for googleCryptoKeyName '{CryptoKeyId}' in bulk operation.", key.CryptoKeyId);
                    results[key] = new KeyResult(ex);
                }
            }).ConfigureAwait(false);

            return new ReadOnlyDictionary<GoogleCryptoKeyName, KeyResult>(results);
        }



    }


}
