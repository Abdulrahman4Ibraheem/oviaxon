
namespace OVIAXON.Infrastructure.Cloud.Amazon
{

    internal sealed class AwsSecretsManagerClient : ISecretsClient<AwsSecretVersionName>, IDisposable
    {

        private readonly AmazonSecretsManagerClient _secretsClient;
        private readonly AwsSecretsManagerOptions _secretsManagerOptions;
        private readonly ILogger<AwsSecretsManagerClient> _logger;
        private bool _disposed;

        private AwsSecretsManagerClient(
            AmazonSecretsManagerClient secretClient,
            AmazonCertificateManagerClient certificateClient,
            AmazonKeyManagementServiceClient keysClient,
            ILogger<AwsSecretsManagerClient> logger)
        {
            _secretsClient = secretClient ?? throw new ArgumentNullException(nameof(secretClient));
            //_certificatesClient = certificateClient ?? throw new ArgumentNullException(nameof(certificateClient));
            //_keysClient = keysClient ?? throw new ArgumentNullException(nameof(keysClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }


        public static async Task<AwsSecretsManagerClient> CreateAsync(
            AWSCredentials credentials,
            IOptions<AwsCloudOptions> options,
            ILogger<AwsSecretsManagerClient> logger)
        {

            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(logger);

            var opts = options.Value;
            var secretsConfig = new AmazonSecretsManagerConfig
            {
                MaxErrorRetry = opts.RetryOptions.MaxErrorRetry ?? 3,
                Timeout = opts.TimeoutsOptions.CredentialAcquisitionTimeout
            };

            var certificateConfig = new AmazonCertificateManagerConfig
            {
                MaxErrorRetry = opts.RetryOptions.MaxErrorRetry ?? 3,
                Timeout = opts.TimeoutsOptions.CredentialAcquisitionTimeout
            };

            var keysConfig = new AmazonKeyManagementServiceConfig
            {
                MaxErrorRetry = opts.RetryOptions.MaxErrorRetry ?? 3,
                Timeout = opts.TimeoutsOptions.CredentialAcquisitionTimeout
            };

            if (!string.IsNullOrWhiteSpace(opts.Region))
            {
                secretsConfig.RegionEndpoint = RegionEndpoint.GetBySystemName(opts.Region);
            }

            if (!string.IsNullOrWhiteSpace(opts.ServiceUrl))
            {
                secretsConfig.ServiceURL = opts.ServiceUrl; // دعم البيئات المحلية أو المحاكاة
            }


            var secretClient = new AmazonSecretsManagerClient(credentials, secretsConfig);
            var certificateClient = new AmazonCertificateManagerClient(credentials, certificateConfig);
            var keysClient = new AmazonKeyManagementServiceClient(credentials, keysConfig);

            logger.LogInformation("AwsSecretsManagerClient successfully" +
                " initialized for Region: {Region}", opts.Region);

            return new AwsSecretsManagerClient(secretClient, certificateClient, keysClient, logger);
        }

        /// <summary>
        /// جلب سر بتحديد صريح للـ VersionStage أو VersionId.
        /// </summary>
        public async Task<string?> GetSecretAsync(
            AwsSecretVersionName awsSecretVersionName,
            CancellationToken cancellationToken = default)
        {

            var request = BuildGetSecretValueRequest(awsSecretVersionName);

            try
            {
                var response = await _secretsClient.GetSecretValueAsync(request, cancellationToken).ConfigureAwait(false);

                if (!string.IsNullOrEmpty(response.SecretString))
                {
                    return response.SecretString;
                }

                if (response.SecretBinary is { Length: > 0 } secretBinary)
                {
                    return System.Text.Encoding.UTF8.GetString(secretBinary.ToArray());
                }

                return null;
            }
            catch (AmazonCloud_SecretManager_ResourceNotFoundException ex)
            {
                _logger.LogWarning(ex, "PasswordSecretReference '{SecretId}' was not found in AwsCredentialSourceOptions SecretsManagerOptions Manager. VersionStage: {Stage}, VersionId: {Id}.",
                    awsSecretVersionName.SecretId, awsSecretVersionName.VersionStage ?? "AWSCURRENT", awsSecretVersionName.VersionId ?? "<latest>");
                return null;
            }
            catch (AmazonSecretsManagerException ex)
            {
                _logger.LogError(ex, "AwsCredentialSourceOptions SecretsManagerOptions Manager request failed for secret '{SecretId}'. ErrorCode: {ErrorCode}, StatusCode: {StatusCode}",
                    awsSecretVersionName.SecretId, ex.ErrorCode, ex.StatusCode);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error retrieving secret '{SecretId}' from AwsCredentialSourceOptions SecretsManagerOptions Manager.", awsSecretVersionName.SecretId);
                throw;
            }

        }

        /// <summary>
        /// جلب سر بتحديد صريح للـ VersionStage أو VersionId.
        /// </summary>
        public async Task<byte[]?> GetSecretBytesAsync(
            AwsSecretVersionName awsSecretVersionName,
            CancellationToken cancellationToken = default)
        {

            var request = BuildGetSecretValueRequest(awsSecretVersionName);

            try
            {
                var response = await _secretsClient.GetSecretValueAsync(request, cancellationToken).ConfigureAwait(false);

                if (response.SecretBinary is { Length: > 0 } secretBinary)
                {
                    return secretBinary.ToArray();
                }

                if (!string.IsNullOrEmpty(response.SecretString))
                {
                    return System.Text.Encoding.UTF8.GetBytes(response.SecretString);
                }

                return null;
            }
            catch (AmazonCloud_SecretManager_ResourceNotFoundException ex)
            {
                _logger.LogWarning(ex, "PasswordSecretReference '{SecretId}' was not found in AwsCredentialSourceOptions SecretsManagerOptions Manager. VersionStage: {Stage}, VersionId: {Id}.",
                    awsSecretVersionName.SecretId, awsSecretVersionName.VersionStage ?? "AWSCURRENT", awsSecretVersionName.VersionId ?? "<latest>");
                return null;
            }
            catch (AmazonSecretsManagerException ex)
            {
                _logger.LogError(ex, "AwsCredentialSourceOptions SecretsManagerOptions Manager request failed for secret '{SecretId}'. ErrorCode: {ErrorCode}, StatusCode: {StatusCode}",
                    awsSecretVersionName.SecretId, ex.ErrorCode, ex.StatusCode);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error retrieving secret '{SecretId}' from AwsCredentialSourceOptions SecretsManagerOptions Manager.",
                    awsSecretVersionName.SecretId);
                throw;
            }

        }


