
namespace OVIAXON.Infrastructure.Cloud.Google
{
    public static class GoogleSecurityClientsServiceCollectionExtensions
    {
        public static IServiceCollection AddGoogleCloudSecurityClients(
            this IServiceCollection services,
            GoogleCredential credential,
            GoogleCloudOptions options)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(credential);
            ArgumentNullException.ThrowIfNull(options);

            services.AddSingleton(credential);
            services.AddSingleton(options);
            services.AddSingleton<GoogleCloudSecurityClientsFactory>(sp =>
                GoogleCloudSecurityClientsFactory.Create(
                    sp.GetRequiredService<GoogleCredential>(),
                    sp.GetRequiredService<GoogleCloudOptions>(),
                    sp.GetRequiredService<ILoggerFactory>()));

            services.AddSingleton<GoogleSecretsManagerClient>(sp => sp.GetRequiredService<GoogleCloudSecurityClientsFactory>().CreateSecretsClient());
            services.AddSingleton<GoogleKeysManagerClient>(sp => sp.GetRequiredService<GoogleCloudSecurityClientsFactory>().CreateKeysClient());
            services.AddSingleton<GoogleCertificatesManagerClient>(sp => sp.GetRequiredService<GoogleCloudSecurityClientsFactory>().CreateCertificatesClient());

            services.AddKeyedSingleton<ISecretsClient<GoogleSecretVersionName>, GoogleSecretsManagerClient>(SecretProviderKind.Google);
            services.AddKeyedSingleton<IKeysClient<GoogleCryptoKeyName>, GoogleKeysManagerClient>(SecretProviderKind.Google);
            services.AddKeyedSingleton<ICertificatesClient<GoogleCertificateName>, GoogleCertificatesManagerClient>(SecretProviderKind.Google);
            services.AddSingleton<ISecretsClientFactory, SecretsManagerClientResolver>();
            return services;

        }
    }

}