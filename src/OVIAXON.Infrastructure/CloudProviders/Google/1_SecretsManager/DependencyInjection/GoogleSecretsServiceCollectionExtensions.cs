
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

            services.TryAddEnumerable(ServiceDescriptor.Singleton<
                IValidateOptions<GoogleSecretsClientManagerOptions>, GoogleSecretsClientManagerOptionsValidator>());
            services.TryAddSingleton<GoogleSecretsClientManagerFactory>();
            services.AddSingleton<ISecretsClientManagerFactory>(sp => sp.GetRequiredService<GoogleSecretsClientManagerFactory>());
            return services;

        }

    }

}
