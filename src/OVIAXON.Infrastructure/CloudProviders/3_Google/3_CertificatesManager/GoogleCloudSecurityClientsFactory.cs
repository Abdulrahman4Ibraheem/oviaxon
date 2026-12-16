

namespace OVIAXON.Infrastructure.Cloud.Google
{

    // =================================================================================================
    // FACTORY
    // =================================================================================================
    /// <summary>
    /// 
    /// </summary>
    internal sealed class GoogleCloudSecurityClientsFactory : IDisposable
    {
        private readonly SecretManagerServiceClient _secretsClient;
        private readonly KeyManagementServiceClient _keysClient;
        private readonly CertificateManagerClient _certificatesClient;
        private readonly OperationsClient _operations;
        private readonly GoogleCloudOptions _options;
        private readonly ILoggerFactory _loggerFactory;
        private bool _disposed;

        private GoogleCloudSecurityClientsFactory(
            SecretManagerServiceClient secrets,
            KeyManagementServiceClient kms,
            CertificateManagerClient certificates,
            OperationsClient operations,
            GoogleCloudOptions options,
            ILoggerFactory loggerFactory)
        {
            _secretsClient = secrets;
            _keysClient = kms;
            _certificatesClient = certificates;
            _operations = operations;
            _options = options;
            _loggerFactory = loggerFactory;
        }

        public static async Task<GoogleCloudSecurityClientsFactory> Create(
            GoogleCredential credential,
            GoogleCloudOptions options,
            ILoggerFactory loggerFactory)
        {
            ArgumentNullException.ThrowIfNull(credential);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(loggerFactory);
            GoogleOptionsValidator.Validate(options);

            SecretManagerServiceClient? secretsClient = null;
            KeyManagementServiceClient? keysClient = null;
            CertificateManagerClient? certificates = null;
            OperationsClient? operations = null;

            try
            {
                SecretManagerServiceClientBuilder secretBuilder = new()
                {
                    Credential = credential
                };

                GoogleEndpoint.Configure(
                    secretBuilder,
                    options.ServicesManagers.SecretsManagerOptions.ServiceEndpointOptions.Endpoint,
                    options.ServicesManagers.SecretsManagerOptions.ServiceEndpointOptions.AllowCustomEndpoint,
                    options.ServicesManagers.SecretsManagerOptions.ServiceEndpointOptions.AllowedCustomHosts);
                secretsClient = secretBuilder.Build();

                KeyManagementServiceClientBuilder kmsBuilder = new() { Credential = credential };
                GoogleEndpoint.Configure(
                    kmsBuilder,
                    options.ServicesManagers.KeysManagerOptions.ServiceEndpointOptions.Endpoint,
                    options.ServicesManagers.KeysManagerOptions.ServiceEndpointOptions.AllowCustomEndpoint,
                    options.ServicesManagers.KeysManagerOptions.ServiceEndpointOptions.AllowedCustomHosts);
                keysClient = kmsBuilder.Build();

                CertificateManagerClientBuilder certificateBuilder = new() { Credential = credential };
                GoogleEndpoint.Configure(
                    certificateBuilder,
                    options.ServicesManagers.CertificatesManagerOptions.ServiceEndpointOptions.Endpoint,
                    options.ServicesManagers.CertificatesManagerOptions.ServiceEndpointOptions.AllowCustomEndpoint,
                    options.ServicesManagers.CertificatesManagerOptions.ServiceEndpointOptions.AllowedCustomHosts);
                certificates = certificateBuilder.Build();
                operations = await OperationsClient.CreateAsync();

                return new GoogleCloudSecurityClientsFactory(
                    secretsClient,
                    keysClient,
                    certificates,
                    operations,
                    options,
                    loggerFactory);

            }
            catch
            {
                (operations as IDisposable)?.Dispose();
                (certificates as IDisposable)?.Dispose();
                (keysClient as IDisposable)?.Dispose();
                (secretsClient as IDisposable)?.Dispose();
                throw;
            }
        }

        public GoogleSecretsManagerClient CreateSecretsClient()
        {
            ThrowIfDisposed();
            return new GoogleSecretsManagerClient(
                _secretsClient,
                _options.ServicesManagers.SecretsManagerOptions,
                _loggerFactory.CreateLogger<GoogleSecretsManagerClient>());
        }

        public GoogleKeysManagerClient CreateKeysClient()
        {
            ThrowIfDisposed();
            return new GoogleKeysManagerClient(
                _keysClient,
                _options.ServicesManagers.KeysManagerOptions,
                _loggerFactory.CreateLogger<GoogleKeysManagerClient>());
        }

        public GoogleCertificatesManagerClient CreateCertificatesClient()
        {
            ThrowIfDisposed();
            return new GoogleCertificatesManagerClient(
                _certificatesClient,
                _operations,
                _options.ServicesManagers.CertificatesManagerOptions,
                _loggerFactory.CreateLogger<GoogleCertificatesManagerClient>());
        }

        private void ThrowIfDisposed()
            => ObjectDisposedException.ThrowIf(_disposed, this);

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            (_operations as IDisposable)?.Dispose();
            (_certificatesClient as IDisposable)?.Dispose();
            (_keysClient as IDisposable)?.Dispose();
            (_secretsClient as IDisposable)?.Dispose();
        }

    }


}