        /// <summary>
        /// جلب عدة أسرار بالتوازي وبأقصى درجات الكفاءة مع معالجة الأخطاء الفردية.
        /// </summary>
        public async Task<IReadOnlyDictionary<AwsSecretVersionName, SecretResult>> GetSecretsPerfectAsync(
            IEnumerable<AwsSecretVersionName> awsSecretsVersionsNames,
            int maxDegreeOfParallelism = 10,
            CancellationToken cancellationToken = default)
        {

            ArgumentNullException.ThrowIfNull(awsSecretsVersionsNames);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDegreeOfParallelism);

            // 1. إزالة التكرارات مع الحفاظ على المفتاح الكامل
            var uniqueKeys = awsSecretsVersionsNames
                .DistinctBy(k => (k.SecretId, k.VersionStage, k.VersionId))
                .ToList();

            if (uniqueKeys.Count == 0)
            {
                return ReadOnlyDictionary<AwsSecretVersionName, SecretResult>.Empty;
            }

            // 2. استخدام ConcurrentDictionary لتجميع النتائج بأمان
            var results = new ConcurrentDictionary<AwsSecretVersionName, SecretResult>();

            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxDegreeOfParallelism,
                CancellationToken = cancellationToken
            };

            // 3. التنفيذ المتوازي
            await Parallel.ForEachAsync(uniqueKeys, parallelOptions, async (item, innerCancellationToken) =>
            {
                try
                {
                    // جلب السر (يُفترض أن GetSecretAsync يدعم الإلغاء)
                    var value = await GetSecretAsync(item, innerCancellationToken).ConfigureAwait(false);
                    results[item] = new SecretResult(value);

                    _logger.LogDebug("Successfully fetched secret '{SecretId}' (Stage: {Stage}, Id: {Id})",
                        item.SecretId, item.VersionStage ?? "AWSCURRENT", item.VersionId ?? "latest");
                }

                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    _logger.LogWarning("Operation cancelled while fetching secret '{SecretId}'.", item.SecretId);
                    throw;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Failed to retrieve secret '{SecretId}' in bulk operation.", item.SecretId);
                    results[item] = new SecretResult(ex);
                }
            }).ConfigureAwait(false);

            // 4. حساب الإحصاءات
            var successCount = results.Count(r => r.Value.IsSuccess);
            var failCount = results.Count - successCount;

            _logger.LogInformation("AwsCredentialSourceOptions Parallel secret fetch completed. Success: {SuccessCount}, Failed: {FailCount}, Total: {Total}",
                successCount, failCount, results.Count);

            // 5. التحويل إلى ReadOnlyDictionary بشكل صحيح
            return new ReadOnlyDictionary<AwsSecretVersionName, SecretResult>(results);

        }


        /// <summary>
        /// جلب شهادة رقمية بصيغة Bytes غير متزامنة تماماً (Pure Async).
        /// </summary>
        public async Task<byte[]> FetchCertificateBytesAsync(
            string certificateName,
            string? versionStage = null, CancellationToken ct = default)
        {

            ArgumentException.ThrowIfNullOrEmpty(certificateName);

            try
            {
                _logger.LogDebug("Fetching certificate binary secret '{CertName}' from AwsCredentialSourceOptions SecretsManagerOptions Manager...", certificateName);

                var request = new GetSecretValueRequest
                {
                    SecretId = certificateName,
                    VersionStage = string.IsNullOrWhiteSpace(versionStage) ? "AWSCURRENT" : versionStage
                };

                var response = await _secretsClient.GetSecretValueAsync(request, ct).ConfigureAwait(false);

                if (response.SecretBinary is { Length: > 0 } secretBinary)
                {
                    return secretBinary.ToArray();
                }

                // 2. إذا كان السر نص مشفر بـ Base64
                if (!string.IsNullOrEmpty(response.SecretString))
                {
                    return Convert.FromBase64String(response.SecretString);
                }

                throw new InvalidOperationException($"CertificateSecretReference secret '{certificateName}' contains no binary or base64 payload.");

            }
            catch (AmazonCloud_CertificateManager_ResourceNotFoundException ex)
            {
                _logger.LogError(ex, "CertificateSecretReference '{CertName}' not found in AwsCredentialSourceOptions SecretsManagerOptions Manager.", certificateName);
                throw new SecretProviderException($"CertificateSecretReference '{certificateName}' not found.", ex);
            }
            catch (AmazonCertificateManagerException ex)
            {
                _logger.LogError(ex, "AwsCredentialSourceOptions SecretsManagerOptions Manager request failed for CertificateSecretReference '{CertificateNamd}'. ErrorCode: {ErrorCode}, StatusCode: {StatusCode}",
                    certificateName, ex.ErrorCode, ex.StatusCode);
                throw new AmazonCertificateManagerException($"Failed to retrieve certificate '{certificateName}' from AwsCredentialSourceOptions CertificatesManagerOptions Manager.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to download certificate '{CertName}' from AwsCredentialSourceOptions SecretsManagerOptions Manager.", certificateName);
                throw new Exception($"Error fetching certificate bytes for '{certificateName}'.", ex);
            }

        }

        /// <summary>
        /// تحميل كائن X509Certificate2 كامل مع مفتاح خاص من AwsCredentialSourceOptions SecretsManagerOptions Manager.
        /// </summary>
        public async Task<X509Certificate2> GetCertificateFromBytesAsync(
            AwsSecretVersionName awsSecretVersionName,
            string? password = null,
            CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrEmpty(awsSecretVersionName.SecretId);
            try
            {
                var pkcsBytes = await FetchCertificateBytesAsync(awsSecretVersionName.SecretId, awsSecretVersionName.VersionStage, ct).ConfigureAwait(false);

                // استخدام X509CertificateLoader الحديث والمتوافق مع .NET 9+ / .NET 8
                var certificate = X509CertificateLoader.LoadPkcs12(pkcsBytes, password);

                _logger.LogInformation("CertificateSecretReference '{CertName}' loaded successfully. Subject: {Subject}, Issuer: {Issuer}, Expiry: {Expiry}",
                    awsSecretVersionName.SecretId, certificate.Subject, certificate.Issuer, certificate.NotAfter);

                return certificate;
            }
            catch (CryptographicException ex)
            {
                _logger.LogError(ex, "Cryptographic error loading certificate '{CertName}'. Verification failed.", awsSecretVersionName.SecretId);
                throw new CryptographicException($"Failed to decrypt/load certificate '{awsSecretVersionName.SecretId}'. Verify format and password.", ex);
            }

        }



        private static GetSecretValueRequest BuildGetSecretValueRequest(
            AwsSecretVersionName awsSecretVersionName)
        {

            ArgumentNullException.ThrowIfNull(awsSecretVersionName.SecretId);

            var request = new GetSecretValueRequest
            {
                SecretId = awsSecretVersionName.SecretId
            };

            // إذا لم يُحدد أي إصدار، استخدم المرحلة الافتراضية
            if (string.IsNullOrWhiteSpace(awsSecretVersionName.VersionStage) &&
                string.IsNullOrWhiteSpace(awsSecretVersionName.VersionId))
            {
                request.VersionStage = "AWSCURRENT";
                return request;
            }

            // إذا حُددت المرحلة فقط
            if (!string.IsNullOrWhiteSpace(awsSecretVersionName.VersionStage))
            {
                request.VersionStage = awsSecretVersionName.VersionStage;
            }

            // إذا حُدد المعرّف فقط
            if (!string.IsNullOrWhiteSpace(awsSecretVersionName.VersionId))
            {
                request.VersionId = awsSecretVersionName.VersionId;
            }

            return request;
        }


        public void Dispose()
        {
            if (_disposed)
                return;
            _secretsClient?.Dispose();
            _disposed = true;
        }

    }


}
