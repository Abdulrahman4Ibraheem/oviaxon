using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Extensions.Data.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddEnterpriseSecrets(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddSingleton<NullSecretProvider>();
            services.AddSingleton<ConfigurationSecretProvider>();
            services.AddSingleton<EnvironmentSecretProvider>();
            services.AddSingleton<AzureSecretClient>();
            services.AddSingleton<AwsSecretsManagerClient>();
            services.AddSingleton<GoogleSecretManagerReferenceProvider>();

            services.AddSingleton<ISecretsClientFactory, SecretProviderFactory>();

            return services;
        }

    }
}
