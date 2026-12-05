
namespace OVIAXON.Infrastructure.Extensions.Cloud
{

    public static class CloudConfigurationServiceCollectionExtensions
    {
        public static IServiceCollection AddCloudOptions(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            services
                .AddOptions<CloudOptions>()
                .Bind(configuration.GetSection(ConfigurationSections.Cloud));

            services
                .AddOptions<AzureCloudOptions>()
                .Bind(configuration.GetSection(ConfigurationSections.Azure))
                .ValidateOnStart();

            services.AddSingleton<IValidateOptions<AzureCloudOptions>, AzureOptionsValidator>();

            services
                .AddOptions<AwsCloudOptions>()
                .Bind(configuration.GetSection(ConfigurationSections.Amazon))
                .ValidateOnStart();
            services.AddSingleton<IValidateOptions<AwsCloudOptions>, AwsOptionsValidator>();

            services
                .AddOptions<GoogleCloudOptions>()
                .Bind(configuration.GetSection(ConfigurationSections.Google))
                .ValidateOnStart();
            services.AddSingleton<IValidateOptions<GoogleCloudOptions>, GoogleOptionsValidator>();

            return services;

        }

    }


}
