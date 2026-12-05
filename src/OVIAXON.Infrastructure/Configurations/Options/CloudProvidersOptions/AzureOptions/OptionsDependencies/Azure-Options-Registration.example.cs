using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions;

public static class AzureOptionsRegistration
{
    public static IServiceCollection AddAzureCloudOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<AzureCloudOptions>, AzureCloudOptionsValidator>();

        services.AddOptions<AzureCloudOptions>()
            .Configure(options =>
            {
                options.Initialize(AzureConfigurationPaths.Root);
                options.Bind(configuration);
            })
            .ValidateOnStart();

        return services;
    }
}
