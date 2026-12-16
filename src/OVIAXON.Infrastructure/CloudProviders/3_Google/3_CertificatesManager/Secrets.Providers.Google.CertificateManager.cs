using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Domain.Secrets.Providers.GoogleCloud.CertificatesManager
{

    /// <summary>
    /// Exception thrown when GoogleCloud SecretReference Manager configuration is invalid.
    /// </summary>
    public sealed class GoogleCertificateManagerConfigurationException : Exception
    {
        public GoogleCertificateManagerConfigurationException(string message) : base(message) { }
        public GoogleCertificateManagerConfigurationException(string message, Exception innerException) : base(message, innerException) { }
    }


    /// <summary>
    /// Factory responsible for creating instances of <see cref="ISecretClient"/>
    /// for GoogleCloud SecretReference Manager service.
    /// </summary>
    public class GoogleCertificateManagerClientFactory
    {
        /// <summary>
        /// Creates a new instance of <see cref="ISecretClient"/> for GoogleCloud SecretReference Manager.
        /// </summary>
        /// <param name="credential">The GoogleCloud credential to use.</param>
        /// <param name="googleCloudOptions">The GoogleCloud Cloud configuration options.</param>
        /// <param name="logger">Logger for diagnostics.</param>
        /// <returns>An initialized <see cref="ISecretClient"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when any required argument is null.</exception>
        /// <exception cref="GoogleCertificateManagerConfigurationException">Thrown when configuration is invalid.</exception>

        public static ICertificatesClient<GoogleCertificateName> Create(
            GoogleCredential credential,
            IOptions<GoogleCloudOptions> googleCloudOptions,
            ILoggerFactory loggerFactory)
        {

            ArgumentNullException.ThrowIfNull(credential);
            ArgumentNullException.ThrowIfNull(googleCloudOptions);
            ArgumentNullException.ThrowIfNull(loggerFactory);
            ArgumentNullException.ThrowIfNull(googleCloudOptions.Value?.ServicesManagers.CertificatesManagerOptions);

            var rootOptions = googleCloudOptions.Value;
            var certificateOptions = rootOptions.ServicesManagers.CertificatesManagerOptions;

            var certificateClientFactoryLogger = loggerFactory.CreateLogger<GoogleCertificateManagerClientFactory>();
            var certificateClientLogger = loggerFactory.CreateLogger<GoogleCertificateManagerSecretClient>();

            // Validate general and SecretReference Manager options.
            ValidateConfiguration(rootOptions, certificateOptions, certificateClientFactoryLogger);

            // BuildConnectionString the underlying GoogleCloud Certificate Manager client.
            var certificateClient = BuildCertificateManagerServiceClient(credential, certificateOptions, rootOptions, certificateClientFactoryLogger);

            // Create and return the concrete client adapter.
            return new GoogleCertificateManagerSecretClient(certificateClient, certificateOptions, certificateClientLogger);
        
        }


        private static void ValidateConfiguration(
            GoogleCloudOptions rootOptions,
            GoogleCertificatesManagerOptions certificateOptions,
            ILogger logger)
        {
            // Basic enabled checks
            if (!rootOptions.Enabled)
            {
                logger.LogError("GoogleCloud Cloud integration is disabled in configuration.");
                throw new GoogleCertificateManagerConfigurationException("GoogleCloud Cloud integration is disabled in configuration.");
            }

            if (!certificateOptions.Enabled)
            {
                logger.LogError("GoogleCloud Certificate Manager is disabled in configuration.");
                throw new GoogleCertificateManagerConfigurationException("GoogleCloud Certificate Manager is disabled in configuration.");
            }

            // Detailed validation using the centralized validator
            var errors = new List<string>();
            GoogleOptionsValidator.ValidateCertificatesManager(certificateOptions, rootOptions, errors);

            if (errors.Count > 0)
            {
                var errorMessage = string.Join(System.Environment.NewLine, errors);
                logger.LogError("GoogleCloud Certificate Manager configuration validation failed:{NewLine}{Errors}", System.Environment.NewLine, errorMessage);
                throw new GoogleCertificateManagerConfigurationException(
                    $"GoogleCloud Certificate Manager configuration validation failed:{System.Environment.NewLine}{errorMessage}");
            }

        }


        private static CertificateManagerClient BuildCertificateManagerServiceClient(
            GoogleCredential credential,
            GoogleCertificatesManagerOptions certificateOptions,
            GoogleCloudOptions rootOptions,
            ILogger logger)
        {
            var builder = new CertificateManagerClientBuilder
            {
                Credential = credential
            };

            // Configure custom endpoint if provided
            if (!string.IsNullOrWhiteSpace(certificateOptions.Endpoint))
            {
                // The validator already ensures this is safe, but we keep a defensive check
                if (!certificateOptions.AllowCustomEndpoint)
                {
                    logger.LogError("A custom GoogleCloud Certificate Manager endpoint was configured, but custom endpoints are disabled.");
                    throw new GoogleCertificateManagerConfigurationException(
                        "A custom GoogleCloud Certificate Manager endpoint was configured, but custom endpoints are disabled.");
                }

                builder.Endpoint = certificateOptions.Endpoint;
                logger.LogInformation("Using custom GoogleCloud Certificate Manager endpoint: {ServiceEndpointOptions}", certificateOptions.Endpoint);
            }

            logger.LogInformation(
                "Building GoogleCloud Certificate Manager client for project {ManagerProjectId} (location: {ManagerLocation}).",
                certificateOptions.ProjectId ?? rootOptions.DefaultsOptions?.ProjectId,
                certificateOptions.Location ?? "global");

            return builder.Build();

        }

    }


    /// <summary>
    /// Concrete implementation of <see cref="ISecretClient"/> using GoogleCloud SecretReference Manager.
    /// </summary>
    public sealed class GoogleCertificateManagerSecretClient : ICertificatesClient<GoogleCertificateName>
    {
        private readonly CertificateManagerClient _certificateClient;
        private readonly GoogleCertificatesManagerOptions _certificateManagerOptions;
        private readonly ILogger<GoogleCertificateManagerSecretClient> _logger;

        
        internal GoogleCertificateManagerSecretClient(
            CertificateManagerClient certificateClient,
            GoogleCertificatesManagerOptions certificateManagerOptions,
            ILogger<GoogleCertificateManagerSecretClient> certificateLogger)
        {
            ArgumentNullException.ThrowIfNull(certificateClient);
            ArgumentNullException.ThrowIfNull(certificateManagerOptions);
            ArgumentNullException.ThrowIfNull(certificateLogger);

            _certificateClient = certificateClient;
            _certificateManagerOptions = certificateManagerOptions;
            _logger = certificateLogger;
        }




        // ─── Certificate Operations ─────────────────────────────────────────────────────────────
        // -───────────────────────────────────────────────────────────────────────────────


        /// <summary>
        /// Retrieves a certificate from GoogleCloud Certificate Manager.
        /// </summary>
        public async Task<X509Certificate2?> GetPemCertificateAsync(
            GoogleCertificateName googleCertificateName,
            CancellationToken ct = default)
        {

            ArgumentException.ThrowIfNullOrWhiteSpace(googleCertificateName.CertificateId);
            ArgumentException.ThrowIfNullOrWhiteSpace(googleCertificateName.ProjectId);

            var certificateFullName = new CertificateName(
                googleCertificateName.ProjectId,
                googleCertificateName.LocationId ?? "global",
                googleCertificateName.CertificateId);

            try
            {
                var certificate = await _certificateClient.GetCertificateAsync(
                    certificateFullName, cancellationToken: ct).ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(certificate.SelfManaged.PemCertificate))
                {
                    _logger.LogWarning("Certificate from secret '{CertificateId}' is empty.", googleCertificateName.CertificateId);
                    return null;
                }

                _logger.LogInformation("Loading X509 certificate from PEM data for '{CertificateId}'.", googleCertificateName.CertificateId);

                if (IsPemCertificateTextContainsPrivateKey(certificate.SelfManaged.PemCertificate))
                {
                    _logger.LogWarning("The PEM certificate for '{CertificateId}' contains a private key, but no password was provided. Attempting to load without password.", googleCertificateName.CertificateId);
                    return X509Certificate2.CreateFromPem(certificate.SelfManaged.PemCertificate, certificate.SelfManaged.PemCertificate);
                }
                else
                {
                    _logger.LogInformation("Loading PEM certificate for '{CertificateId}' with provided private key password.", googleCertificateName.CertificateId);
                    return X509Certificate2.CreateFromPem(certificate.SelfManaged.PemCertificate);
                }


            }
            catch (RpcException ex) when (ex.Status.StatusCode == StatusCode.NotFound)
            {
                _logger.LogWarning("PEM Certificate '{CertificateId}' not found in Certificate Manager.", googleCertificateName.CertificateId);
                return null;
            }
            catch (RpcException ex) when (ex.Status.StatusCode is StatusCode.PermissionDenied or StatusCode.Unauthenticated)
            {
                _logger.LogWarning(ex, "SecretAccessOptions denied to certificate from secret '{CertificateId}'.", googleCertificateName.CertificateId);
                throw new SecretProviderException($"SecretAccessOptions denied to secret '{googleCertificateName.CertificateId}'.", ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error retrieving PEM certificate '{CertificateId}' from Certificate Manager.", googleCertificateName.CertificateId);
                throw new SecretProviderException($"Error retrieving PEM certificate '{googleCertificateName.CertificateId}' from Certificate Manager.", ex);
            }

        }


        public async Task<X509Certificate2Collection?> GetPemCertificatesCollectionAsync(
            GoogleCertificateName googleCertificateName,
            CancellationToken ct = default)
        {

            ArgumentException.ThrowIfNullOrWhiteSpace(googleCertificateName.CertificateId);
            ArgumentException.ThrowIfNullOrWhiteSpace(googleCertificateName.ProjectId);

            var certificateFullName = new CertificateName(
                googleCertificateName.ProjectId,
                googleCertificateName.LocationId ?? "global",
                googleCertificateName.CertificateId);


            try
            {
                var certificate = await _certificateClient.GetCertificateAsync(
                    certificateFullName, cancellationToken: ct).ConfigureAwait(false);

                if (string.IsNullOrEmpty(certificate.SelfManaged.PemCertificate))
                    return null;

                X509Certificate2Collection certificatesCollection = new X509Certificate2Collection();
                return certificatesCollection.LoadWithPrivateKeys(certificate.SelfManaged.PemCertificate);
            }
            catch (RpcException ex) when (ex.Status.StatusCode == StatusCode.NotFound)
            {
                _logger.LogWarning("PEM Certificate '{CertificateId}' not found in Certificate Manager.", googleCertificateName.CertificateId);
                return null;
            }
            catch (RpcException ex) when (ex.Status.StatusCode is StatusCode.PermissionDenied or StatusCode.Unauthenticated)
            {
                _logger.LogWarning(ex, "SecretAccessOptions denied to certificate from secret '{CertificateId}'.", googleCertificateName.CertificateId);
                throw new SecretProviderException($"SecretAccessOptions denied to secret '{googleCertificateName.CertificateId}'.", ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error retrieving PEM certificate '{CertificateId}' from Certificate Manager.", googleCertificateName.CertificateId);
                throw new SecretProviderException($"Error retrieving PEM certificate '{googleCertificateName.CertificateId}' from Certificate Manager.", ex);
            }


        }



        // ─── PERFECT GET COLLECTIONS ────────────────────────────────────────────────────────────────────

        public async Task<IReadOnlyDictionary<GoogleCertificateName, CertificateResult>> GetPemCertificatesPerfectAsync(
            IEnumerable<GoogleCertificateName> googleCertificatesNames,
            int maxDegreeOfParallelism = 10,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(googleCertificatesNames);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDegreeOfParallelism);

            // 1. إزالة التكرارات مع الحفاظ على المفتاح الكامل
            var uniqueKeys = googleCertificatesNames
                .DistinctBy(cert => (cert.ToResourceName()))
                .ToArray();

            if (uniqueKeys.Length == 0)
                return ReadOnlyDictionary<GoogleCertificateName, CertificateResult>.Empty;

            // 2. استخدام ConcurrentDictionary لتجميع النتائج بأمان
            var results = new ConcurrentDictionary<GoogleCertificateName, CertificateResult>();

            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxDegreeOfParallelism,
                CancellationToken = ct
            };

            // 3. التنفيذ المتوازي
            await Parallel.ForEachAsync(uniqueKeys, parallelOptions, async (item, innerCancellationToken) =>
            {
                try
                {
                    var value = await GetPemCertificateAsync(item, innerCancellationToken).ConfigureAwait(false);
                    results[item] = new CertificateResult(value);
                    _logger.LogTrace(
                        "Successfully fetched GoogleCloud ToResourceName '{ResourceName}'",
                        item.ToResourceName());

                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(
                        ex,
                        "Failed to retrieve GoogleCloud certificate '{CertificateId}'.",
                        item.CertificateId);
                    results[item] = new CertificateResult(ex);
                }

            }).ConfigureAwait(false);

            // 4. حساب الإحصاءات
            var successCount = results.Count(r => r.Value.IsSuccess);
            var failCount = results.Count - successCount;

            _logger.LogInformation(
                "GoogleCloud Parallel certificate fetch completed. Success: {SuccessCount}, Failed: {FailCount}, Total: {Total}",
                successCount, failCount, results.Count);

            // 5. التحويل إلى ReadOnlyDictionary بشكل صحيح
            return new ReadOnlyDictionary<GoogleCertificateName, CertificateResult>(results);
        }




        // ======================================== PRIVATE HELPERS ========================================= //


        /// <summary>
        /// يفحص إذا كان نص PEM يحتوي على Block خاص بمفتاح خاص (RFC 7468 compliant).
        /// Zero-allocation: يعمل بالكامل على Span/Range بدون أي تخصيص على الـ Heap.
        /// </summary>
        public static bool IsPemCertificateTextContainsPrivateKey(ReadOnlySpan<char> certificateTextContext)
        {
            ReadOnlySpan<char> remaining = certificateTextContext;

            while (PemEncoding.TryFind(remaining, out PemFields fields))
            {
                ReadOnlySpan<char> label = remaining[fields.Label];

                if (label.SequenceEqual("PRIVATE KEY")
                    || label.SequenceEqual("RSA PRIVATE KEY")
                    || label.SequenceEqual("EC PRIVATE KEY")
                    || label.SequenceEqual("ENCRYPTED PRIVATE KEY"))
                {
                    return true;
                }

                remaining = remaining[fields.Location.End..];
            }

            return false;
        }

    }


}
