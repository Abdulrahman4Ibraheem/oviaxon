
namespace OVIAXON.Infrastructure.Cloud.Google
{
    /// <summary>
    /// 
    /// </summary>
    public static class GoogleSecretsServiceCollectionExtensions
    {


        /// <summary>
        /// 
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <param name="sectionName"></param>
        public static void AddGoogleSecretCache(this IServiceCollection services, IConfiguration configuration, string sectionName = "Secrets:Google:Cache")
        {
            services.Configure<GoogleSecretCacheOptions>(configuration.GetSection(sectionName));

            services.TryAddSingleton<ISecretCache>(sp => new GoogleSecretCache(
                sp.GetRequiredService<GoogleSecretsClientManagerFactory>().GetManager(),
                sp.GetRequiredService<IOptions<GoogleSecretCacheOptions>>().Value,
                sp.GetService<IMeterFactory>()));

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configure"></param>
        /// <returns></returns>
        public static IServiceCollection AddGoogleSecretsClientManager(
            this IServiceCollection services,
            Action<GoogleSecretsClientManagerOptions>? configure = null)
        {
            var builder = services.AddOptions<GoogleSecretsClientManagerOptions>();
            if (configure is not null) 
                builder.Configure(configure);
            builder.ValidateOnStart();

            var options = new GoogleSecretsClientManagerOptions();

            services.TryAddEnumerable(ServiceDescriptor.Singleton<
                IValidateOptions<GoogleSecretsClientManagerOptions>, GoogleSecretsClientManagerOptionsValidator>());
            services.TryAddSingleton<GoogleSecretsClientManagerFactory>();
            services.AddSingleton<GoogleSecretCache>(sp =>
            {
                var factory = sp.GetRequiredService<GoogleSecretsClientManagerFactory>();
                return new GoogleSecretCache(
                    factory.GetManager(),
                    new GoogleSecretCacheOptions());  // يُخدم القديم أثناء التحديث الخلفي
            });
            services.AddSingleton<ISecretsClientManagerFactory>(sp => sp.GetRequiredService<GoogleSecretsClientManagerFactory>());
            return services;

        }

        internal static IServiceCollection AddGoogleCloudSecurityClients(
            this IServiceCollection services,
            GoogleCredential credential,
            GoogleCloudOptions options,
            GoogleCloudSecurityClientsFactory cloudSecurityClientsFactory)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(credential);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(cloudSecurityClientsFactory);

            services.AddSingleton(credential);
            services.AddSingleton(options);
            services.AddSingleton(cloudSecurityClientsFactory);

            services.TryAddSingleton<GoogleSecretsManagerClient>(sp => sp.GetRequiredService<GoogleCloudSecurityClientsFactory>().CreateSecretsClient());
            services.TryAddSingleton<GoogleKeysManagerClient>(sp => sp.GetRequiredService<GoogleCloudSecurityClientsFactory>().CreateKeysClient());
            services.TryAddSingleton<GoogleCertificatesManagerClient>(sp => sp.GetRequiredService<GoogleCloudSecurityClientsFactory>().CreateCertificatesClient());

            services.AddKeyedSingleton<ISecretsClient<GoogleSecretVersionName>, GoogleSecretsManagerClient>(SecretProviderKind.Google);
            services.AddKeyedSingleton<IKeysClient<GoogleCryptoKeyName>, GoogleKeysManagerClient>(SecretProviderKind.Google);
            services.AddKeyedSingleton<ICertificatesClient<GoogleCertificateName>, GoogleCertificatesManagerClient>(SecretProviderKind.Google);
            services.AddSingleton<ISecretsClientFactory, SecretsManagerClientResolver>();
            return services;

        }


    }

}
