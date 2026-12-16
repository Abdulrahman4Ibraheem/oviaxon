
namespace OVIAXON.Infrastructure.Cloud
{
    internal sealed class SecretsManagerClientResolver : ISecretsClientFactory
    {
        private readonly IServiceProvider _serviceProvider;
        public SecretsManagerClientResolver(IServiceProvider serviceProvider)
        {
            ArgumentNullException.ThrowIfNull(serviceProvider);
            _serviceProvider = serviceProvider;
        }

        public ISecretsClient<TSecretName> GetProvider<TSecretName>(
            SecretProviderKind kind) where TSecretName : struct, ISecretsCloudResourceName
        {

            if (!System.Enum.IsDefined(typeof(SecretProviderKind), kind))
            {
                throw new ArgumentOutOfRangeException(nameof(kind), $"Invalid provider kind: {kind}");
            }

            if (kind is SecretProviderKind.Azure && typeof(TSecretName) == typeof(AzureSecretVersionName))
            {
                //return (ISecretsClient<TSecretName>)(object)_serviceProvider.GetRequiredService<AzureSecretsManagerClient>();
            }
            else if (kind is SecretProviderKind.Google && typeof(TSecretName) == typeof(GoogleSecretVersionName))
            {
                return (ISecretsClient<TSecretName>)(object)_serviceProvider.GetRequiredService<GoogleSecretsManagerClient>();
            }
            else if (kind is SecretProviderKind.Amazon && typeof(TSecretName) == typeof(AwsSecretVersionName))
            {
                return (ISecretsClient<TSecretName>)(object)_serviceProvider.GetRequiredService<AwsSecretsManagerClient>();
            }

            throw new InvalidOperationException($"GoogleCloud SecretReference Manager provider factory cannot retrieve secret for kind '{kind}'.");

        }

        public async Task<string?> GetSecretAsync<TSecretName>(
            SecretProviderKind kind,
            TSecretName secretVersionName,
            CancellationToken cancellationToken = default) where TSecretName : struct, ISecretsCloudResourceName
        {

            if (!System.Enum.IsDefined(typeof(SecretProviderKind), kind))
            {
                throw new ArgumentOutOfRangeException(nameof(kind), $"Invalid provider kind: {kind}");
            }


            if (kind is SecretProviderKind.Azure && secretVersionName is AzureSecretVersionName azureSecretVersionName)
            {
                return await _serviceProvider
                    .GetRequiredService<AzureSecretManagerClientFactory>()
                    .GetSecretAsync(azureSecretVersionName, cancellationToken)
                    .ConfigureAwait(false);
            }
            else if (kind is SecretProviderKind.Google && secretVersionName is GoogleSecretVersionName secretVersionName)
            {
                return await _serviceProvider
                    .GetRequiredService<GoogleSecretsManagerClient>()
                    .GetSecretAsync(secretVersionName, cancellationToken)
                    .ConfigureAwait(false);
            }
            else if (kind is SecretProviderKind.Amazon && secretVersionName is AwsSecretVersionName AwsSecretVersionName)
            {
                return await _serviceProvider
                    .GetRequiredService<AwsSecretsManagerClientFactory>()
                    .GetSecretAsync(AwsSecretVersionName, cancellationToken)
                    .ConfigureAwait(false);
            }

            throw new InvalidOperationException($"GoogleCloud SecretReference Manager provider factory cannot retrieve secret for kind '{kind}'.");

        }


    }

}

