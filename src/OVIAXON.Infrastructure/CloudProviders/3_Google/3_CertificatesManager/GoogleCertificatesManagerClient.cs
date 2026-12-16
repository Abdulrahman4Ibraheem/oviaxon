
using OVIAXON.Infrastructure.CloudProviders.Google._3_CertificatesManager;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    // =================================================================================================
    // GOOGLE CERTIFICATE MANAGER
    // =================================================================================================

    public sealed class GoogleCertificatesManagerClient : ICertificatesClient<GoogleCertificateName>
    {
        private readonly CertificateManagerClient _client;
        private readonly OperationsClient _operations;
        private readonly GoogleCertificatesManagerOptions _options;
        private readonly ILogger<GoogleCertificatesManagerClient> _logger;
        private bool _disposed;

        internal GoogleCertificatesManagerClient(
            CertificateManagerClient client,
            OperationsClient operations,
            GoogleCertificatesManagerOptions options,
            ILogger<GoogleCertificatesManagerClient> logger)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _operations = operations ?? throw new ArgumentNullException(nameof(operations));
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<X509Certificate2?> GetPemCertificateAsync(GoogleCertificateName certificateName, CancellationToken cancellationToken = default)
        {
            Certificate? resource = await GetResourceAsync(certificateName, cancellationToken).ConfigureAwait(false);
            if (resource is null || string.IsNullOrWhiteSpace(resource.PemCertificate)) return null;
            try
            {
                X509Certificate2Collection collection = new();
                collection.ImportFromPem(resource.PemCertificate);
                return collection.Count == 0 ? null : new X509Certificate2(collection[0]);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            { throw ProviderException($"Failed to parse PEM certificate '{certificateName.CertificateId}'.", ex); }
        }

        public async Task<byte[]> GetPemCertificateBytesAsync(GoogleCertificateName certificateName, CancellationToken cancellationToken = default)
        {
            Certificate? resource = await GetResourceAsync(certificateName, cancellationToken).ConfigureAwait(false);
            if (resource is null || string.IsNullOrWhiteSpace(resource.PemCertificate))
                throw new KeyNotFoundException($"Certificate '{certificateName.CertificateId}' was not found or has no PEM certificate material.");
            return Encoding.ASCII.GetBytes(resource.PemCertificate);
        }

        public async Task<X509Certificate2Collection> GetPemCertificatesCollectionAsync(GoogleCertificateName certificateName, CancellationToken cancellationToken = default)
        {
            Certificate? resource = await GetResourceAsync(certificateName, cancellationToken).ConfigureAwait(false);
            if (resource is null || string.IsNullOrWhiteSpace(resource.PemCertificate))
                throw new KeyNotFoundException($"Certificate '{certificateName.CertificateId}' was not found or has no PEM certificate material.");
            try
            {
                X509Certificate2Collection collection = new();
                collection.ImportFromPem(resource.PemCertificate);
                return collection;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            { throw ProviderException($"Failed to parse certificate chain '{certificateName.CertificateId}'.", ex); }
        }

        public async Task<GoogleCertificateName> ImportCertificateAsync(
            GoogleCertificateName certificateName,
            ReadOnlyMemory<byte> pfxOrPemData,
            string? password = null,
            CertificateProperties? properties = null,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            if (pfxOrPemData.IsEmpty) throw new ArgumentException("Certificate input cannot be empty.", nameof(pfxOrPemData));

            CertificateMaterial material;
            try { material = CertificateMaterialParser.Parse(pfxOrPemData.Span, password); }
            catch (Exception ex) when (ex is not OperationCanceledException)
            { throw ProviderException($"The supplied certificate package could not be parsed for '{certificateName.CertificateId}'.", ex); }

            Certificate resource = new Certificate
            {
                Name = certificateName.ToResourceName(),
                SelfManaged = new Certificate.Types.SelfManagedCertificate
                {
                    PemCertificate = material.CertificateChainPem,
                    PemPrivateKey = material.PrivateKeyPem
                }
            };

            if (properties?.Tags is not null)
                foreach ((string key, string value) in properties.Tags) resource.Labels[key] = value ?? string.Empty;

            Operation operation = await StartCreateResourceAsync(certificateName, resource, cancellationToken).ConfigureAwait(false);
            await WaitForOperationAsync(operation, null, null, cancellationToken).ConfigureAwait(false);
            return certificateName;
        }

        public async Task<bool> IsCertificateValidAsync(GoogleCertificateName certificateName, CancellationToken cancellationToken = default)
        {
            Certificate? resource = await GetResourceAsync(certificateName, cancellationToken).ConfigureAwait(false);
            if (resource is null || string.IsNullOrWhiteSpace(resource.PemCertificate)) return false;
            try
            {
                X509Certificate2Collection collection = new();
                collection.ImportFromPem(resource.PemCertificate);
                if (collection.Count == 0) return false;
                X509Certificate2 leaf = collection[0];
                DateTime now = DateTime.UtcNow;
                return now >= leaf.NotBefore.ToUniversalTime() && now <= leaf.NotAfter.ToUniversalTime();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Failed to evaluate certificate validity for {CertificateIdOrGuidOrArn}.", certificateName.CertificateId);
                return false;
            }
        }

        public async Task<IReadOnlyDictionary<GoogleCertificateName, CertificateResult>> GetPemCertificatesPerfectAsync(
            IEnumerable<GoogleCertificateName> certificatesNames,
            int maxDegreeOfParallelism = 10,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ArgumentNullException.ThrowIfNull(certificatesNames); ValidateParallelism(maxDegreeOfParallelism);
            GoogleCertificateName[] names = certificatesNames.Distinct().ToArray();
            if (names.Length == 0)
                return new ReadOnlyDictionary<GoogleCertificateName, CertificateResult>(new Dictionary<GoogleCertificateName, CertificateResult>());

            ConcurrentDictionary<GoogleCertificateName, CertificateResult> result = new();
            ParallelOptions options = new() { MaxDegreeOfParallelism = maxDegreeOfParallelism, CancellationToken = cancellationToken };
            await Parallel.ForEachAsync(names, options, async (item, ct) =>
            {
                try
                {
                    X509Certificate2? certificate = await GetPemCertificateAsync(item, ct).ConfigureAwait(false);
                    result[item] = new CertificateResult(certificate);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Bulk Certificate Manager retrieval failed for {CertificateIdOrGuidOrArn}.", item.CertificateId);
                    result[item] = new CertificateResult(ex);
                }
            }).ConfigureAwait(false);
            return new ReadOnlyDictionary<GoogleCertificateName, CertificateResult>(result);
        }

        public async Task<GoogleCertificateName> StartCreateCertificateAsync(
            GoogleCertificateName certificateName,
            CertificatePolicy policy,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(policy);
            Certificate resource = BuildResource(certificateName, policy);
            Operation operation = await StartCreateResourceAsync(certificateName, resource, cancellationToken).ConfigureAwait(false);
            if (policy.WaitForCompletion)
                await WaitForOperationAsync(operation, policy.PollTimeout, policy.PollDelay, cancellationToken).ConfigureAwait(false);
            return certificateName;
        }

        public async Task DeleteCertificateAsync(GoogleCertificateName certificateName, bool purgeImmediately = false, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            if (!purgeImmediately) _logger.LogWarning("Certificate Manager has no generic recoverable soft-delete flag; this operation deletes the certificate resource.");
            try
            {
                Operation operation = await _client.DeleteCertificateAsync(
                    new DeleteCertificateRequest { Name = certificateName.ToResourceName() },
                    cancellationToken: cancellationToken).ConfigureAwait(false);
                await WaitForOperationAsync(operation, null, null, cancellationToken).ConfigureAwait(false);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound) { }
            catch (Exception ex) when (ex is not OperationCanceledException)
            { throw ProviderException($"Failed to delete certificate '{certificateName.CertificateId}'.", ex); }
        }

        public async Task UpdateCertificatePropertiesAsync(GoogleCertificateName certificateName, CertificateProperties properties, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed(); ArgumentNullException.ThrowIfNull(properties);
            if (!properties.IsEnabled) throw new NotSupportedException("Certificate Manager does not expose a generic IsEnabled property.");
            if (properties.ExpiresOn is not null) throw new NotSupportedException("Certificate expiry is derived from certificate material and cannot be edited as metadata.");
            Certificate? resource = await GetResourceAsync(certificateName, cancellationToken).ConfigureAwait(false);
            if (resource is null) throw new KeyNotFoundException($"Certificate '{certificateName.CertificateId}' was not found.");
            if (properties.Tags is null) return;
            resource.Labels.Clear();
            foreach ((string key, string value) in properties.Tags) resource.Labels[key] = value ?? string.Empty;

            try
            {
                Operation operation = await _client.UpdateCertificateAsync(
                    new UpdateCertificateRequest
                    {
                        Certificate = resource,
                        UpdateMask = new FieldMask { Paths = { "labels" } }
                    },
                    cancellationToken: cancellationToken).ConfigureAwait(false);
                await WaitForOperationAsync(operation, null, null, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            { throw ProviderException($"Failed to update certificate '{certificateName.CertificateId}'.", ex); }
        }

        public async IAsyncEnumerable<GoogleCertificateName> ListCertificatesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            string parent = _options.DefaultParentResourceName
                ?? throw new InvalidOperationException("DefaultParentResourceName is required for ListCertificatesAsync.");

            string? pageToken = null;
            do
            {
                ListCertificatesRequest request = new() { Parent = parent, PageToken = pageToken };
                ListCertificatesResponse response = await _client.ListCertificatesAsync(
                    request,
                    cancellationToken: cancellationToken).ConfigureAwait(false);

                foreach (Certificate certificate in response.Certificates)
                    yield return ParseCertificateName(certificate.Name);

                pageToken = response.NextPageToken;
            }
            while (!string.IsNullOrWhiteSpace(pageToken));
        }

        public async Task<Google.Cloud.CertificateManager.V1.Certificate?> GetCertificateResourceAsync(GoogleCertificateName certificateName, CancellationToken cancellationToken = default)
            => await GetResourceAsync(certificateName, cancellationToken).ConfigureAwait(false);

        public Task<GoogleCertificateName> CreateManagedCertificateAsync(
            GoogleCertificateName certificateName,
            IReadOnlyList<string> domains,
            IReadOnlyList<string> dnsAuthorizationResourceNames,
            string? issuanceConfigResourceName = null,
            IReadOnlyDictionary<string, string>? labels = null,
            string? scope = null,
            CancellationToken cancellationToken = default)
            => StartCreateCertificateAsync(certificateName, new CertificatePolicy
            {
                Domains = domains,
                DnsAuthorizations = dnsAuthorizationResourceNames,
                IssuanceConfigResourceName = issuanceConfigResourceName,
                Labels = labels,
                Scope = scope,
                SelfManaged = false
            }, cancellationToken);

        public Task<GoogleCertificateName> CreateSelfManagedCertificateAsync(
            GoogleCertificateName certificateName,
            string pemCertificate,
            string pemPrivateKey,
            IReadOnlyDictionary<string, string>? labels = null,
            CancellationToken cancellationToken = default)
            => StartCreateCertificateAsync(certificateName, new CertificatePolicy
            {
                SelfManaged = true,
                PemCertificate = pemCertificate,
                PemPrivateKey = pemPrivateKey,
                Labels = labels
            }, cancellationToken);

        private async Task<Operation> StartCreateResourceAsync(
            GoogleCertificateName name,
            Certificate resource,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _client.CreateCertificateAsync(
                    new CreateCertificateRequest
                    {
                        Parent = name.ToParentResourceName(),
                        CertificateId = name.CertificateId,
                        Certificate = resource
                    },
                    cancellationToken: cancellationToken).ConfigureAwait(false);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.AlreadyExists)
            {
                throw new InvalidOperationException($"Certificate '{name.CertificateId}' already exists.", ex);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw ProviderException($"Failed to start creation of certificate '{name.CertificateId}'.", ex);
            }
        }

        private Certificate BuildResource(GoogleCertificateName name, CertificatePolicy policy)
        {
            Certificate resource = new Certificate { Name = name.ToResourceName(), Description = policy.Description };
            if (policy.Labels is not null)
                foreach ((string key, string value) in policy.Labels) resource.Labels[key] = value ?? string.Empty;

            string? scope = policy.Scope ?? _options.DefaultScope;
            if (!string.IsNullOrWhiteSpace(scope))
                GoogleReflectionEnum.Set(resource, nameof(Certificate.Scope), scope);

            if (policy.SelfManaged)
            {
                if (string.IsNullOrWhiteSpace(policy.PemCertificate) || string.IsNullOrWhiteSpace(policy.PemPrivateKey))
                    throw new ArgumentException("Self-managed Certificate Manager certificates require both PemCertificate and PemPrivateKey.", nameof(policy));
                CertificateMaterialParser.ValidateUnencryptedPrivateKey(policy.PemPrivateKey);
                resource.SelfManaged = new Certificate.Types.SelfManagedCertificate
                {
                    PemCertificate = policy.PemCertificate,
                    PemPrivateKey = policy.PemPrivateKey
                };
                return resource;
            }

            if (policy.Domains.Count == 0) throw new ArgumentException("Managed certificates require at least one domain.", nameof(policy));
            Certificate.Types.ManagedCertificate managed = new();
            managed.Domains.Add(policy.Domains);
            managed.DnsAuthorizations.Add(policy.DnsAuthorizations);
            if (!string.IsNullOrWhiteSpace(policy.IssuanceConfigResourceName)) managed.IssuanceConfig = policy.IssuanceConfigResourceName;
            resource.Managed = managed;
            return resource;
        }

        private async Task<Certificate?> GetResourceAsync(GoogleCertificateName name, CancellationToken cancellationToken)
        {
            try
            {
                return await _client.GetCertificateAsync(
                    new GetCertificateRequest { Name = name.ToResourceName() },
                    cancellationToken: cancellationToken).ConfigureAwait(false);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound) { return null; }
            catch (Exception ex) when (ex is not OperationCanceledException)
            { throw ProviderException($"Failed to retrieve certificate '{name.CertificateId}'.", ex); }
        }

        private async Task<Operation> WaitForOperationAsync(
            Operation operation,
            TimeSpan? timeout,
            TimeSpan? pollDelay,
            CancellationToken cancellationToken)
        {
            DateTime started = DateTime.UtcNow;
            TimeSpan max = timeout ?? _options.OperationTimeout;
            TimeSpan delay = pollDelay ?? _options.OperationPollDelay;
            while (!operation.Done)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (DateTime.UtcNow - started > max)
                    throw new TimeoutException($"Google long-running operation '{operation.Name}' exceeded timeout {max}.");
                await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                operation = await _operations.GetOperationAsync(operation.Name, cancellationToken).ConfigureAwait(false);
            }
            if (operation.Error is not null && operation.Error.Code != 0)
                throw new InvalidOperationException($"Google long-running operation '{operation.Name}' failed: {operation.Error.Code} - {operation.Error.Message}");
            return operation;
        }

        private static GoogleCertificateName ParseCertificateName(string resourceName)
            => new(Part(resourceName, "projects"), Part(resourceName, "locations"), Part(resourceName, "certificates"));

        private static string Part(string resourceName, string segment)
        {
            string[] parts = resourceName.Split('/', StringSplitOptions.RemoveEmptyEntries);
            int i = Array.IndexOf(parts, segment);
            if (i < 0 || i + 1 >= parts.Length) throw new FormatException($"Invalid Certificate Manager resource name '{resourceName}'.");
            return parts[i + 1];
        }

        private void ValidateParallelism(int value)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            ArgumentNullException.ThrowIfNull(_options?.ResilienceOverrideOptions?.ConcurrencyLimiterOverrideOptions);
            if (_options.ResilienceOverrideOptions.ConcurrencyLimiterOverrideOptions.MaxParallelizationConcurrentRequests.HasValue &&
                value > _options.ResilienceOverrideOptions.ConcurrencyLimiterOverrideOptions.MaxParallelizationConcurrentRequests.Value)
                throw new ArgumentOutOfRangeException(nameof(value), $"Parallelism cannot exceed {_options.ResilienceOverrideOptions.ConcurrencyLimiterOverrideOptions.MaxParallelizationConcurrentRequests.Value}.");
        }

        private static SecretProviderException ProviderException(string message, Exception inner) => new(message, inner);
        private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
    }


}
