
namespace OVIAXON.Infrastructure.Cloud.Amazon
{

    public class AwsCertificatesManagerClient : ICertificatesClient<AwsCertificateKeyVersion>, IDisposable
    {

        private readonly AmazonCertificateManagerClient _certificatesClient;
        private readonly AwsCertificatesManagerOptions _certificatesManagerOptions;
        private readonly ILogger<AwsCertificatesManagerClient> _logger;
        private bool _disposed;


        internal AwsCertificatesManagerClient(
            AmazonCertificateManagerClient certificatesClient,
            AwsCertificatesManagerOptions certificatesManagerOptions,
            ILogger<AwsCertificatesManagerClient> logger)
        {
            ArgumentNullException.ThrowIfNull(certificatesClient);
            ArgumentNullException.ThrowIfNull(certificatesManagerOptions);
            ArgumentNullException.ThrowIfNull(logger);

            _certificatesClient = certificatesClient;
            _certificatesManagerOptions = certificatesManagerOptions;
            _logger = logger;
        }


        // ─── Certificate Operations ─────────────────────────────────────────────────────────────
        // -───────────────────────────────────────────────────────────────────────────────


        /// <summary>
        /// Retrieves a certificate from GoogleCloud Certificate Manager.
        /// </summary>
        public async Task<X509Certificate2?> GetPemCertificateAsync(
            AwsCertificateName awsCertificateName,
            CancellationToken ct = default)
        {

            ArgumentException.ThrowIfNullOrWhiteSpace(awsCertificateName.CertificateIdOrGuidOrArn);
            ArgumentException.ThrowIfNullOrWhiteSpace(awsCertificateName.AccountId);

            var certificateFullName = new AmazonCertificateManagerRequest(
                awsCertificateName.ProjectId,
                awsCertificateName.LocationId ?? "global",
                awsCertificateName.CertificateId);

            try
            {
                var certificate = await _certificatesClient.GetCertificateAsync(
                    certificateFullName, cancellationToken: ct).ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(certificate.SelfManaged.PemCertificate))
                {
                    _logger.LogWarning("Certificate from secret '{CertificateId}' is empty.", awsCertificateName.CertificateId);
                    return null;
                }

                _logger.LogInformation("Loading X509 certificate from PEM data for '{CertificateId}'.", awsCertificateName.CertificateId);

                if (IsPemCertificateTextContainsPrivateKey(certificate.SelfManaged.PemCertificate))
                {
                    _logger.LogWarning("The PEM certificate for '{CertificateId}' contains a private key, but no password was provided. Attempting to load without password.", awsCertificateName.CertificateId);
                    return X509Certificate2.CreateFromPem(certificate.SelfManaged.PemCertificate, certificate.SelfManaged.PemCertificate);
                }
                else
                {
                    _logger.LogInformation("Loading PEM certificate for '{CertificateId}' with provided private key password.", awsCertificateName.CertificateId);
                    return X509Certificate2.CreateFromPem(certificate.SelfManaged.PemCertificate);
                }


            }
            catch (RpcException ex) when (ex.Status.StatusCode == StatusCode.NotFound)
            {
                _logger.LogWarning("PEM Certificate '{CertificateId}' not found in Certificate Manager.", awsCertificateName.CertificateId);
                return null;
            }
            catch (RpcException ex) when (ex.Status.StatusCode is StatusCode.PermissionDenied or StatusCode.Unauthenticated)
            {
                _logger.LogWarning(ex, "SecretAccessOptions denied to certificate from secret '{CertificateId}'.", awsCertificateName.CertificateId);
                throw new SecretProviderException($"SecretAccessOptions denied to secret '{awsCertificateName.CertificateId}'.", ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error retrieving PEM certificate '{CertificateId}' from Certificate Manager.", awsCertificateName.CertificateId);
                throw new SecretProviderException($"Error retrieving PEM certificate '{awsCertificateName.CertificateId}' from Certificate Manager.", ex);
            }

        }


        public async Task<X509Certificate2Collection?> GetPemCertificatesCollectionAsync(
            GoogleCertificateName googleCertificateKeyVersion,
            CancellationToken ct = default)
        {

            ArgumentException.ThrowIfNullOrWhiteSpace(googleCertificateKeyVersion.CertificateId);
            ArgumentException.ThrowIfNullOrWhiteSpace(googleCertificateKeyVersion.ProjectId);

            var certificateFullName = new CertificateName(
                googleCertificateKeyVersion.ProjectId,
                googleCertificateKeyVersion.LocationId ?? "global",
                googleCertificateKeyVersion.CertificateId);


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
                _logger.LogWarning("PEM Certificate '{CertificateId}' not found in Certificate Manager.", googleCertificateKeyVersion.CertificateId);
                return null;
            }
            catch (RpcException ex) when (ex.Status.StatusCode is StatusCode.PermissionDenied or StatusCode.Unauthenticated)
            {
                _logger.LogWarning(ex, "SecretAccessOptions denied to certificate from secret '{CertificateId}'.", googleCertificateKeyVersion.CertificateId);
                throw new SecretProviderException($"SecretAccessOptions denied to secret '{googleCertificateKeyVersion.CertificateId}'.", ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error retrieving PEM certificate '{CertificateId}' from Certificate Manager.", googleCertificateKeyVersion.CertificateId);
                throw new SecretProviderException($"Error retrieving PEM certificate '{googleCertificateKeyVersion.CertificateId}' from Certificate Manager.", ex);
            }


        }



        // ─── PERFECT GET COLLECTIONS ────────────────────────────────────────────────────────────────────

        public async Task<IReadOnlyDictionary<GoogleCertificateKeyVersion, CertificateResult>> GetPemCertificatesPerfectAsync(
            IEnumerable<GoogleCertificateKeyVersion> googleCertificateKeysVersions,
            int maxDegreeOfParallelism = 10,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(googleCertificateKeysVersions);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDegreeOfParallelism);

            // 1. إزالة التكرارات مع الحفاظ على المفتاح الكامل
            var uniqueKeys = googleCertificateKeysVersions
                .DistinctBy(k => (k.CertificateId, k.VersionId))
                .ToArray();

            if (uniqueKeys.Length == 0)
                return ReadOnlyDictionary<GoogleCertificateKeyVersion, CertificateResult>.Empty;

            // 2. استخدام ConcurrentDictionary لتجميع النتائج بأمان
            var results = new ConcurrentDictionary<GoogleCertificateKeyVersion, CertificateResult>();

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
                        "Successfully fetched GoogleCloud certificate '{CertificateId}' (VersionId: {VersionId})",
                        item.CertificateId,
                        item.VersionId ?? GoogleSecretVersionAliases.Latest);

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
            return new ReadOnlyDictionary<GoogleCertificateKeyVersion, CertificateResult>(results);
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



        public void Dispose()
        {
            if (_disposed)
                return;
            _certificatesClient?.Dispose();
            _disposed = true;
        }

    }


}