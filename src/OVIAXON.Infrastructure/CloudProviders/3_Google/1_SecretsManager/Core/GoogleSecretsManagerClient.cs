
using SixLabors.ImageSharp.Drawing;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    /// <summary>
    /// Concrete implementation of <see cref="ISecretClient"/> using GoogleCloud SecretReference Manager.
    /// </summary>
    internal class GoogleSecretsManagerClient : ISecretsClient<GoogleSecretVersionName>, IDisposable
    {

        private readonly SecretManagerServiceClient _secretClient;
        private readonly GoogleSecretsManagerOptions _secretManagerOptions;
        private readonly ILogger<GoogleSecretsManagerClient> _logger;
        private bool _disposed;

        internal GoogleSecretsManagerClient(
            SecretManagerServiceClient secretClient,
            GoogleSecretsManagerOptions secretManagerOptions,
            ILogger<GoogleSecretsManagerClient> secretLogger)
        {
            ArgumentNullException.ThrowIfNull(secretClient);
            ArgumentNullException.ThrowIfNull(secretManagerOptions);
            ArgumentNullException.ThrowIfNull(secretLogger);

            _secretClient = secretClient;
            _secretManagerOptions = secretManagerOptions;
            _logger = secretLogger;
        }


        // ─── SECRET Retrieval ────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Retrieves a secret value as a string from GoogleCloud Secret Manager.
        /// </summary>
        /// <param name="secretVersionName">The key and version details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The 'string' secret value, or null if not found.</returns>
        public async Task<string?> GetSecretAsync(
            GoogleSecretVersionName secretVersionName,
            CancellationToken cancellationToken = default)
        {

            Validate(secretVersionName);
            var versionName = secretVersionName.ToOfficialSecretVersionName();

            try
            {
                var response = await _secretClient.AccessSecretVersionAsync(versionName,
                    cancellationToken: cancellationToken).ConfigureAwait(false);
                return response.Payload?.Data?.ToStringUtf8();

            }
            catch (RpcException ex) when (ex.Status.StatusCode == StatusCode.NotFound)
            {
                _logger.LogWarning(
                    "SecretReference '{SecretId}' (VersionId: {VersionId}) not found.",
                    secretVersionName.SecretId,
                    secretVersionName.VersionId);
                return null;
            }
            catch (RpcException ex) when (
                ex.Status.StatusCode is StatusCode.PermissionDenied or StatusCode.Unauthenticated)
            {
                _logger.LogWarning(ex, "SecretAccessOptions denied to secret '{SecretId}'.", secretVersionName.SecretId);
                throw new SecretProviderException(
                    $"SecretAccessOptions denied to secret '{secretVersionName.SecretId}'.",
                    ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error retrieving secret '{SecretId}'.",
                    secretVersionName.SecretId);
                throw new SecretProviderException(
                    $"Unexpected error retrieving secret '{secretVersionName.SecretId}'.",
                    ex);

            }

        }


        /// <summary>
        /// Retrieves a secret value as bytes from GoogleCloud SecretReference Manager.
        /// </summary>
        /// <param name="secretVersionName">The key and version details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The secret bytes, or null if not found.</returns>
        public async Task<byte[]?> GetSecretBytesAsync(
            GoogleSecretVersionName secretVersionName,
            CancellationToken cancellationToken = default)
        {

            Validate(secretVersionName);
            ThrowIfDisposed();
            var versionName = new SecretVersionName(
                secretVersionName.ProjectId,
                secretVersionName.SecretId,
                secretVersionName.VersionId ?? GoogleSecretVersionAliases.Latest);

            try
            {
                
                var response = await _secretClient.AccessSecretVersionAsync(versionName,
                    cancellationToken: cancellationToken).ConfigureAwait(false);
                return response.Payload?.Data?.ToByteArray();

            }
            catch (RpcException ex) when (ex.Status.StatusCode == StatusCode.NotFound)
            {
                _logger.LogWarning(
                    "SecretReference '{SecretId}' (VersionId: {VersionId}) not found.",
                    secretVersionName.SecretId,
                    secretVersionName.VersionId ?? GoogleSecretVersionAliases.Latest);
                return null;
            }
            catch (RpcException ex) when (
                ex.Status.StatusCode is StatusCode.PermissionDenied or StatusCode.Unauthenticated)
            {
                _logger.LogWarning(ex, "SecretAccessOptions denied to secret '{SecretId}'.", secretVersionName.SecretId);
                throw new SecretProviderException(
                    $"SecretAccessOptions denied to secret '{secretVersionName.SecretId}'.",
                    ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error retrieving secret '{SecretId}'.",
                    secretVersionName.SecretId);
                throw new SecretProviderException(
                    $"Unexpected error retrieving secret '{secretVersionName.SecretId}'.",
                    ex);
            }

        }





        // =============================== CERTIFICATES BY SECRET CLIENT ====================================

        // ─── PKCS#12 ────────────────────────────────────────────────────────────────────

        public async Task<X509Certificate2?> GetPkcs12CertificateAsync(
            GoogleSecretVersionName secretVersionName,
            string? password = null,
            X509KeyStorageFlags x509KeyStorageFlags = X509KeyStorageFlags.EphemeralKeySet,
            CancellationToken ct = default)
        {

            var bytes = await GetSecretBytesAsync(secretVersionName, ct).ConfigureAwait(false);
            if (bytes is null || bytes.Length == 0)
            {
                _logger.LogWarning("Certificate secret '{SecretId}' is empty.", secretVersionName.SecretId);
                return null;
            }

            _logger.LogInformation("Loading X509 certificatesCollection from PKCS#12 data for '{SecretId}'.", secretVersionName.SecretId);

            try
            {
                return X509CertificateLoader.LoadPkcs12(bytes, password, x509KeyStorageFlags);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            { 
                throw ProviderException($"Failed to load PKCS#12 certificate from secret '{secretVersionName.SecretId}'.", ex);
            }


        }

        public async Task<X509Certificate2Collection?> GetPkcs12CertificatesCollectionAsync(
            GoogleSecretVersionName secretVersionName,
            string? password = null,
            X509KeyStorageFlags x509KeyStorageFlags = X509KeyStorageFlags.EphemeralKeySet,
            CancellationToken ct = default)
        {

            var bytes = await GetSecretBytesAsync(secretVersionName, ct).ConfigureAwait(false);
            if (bytes is null || bytes.Length == 0)
            {
                _logger.LogWarning("Certificate secret '{SecretId}' is empty.", secretVersionName.SecretId);
                return null;
            }

            _logger.LogInformation("Loading X509 certificatesCollection from PKCS#12 data for '{SecretId}'.", secretVersionName.SecretId);

            try
            {
                return X509CertificateLoader.LoadPkcs12Collection(bytes, password, x509KeyStorageFlags);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to load PKCS#12 certificate collection from secret '{secretVersionName.SecretId}'.", ex);
            }

        }


        

        /// <summary>
        /// Retrieves a collection of X509 certificatesCollection from a PEM-encoded secret.
        /// Optionally accepts a list of private key PEM strings to pair with certificatesCollection.
        /// </summary>
        /// <param name="googleSecretKeyVersion">SecretId version details.</param>
        /// <param name="privateKeys">
        /// Optional list of private key PEM strings. If not provided, keys are extracted from the secret itself.
        /// </param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A collection of certificatesCollection, or null if secret is empty or not found.</returns>
        public async Task<X509Certificate2Collection?> GetPemCertificatesCollectionAsync(
            GoogleSecretVersionName secretVersionName,
            CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secretVersionName.SecretId);
            ArgumentException.ThrowIfNullOrWhiteSpace(secretVersionName.ProjectId);

            var versionName = new SecretVersionName(
                secretVersionName.ProjectId,
                secretVersionName.SecretId,
                secretVersionName.VersionId ?? GoogleSecretVersionAliases.Latest);

            try
            {
                var response = await _secretClient.AccessSecretVersionAsync(
                    versionName, cancellationToken: ct).ConfigureAwait(false);

                var pemCertificatesText = response.Payload.Data.ToStringUtf8();
                if (string.IsNullOrWhiteSpace(pemCertificatesText))
                {
                    _logger.LogWarning("CertificatesManagerOptions from secret '{SecretId}' is empty.", secretVersionName.SecretId);
                    return null;
                }

                _logger.LogInformation("Loading X509 certificatesCollection from PEM data for '{SecretId}'.", secretVersionName.SecretId);
                X509Certificate2Collection certificate2Collection = new X509Certificate2Collection();
                return certificate2Collection.LoadWithPrivateKeys(pemCertificatesText);
            }
            catch (RpcException ex) when (ex.Status.StatusCode == StatusCode.NotFound)
            {
                _logger.LogWarning(
                    "CertificatesManagerOptions from secret '{SecretId}' (VersionId: {VersionId}) not found.",
                    secretVersionName.SecretId,
                    secretVersionName.VersionId ?? GoogleSecretVersionAliases.Latest);
                return null;
            }
            catch (RpcException ex) when (
                ex.Status.StatusCode is StatusCode.PermissionDenied or StatusCode.Unauthenticated)
            {
                _logger.LogWarning(ex, "SecretAccessOptions denied to certificates from secret '{SecretId}'.", secretVersionName.SecretId);
                throw new SecretProviderException(
                    $"SecretAccessOptions denied to secret '{secretVersionName.SecretId}'.",
                    ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Failed to load certificatesCollection collection from PEM for '{SecretId}'.", secretVersionName.SecretId);
                throw new SecretProviderException($"Failed to load certificate collection from secret '{secretVersionName.SecretId}'.", ex);
            }

        }



        // =========================================================================================== //

        // ─── PERFECT GET COLLECTIONS ────────────────────────────────────────────────────────────────────

        // CertificatesManagerOptions :
        public async Task<IReadOnlyDictionary<GoogleSecretVersionName, CertificateResult>> GetPemCertificatesPerfectAsync(
            IEnumerable<GoogleSecretVersionName> GoogleSecretsKeysVersionsNames,
            int maxDegreeOfParallelism = 10,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(GoogleSecretsKeysVersionsNames);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDegreeOfParallelism);

            var uniqueKeys = GoogleSecretsKeysVersionsNames
                .DistinctBy(k => (k.ToResourceName()))
                .ToArray();

            if (uniqueKeys.Length == 0)
                return ReadOnlyDictionary<GoogleSecretVersionName, CertificateResult>.Empty;

            var results = new ConcurrentDictionary<GoogleSecretVersionName, CertificateResult>();
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxDegreeOfParallelism,
                CancellationToken = ct
            };

            await Parallel.ForEachAsync(uniqueKeys, parallelOptions, async (item, innerCt) =>
            {
                try
                {
                    var cert = await GetPemCertificateAsync(item, innerCt).ConfigureAwait(false);
                    results[item] = new CertificateResult(cert);
                    _logger.LogTrace("Successfully fetched PEM certificate for googleSecretsKeysVersionsNames '{SecretId}' (VersionId: {VersionId})",
                        item.SecretId, item.VersionId ?? GoogleSecretVersionAliases.Latest);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Failed to retrieve PEM certificate for googleSecretsKeysVersionsNames '{SecretId}' in bulk operation.", item.SecretId);
                    results[item] = new CertificateResult(ex);
                }
            }).ConfigureAwait(false);

            var successCount = results.Count(r => r.Value.IsSuccess);
            var failCount = results.Count - successCount;

            _logger.LogInformation("GoogleCloud Parallel PEM certificate fetch completed. Success: {SuccessCount}, Failed: {FailCount}, Total: {Total}",
                successCount, failCount, results.Count);

            return new ReadOnlyDictionary<GoogleSecretVersionName, CertificateResult>(results);
        }


        public async Task<IReadOnlyDictionary<GoogleSecretVersionName, CertificateResult>> GetPkcs12CertificatesPerfectAsync(
            IEnumerable<GoogleSecretVersionName> GoogleSecretsKeysVersionsNames,
            string? password = null,
            int maxDegreeOfParallelism = 10,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(GoogleSecretsKeysVersionsNames);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDegreeOfParallelism);

            var uniqueKeys = GoogleSecretsKeysVersionsNames
                .DistinctBy(k => (k.ToResourceName()))
                .ToArray();

            if (uniqueKeys.Length == 0)
                return ReadOnlyDictionary<GoogleSecretVersionName, CertificateResult>.Empty;

            var results = new ConcurrentDictionary<GoogleSecretVersionName, CertificateResult>();
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxDegreeOfParallelism,
                CancellationToken = ct
            };

            await Parallel.ForEachAsync(uniqueKeys, parallelOptions, async (item, innerCt) =>
            {
                try
                {
                    var cert = await GetPkcs12CertificateAsync(item, password, ct: innerCt).ConfigureAwait(false);
                    results[item] = new CertificateResult(cert);
                    _logger.LogTrace("Successfully fetched PKCS#12 certificate for googleSecretsKeysVersionsNames '{SecretId}' (VersionId: {VersionId})",
                        item.SecretId, item.VersionId ?? GoogleSecretVersionAliases.Latest);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Failed to retrieve PKCS#12 certificate for googleSecretsKeysVersionsNames '{SecretId}' in bulk operation.", item.SecretId);
                    results[item] = new CertificateResult(ex);
                }
            }).ConfigureAwait(false);

            var successCount = results.Count(r => r.Value.IsSuccess);
            var failCount = results.Count - successCount;

            _logger.LogInformation("GoogleCloud Parallel PKCS#12 certificate fetch completed. Success: {SuccessCount}, Failed: {FailCount}, Total: {Total}",
                successCount, failCount, results.Count);

            return new ReadOnlyDictionary<GoogleSecretVersionName, CertificateResult>(results);
        }





























        // ─────────────────────────────────────────────────────────────────────────────────────────
        //  GET
        // ─────────────────────────────────────────────────────────────────────────────────────────


        public async Task<IReadOnlyDictionary<GoogleSecretVersionName, SecretResult>> GetSecretsPerfectAsync(
            IEnumerable<GoogleSecretVersionName> secretsNames,
            int maxDegreeOfParallelism = 10,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(secretsNames);
            ValidateParallelism(maxDegreeOfParallelism);
            ThrowIfDisposed();
            

            GoogleSecretVersionName[] uniqueNames = secretsNames.Distinct().ToArray();
            if (uniqueNames.Length == 0)
                return new ReadOnlyDictionary<GoogleSecretVersionName, SecretResult>(new Dictionary<GoogleSecretVersionName, SecretResult>());

            ConcurrentDictionary<GoogleSecretVersionName, SecretResult> results = new();
            ParallelOptions options = new() { MaxDegreeOfParallelism = maxDegreeOfParallelism, CancellationToken = cancellationToken };

            await Parallel.ForEachAsync(uniqueNames, options, async (item, ct) =>
            {
                try
                {
                    string? value = await GetSecretAsync(item, ct).ConfigureAwait(false);
                    results[item] = new SecretResult(value);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Bulk Google Secret Manager retrieval failed for {SecretId}.", item.SecretId);
                    results[item] = new SecretResult(ex);
                }
            }).ConfigureAwait(false);

            var ok = results.Count(r => r.Value.IsSuccess);
            _logger.LogInformation("GoogleCloud bulk secret fetch: OK={Ok}, Failed={Fail}, Total={Total}",
                ok, results.Count - ok, results.Count);

            return new ReadOnlyDictionary<GoogleSecretVersionName, SecretResult>(results);
        }

        // ─────────────────────────────────────────────────────────────────────────────────────────
        //  SET / CREATE / MUTATE
        // ─────────────────────────────────────────────────────────────────────────────────────────

        public async Task<GoogleSecretVersionName> SetSecretAsync(
            GoogleSecretVersionName secretVersionName,
            string secretValue,
            SecretProperties? properties = null,
            CancellationToken cancellationToken = default)
        {
            
            Validate(secretVersionName);
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrWhiteSpace(secretValue);
            ArgumentNullException.ThrowIfNull(properties);

            var secretResource = BuildSecretName(secretVersionName);

            
            // 1) Ensure the secret container exists (create if missing).
            try
            {
                var secret = new Secret();
                if (properties?.Tags is { Count: > 0 })
                    foreach (var kv in properties.Tags) secret.Labels[kv.Key] = kv.Value;

                if (properties?.ExpiresOn is DateTimeOffset exp)
                    secret.ExpireTime = Timestamp.FromDateTimeOffset(exp.ToUniversalTime());

                var request = new Google_Cloud_SecretManager_V1_CreateSecretRequest
                {
                    Parent = secretVersionName.ToParentResourceName(),
                    SecretId = secretVersionName.SecretId,
                    Secret = secret
                };
                await _secretClient.CreateSecretAsync(request, cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("Created secret container {Resource}.", secretResource);

            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.AlreadyExists)
            {
                _logger.LogDebug("Secret container {Resource} already exists, adding new version.", secretResource);
            }

            // 2) Add a new version carrying the value.
            var payload = new SecretPayload
            {
                Data = ByteString.CopyFromUtf8(secretValue)
            };
            var addReq = new AddSecretVersionRequest
            {
                Parent = secretVersionName.ToParentResourceName(),
                Payload = payload
            };
            var ver = await _secretClient.AddSecretVersionAsync(addReq, cancellationToken).ConfigureAwait(false);
            _logger.LogInformation("Added new version {Version} for {Resource}.", ver.Name, secretResource);

            return BuildSecretVersionName(ver);
            
        }

        // ─────────────────────────────────────────────────────────────────────────────────────────
        //  SOFT DELETE / RECOVERY
        // ─────────────────────────────────────────────────────────────────────────────────────────

        // Done
        public async Task DeleteSecretAsync(
            GoogleSecretName secretName, // استخدام Type الصحيح لحذف السر كاملاً
            bool purgeImmediately = false,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secretName.ProjectId);
            ArgumentException.ThrowIfNullOrWhiteSpace(secretName.SecretId);

            var name = BuildSecretName(secretName);

            try
            {
                // إذا طلب Purge الفوري، ندمر جميع الإصدارات الفعالة بشكل متوازٍ
                if (purgeImmediately)
                {
                    var versions = _secretClient.ListSecretVersionsAsync(new ListSecretVersionsRequest
                    {
                        ParentAsSecretName = name
                    });

                    var destroyTasks = new List<Task>();

                    await foreach (var v in versions.WithCancellation(cancellationToken).ConfigureAwait(false))
                    {
                        // تدمير أي إصدار لم يتم تدميره بعد
                        if (v.State != SecretVersion.Types.State.Destroyed)
                        {
                            destroyTasks.Add(DestroyVersionSafeAsync(v.SecretVersionName, cancellationToken));
                        }
                    }

                    // تنفيذ تدمير الإصدارات متوازياً لرفع الأداء (High Throughput)
                    if (destroyTasks.Count > 0)
                    {
                        await Task.WhenAll(destroyTasks).ConfigureAwait(false);
                    }
                }

                // حذف السر نفسه
                await _secretClient.DeleteSecretAsync(name, cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("Successfully deleted secret {Resource} (PurgeImmediately={Purge}).", name, purgeImmediately);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
            {
                _logger.LogWarning("Secret {Resource} was not found for deletion.", name);
            }
        }

        // دالة مساعدة لتدمير الإصدار وتجاهل أخطاء NotFound أو التنافس (Race Conditions)
        private async Task DestroyVersionSafeAsync(SecretVersionName versionName, CancellationToken cancellationToken)
        {
            try
            {
                await _secretClient.DestroySecretVersionAsync(versionName, cancellationToken).ConfigureAwait(false);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound || ex.StatusCode == StatusCode.FailedPrecondition)
            {
                // FailedPrecondition يحدث لو قام نظام آخر بتدميره بنفس اللحظة
                _logger.LogDebug(ex, "Version {VersionName} already destroyed or not found.", versionName);
            }
        }


        public async Task<GoogleSecretVersionName> RestoreSecretAsync(
            byte[] backup,
            CancellationToken cancellationToken = default)
        {
            // GoogleCloud Secret Manager does not support "restore from bytes".
            // We interpret this as: undelete is impossible without a name; so we require a companion
            // convention: the caller must supply a name in the backup payload'secret metadata (JSON header).
            // For backward compatibility we throw a clear NotSupportedException.
            await Task.CompletedTask;
            throw new NotSupportedException(
                "GoogleCloud Secret Manager does not support restoring from a byte[] backup. " +
                "Use RecoverDeletedSecretAsync with the original resource name instead.");
        }

        public async Task<GoogleSecretVersionName> RecoverDeletedSecretAsync(
            GoogleSecretVersionName secretName,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secretName.SecretId);
            var name = BuildSecretVersionName(secretName);

            try
            {
                var recovered = await _secretClient.EnableSecretVersionAsync(name, cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("Recovered deleted secret {Resource}.", name);
                return new GoogleSecretVersionName(recovered.SecretVersionName.ProjectId, recovered.SecretVersionName.SecretId, secretName.VersionId);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
            {
                throw new GoogleProviderException(
                    $"Cannot recover secret '{secretName.SecretId}' (not found in deleted state).",
                    secretName.SecretId, ex);
            }
        }

        // ─────────────────────────────────────────────────────────────────────────────────────────
        //  PROPERTIES
        // ─────────────────────────────────────────────────────────────────────────────────────────

        public async Task<SecretProperties> GetSecretPropertiesAsync1(
            GoogleSecretVersionName secretName,
            CancellationToken cancellationToken = default)
        {
            var name = BuildSecretName(secretName);
            try
            {
                var s = await _secretClient.GetSecretAsync(name, cancellationToken).ConfigureAwait(false);
                return ToSecretProperties(s);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
            {
                throw new GoogleProviderException(
                    $"Secret '{secretName.SecretId}' not found.", secretName.SecretId, ex);
            }
        }

        public async Task UpdateSecretPropertiesAsync(
            GoogleSecretVersionName secretName,
            SecretProperties properties,
            CancellationToken cancellationToken = default)
        {

            ThrowIfDisposed();
            Validate(secretName);
            ArgumentNullException.ThrowIfNull(properties);

            if (!properties.IsEnabled)
                throw new NotSupportedException("Secret enabled/disabled state belongs to SecretVersion in Google Secret Manager; use DisableSecretVersionAsync.");

            Secret secret = await _secretClient.GetSecretAsync(
                new GetSecretRequest { Name = secretName.ToResourceName() },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);

            if (properties.Tags is not null)
            {
                secret.Labels.Clear();
                foreach ((string key, string value) in properties.Tags)
                    secret.Labels[key] = value ?? string.Empty;
            }

            secret.ExpireTime = properties.ExpiresOn.HasValue
                ? Timestamp.FromDateTime(properties.ExpiresOn.Value.UtcDateTime)
                : null;

            List<string> paths = new();
            if (properties.Tags is not null) paths.Add("labels");
            paths.Add("expire_time");

            try
            {
                await _secretClient.UpdateSecretAsync(
                    new Google_Cloud_SecretManager_V1_UpdateSecretRequest
                    {
                        Secret = secret,
                        UpdateMask = new FieldMask { Paths = { paths } }
                    },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to update Google secret '{secretName.SecretId}'.", ex);
            }


        }

        // ─────────────────────────────────────────────────────────────────────────────────────────
        //  LISTING
        // ─────────────────────────────────────────────────────────────────────────────────────────


        public async IAsyncEnumerable<GoogleSecretName> ListSecretVersionsAsync(
            GoogleSecretName secretName,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var parent = BuildSecretName(secretName).ToString();
            var paged = _secretClient.ListSecretVersionsAsync(parent);
            await foreach (var v in paged.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                yield return BuildSecretName(v);
            }
        }

        // ─────────────────────────────────────────────────────────────────────────────────────────
        //  PEM HELPERS (still useful for certificate-in-secret use-cases)
        // ─────────────────────────────────────────────────────────────────────────────────────────

        public async Task<X509Certificate2?> GetPemCertificateAsync(
            GoogleSecretVersionName name,
            CancellationToken cancellationToken = default)
        {
            var pem = await GetSecretAsync(name, cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(pem))
                return null;

            try
            {
                return IsPemCertificateTextContainsPrivateKey(pem)
                    ? X509Certificate2.CreateFromPem(pem, pem)
                    : X509Certificate2.CreateFromPem(pem);
            }
            catch (Exception ex)
            {
                throw new GoogleProviderException(
                    $"Failed to load PEM certificate from '{name.SecretId}'.", name.SecretId, ex);
            }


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


        // ─────────────────────────────────────────────────────────────────────────────────────────
        //  PRIVATE HELPERS
        // ─────────────────────────────────────────────────────────────────────────────────────────

        private static string ResolveProject(string? overrideProject, GoogleSecretsManagerOptions opts)
        {
            var projectId = overrideProject ?? opts.ProjectIdOverride;
            if (string.IsNullOrWhiteSpace(projectId))
                throw new GoogleSecretManagerConfigurationException(
                    "Project ID is required (neither the resource name nor the options provide one).");
            return projectId;
        }

        private static SecretVersionName BuildSecretVersionName(GoogleSecretVersionName secretVersionName)
            => new SecretVersionName(
                secretVersionName.ProjectId,
                secretVersionName.SecretId,
                secretVersionName.VersionId);

        private static SecretName BuildSecretName(GoogleSecretVersionName secretVersionName)
            => new SecretName(
                secretVersionName.ProjectId,
                secretVersionName.SecretId);

        private static SecretName BuildSecretName(GoogleSecretName secretName)
            => new SecretName(
                secretName.ProjectId,
                secretName.SecretId);

        private static string ProjectParent(string projectId)
            => new ProjectName(projectId).ToString();

        private static SecretProperties ToSecretProperties(Secret secret)
        {

            var tags = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in secret.Labels)
                tags[kv.Key] = kv.Value;

            DateTimeOffset? exp = secret.ExpireTime is null ? null : secret.ExpireTime.ToDateTimeOffset();

            return new SecretProperties(
                isEnabled: secret.Replication is not null,
                expiresOn: exp,
                tags: tags.Count == 0 ? null : tags);
        }

        private static GoogleSecretVersionName BuildSecretVersionName(SecretVersion secretVersion)
        {
            // Format: projects/{p}/secrets/{secret}/versions/{ver}
            var parts = secretVersion.Name.Split('/');
            return new GoogleSecretVersionName(
                projectId: parts[1],
                secretId: parts[3],
                versionId: parts[5]);
        }

        private static GoogleSecretName BuildSecretName(SecretVersion secretVersion)
        {
            // Format: projects/{p}/secrets/{secret}
            var parts = secretVersion.Name.Split('/');
            return new GoogleSecretName(
                projectId: parts[1],
                secretId: parts[3],
                locationId: parts[5]);
        }



        // ─────────────────────────────────────────────────────────────────────────────────────────
        //  DISPOSE
        // ─────────────────────────────────────────────────────────────────────────────────────────

        public void Dispose()
        {
            if (_disposed)
                return;
            Dispose(true);
            GC.SuppressFinalize(this); // حزام أمان
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                // إذا كان الـ client يمتلك Dispose أو تحتاج لإغلاقه
                // تحرير الموارد المدارة (Managed Objects)
                if (_secretClient is IDisposable disposableClient)
                {
                    disposableClient.Dispose();
                }
            }
            _disposed = true;
        }





        public async Task DeleteSecretAsync(
            GoogleSecretVersionName secretName,
            bool purgeImmediately = false,
            CancellationToken cancellationToken = default)
        {

            ThrowIfDisposed();
            Validate(secretName);
            if (!purgeImmediately)
                _logger.LogWarning("Google Secret Manager has no recoverable secret-level soft-delete state; deletion remains irreversible.");

            try
            {
                await _secretClient.DeleteSecretAsync(
                    new Google_Cloud_SecretManager_V1_DeleteSecretRequest
                    {
                        Name = secretName.ToResourceName()
                    },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
            { }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to delete Google secret '{secretName.SecretId}'.", ex);
            }
        }

        

        

        public async Task<SecretProperties> GetSecretPropertiesAsync(
            GoogleSecretVersionName secretVersionName,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            Validate(secretVersionName);

            Secret secret;
            try
            {
                secret = await _secretClient.GetSecretAsync(
                    new GetSecretRequest { Name = secretVersionName.ToResourceName() },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
            {
                throw new KeyNotFoundException($"Google secret '{secretVersionName.SecretId}' was not found.", ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to retrieve metadata for Google secret '{secretVersionName.SecretId}'.", ex);
            }

            bool anyEnabled = false;
            await foreach (SecretVersion version in _secretClient.ListSecretVersionsAsync(
                               new ListSecretVersionsRequest { Parent = secretVersionName.ToResourceName() },
                               CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false))
            {
                if (version.State == SecretVersion.Types.State.Enabled)
                {
                    anyEnabled = true;
                    break;
                }
            }

            IReadOnlyDictionary<string, string>? tags = secret.Labels.Count == 0
                ? null
                : new Dictionary<string, string>(secret.Labels, StringComparer.Ordinal);

            return new SecretProperties(anyEnabled, secret.ExpireTime?.ToDateTimeOffset(), tags);
        }


        public async IAsyncEnumerable<GoogleSecretVersionName> ListSecretsAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            string parent = "";
            await foreach (Secret secret in _secretClient.ListSecretsAsync(
                               new Google_Cloud_SecretManager_V1_ListSecretsRequest { Parent = parent },
                               CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false))
            {
                yield return ParseSecret(secret.Name, GoogleSecretVersionAliases.Latest);
            }
        }

        public async IAsyncEnumerable<GoogleSecretVersionName> ListSecretVersionsAsync(
            GoogleSecretVersionName secretName,
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            Validate(secretName);

            await foreach (SecretVersion version in _secretClient.ListSecretVersionsAsync(
                               new ListSecretVersionsRequest { Parent = secretName.ToResourceName() },
                               CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false))
            {
                yield return secretName;
            }
        }

        public async Task EnableSecretVersionAsync(GoogleSecretVersionName version, CancellationToken cancellationToken = default)
            => await SetVersionStateAsync(version, SecretVersion.Types.State.Enabled, cancellationToken).ConfigureAwait(false);

        public async Task DisableSecretVersionAsync(GoogleSecretVersionName version, CancellationToken cancellationToken = default)
            => await SetVersionStateAsync(version, SecretVersion.Types.State.Disabled, cancellationToken).ConfigureAwait(false);

        public async Task DestroySecretVersionAsync(GoogleSecretVersionName version, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); Validate(version);
            try
            {
                await _secretClient.DestroySecretVersionAsync(
                    new DestroySecretVersionRequest { Name = version.ToResourceName() },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound) { }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to destroy Google secret version '{version.VersionId}'.", ex);
            }
        }

        // Public certificate helpers for certificates stored inside Secret Manager.
        

        public async Task<byte[]> GetPemCertificateBytesAsync(GoogleSecretVersionName secretVersion, CancellationToken cancellationToken = default)
        {
            X509Certificate2? certificate = await GetPemCertificateAsync(secretVersion, cancellationToken).ConfigureAwait(false);
            if (certificate is null) throw new KeyNotFoundException($"PEM certificate '{secretVersion.SecretId}' was not found.");
            return Encoding.ASCII.GetBytes(certificate.ExportCertificatePem());
        }

        

        public async Task<X509Certificate2?> GetPemCertificateWithPrivateKeyAsync(
            GoogleSecretVersionName secretVersion,
            string? password = null,
            CancellationToken cancellationToken = default)
        {
            byte[]? bytes = await GetSecretBytesAsync(secretVersion, cancellationToken).ConfigureAwait(false);
            if (bytes is null || bytes.Length == 0) return null;

            string pem = Encoding.UTF8.GetString(bytes);
            try
            {
                string certificatePem = GooglePem.Extract(pem, "CERTIFICATE")
                    ?? throw new CryptographicException("No CERTIFICATE PEM block found.");
                string? encrypted = GooglePem.Extract(pem, "ENCRYPTED PRIVATE KEY");
                if (encrypted is not null)
                {
                    if (password is null) throw new CryptographicException("An encrypted PEM private key requires a password.");
                    return X509Certificate2.CreateFromEncryptedPem(certificatePem, password, encrypted);
                }

                string? keyPem = GooglePem.Extract(pem, "PRIVATE KEY", "RSA PRIVATE KEY", "EC PRIVATE KEY");
                return keyPem is null
                    ? X509Certificate2.CreateFromPem(certificatePem)
                    : X509Certificate2.CreateFromPem(certificatePem, keyPem);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to load certificate/private-key pair from secret '{secretVersion.SecretId}'.", ex);
            }
        }

        


        private async Task EnsureSecretExistsAsync(GoogleSecretName secretName, CancellationToken cancellationToken)
        {
            try
            {
                _ = await _secretClient.GetSecretAsync(
                    new GetSecretRequest { Name = secretName.ToResourceName() },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
                return;
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound) { }

            try
            {
                await _secretClient.CreateSecretAsync(
                    new Google_Cloud_SecretManager_V1_CreateSecretRequest
                    {
                        Parent = secretName.ToParentResourceName(),
                        SecretId = secretName.SecretId,
                        Secret = new Secret { Replication = new Replication { Automatic = new Replication.Types.Automatic() } }
                    },
                    CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.AlreadyExists) { }
        }

        private async Task UpdateMetadataForSetAsync(GoogleSecretName secretName, SecretProperties properties, CancellationToken cancellationToken)
        {
            if (properties.Tags is null && properties.ExpiresOn is null) 
                return;
            Secret secret = await _secretClient.GetSecretAsync(
                new GetSecretRequest { Name = secretName.ToResourceName() },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);

            List<string> paths = new();
            if (properties.Tags is not null)
            {
                secret.Labels.Clear();
                foreach ((string key, string value) in properties.Tags) secret.Labels[key] = value ?? string.Empty;
                paths.Add("labels");
            }
            if (properties.ExpiresOn is not null)
            {
                secret.ExpireTime = Timestamp.FromDateTime(properties.ExpiresOn.Value.UtcDateTime);
                paths.Add("expire_time");
            }

            if (paths.Count == 0) return;
            await _secretClient.UpdateSecretAsync(
                new Google_Cloud_SecretManager_V1_UpdateSecretRequest { Secret = secret, UpdateMask = new FieldMask { Paths = { paths } } },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
        }

        private async Task SetVersionStateAsync(GoogleSecretVersionName version, SecretVersion.Types.State state, CancellationToken cancellationToken)
        {
            ThrowIfDisposed(); Validate(version);
            await _secretClient.UpdateSecretAsync(
                new Google_Cloud_SecretManager_V1_UpdateSecretRequest
                {
                    Secret = new Secret { Name = version.ToResourceName()},
                    UpdateMask = new FieldMask { Paths = { "state" } }
                },
                CallSettings.FromCancellationToken(cancellationToken)).ConfigureAwait(false);
        }

        private static GoogleSecretVersionName ParseSecret(string resourceName, string version)
        {
            string[] p = resourceName.Split('/', StringSplitOptions.RemoveEmptyEntries);
            int pi = Array.IndexOf(p, "projects");
            int si = Array.IndexOf(p, "secretsClient");
            int li = Array.IndexOf(p, "locations");
            if (pi < 0 || si < 0) throw new FormatException($"Invalid Secret Manager resource name '{resourceName}'.");
            string project = p[pi + 1]; string secret = p[si + 1];
            string? location = li >= 0 && li < si ? p[li + 1] : null;
            return new GoogleSecretVersionName(project, secret, version, location);
        }

        private static string VersionId(string resourceName)
        {
            const string marker = "/versions/";
            int i = resourceName.LastIndexOf(marker, StringComparison.Ordinal);
            if (i < 0)
                throw new FormatException($"Invalid secret version name '{resourceName}'.");
            return resourceName[(i + marker.Length)..];
        }

        private static void Validate(GoogleSecretVersionName n)
        {
            _ = CommonResourceNamesValidators.RequireNonBlank(n.ProjectId, nameof(n.ProjectId));
            _ = CommonResourceNamesValidators.RequireNonBlank(n.SecretId, nameof(n.SecretId));
            _ = CommonResourceNamesValidators.RequireNonBlank(n.VersionId, nameof(n.VersionId));
        }

        private void ValidateParallelism(int value)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            if (value > _secretManagerOptions?
                .ResilienceOverrideOptions?
                .ConcurrencyLimiterOverrideOptions?
                .MaxParallelizationConcurrentRequests)
                throw new ArgumentOutOfRangeException(nameof(value), $"Parallelism cannot exceed configured cap {_secretManagerOptions?
                .ResilienceOverrideOptions?
                .ConcurrencyLimiterOverrideOptions?
                .MaxParallelizationConcurrentRequests}.");
        }

        private static SecretProviderException ProviderException(string message, Exception inner)
            => new(message, inner);
        private void ThrowIfDisposed()
            => ObjectDisposedException.ThrowIf(_disposed, this);

    }

}


