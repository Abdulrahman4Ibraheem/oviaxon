namespace OVIAXON.Infrastructure.Cloud
{
    internal static class ServiceSecretProviderExtensions
    {

        public static IServiceCollection AddSecretManagers(this IServiceCollection services)
        {

            // تسجيل واجهة ISecretsClient<TSecretName> وارتباطها بمفتاح نوع المزود

            // 1. Azure
            services.AddKeyedSingleton<ISecretsClient<AzureSecretVersionName>, AzureSecretsManagerClient>(SecretProviderKind.Azure);

            // 2. GoogleCloud
            services.AddKeyedSingleton<ISecretsClient<GoogleSecretVersionName>, GoogleSecretsManagerClient>(SecretProviderKind.Google);

            // 3. AWS
            services.AddKeyedSingleton<ISecretsClient<AwsSecretVersionName>, AwsSecretsManagerClient>(SecretProviderKind.Amazon);

            // تسجيل الـ Factory الرئيسي
            services.AddSingleton<ISecretsClientFactory, SecretsManagerClientResolver>();

            return services;
        }

    }

}
