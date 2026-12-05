using OVIAXON.Infrastructure.Cloud.Secrets;

namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// DI registration helper. CloudProvider clients are deliberately injected rather
    /// than created here because their credentials are part of a separate bootstrap
    /// concern.
    /// </summary>
    public static class SecretReferenceServiceCollectionExtensions
    {
        public static IServiceCollection AddSecretReferenceResolver(
            this IServiceCollection services,
            Action<SecretResolverOptions>? configure = null)
        {
            ArgumentNullException.ThrowIfNull(services);

            if (configure is not null)
                services.Configure(configure);
            else
                services.Configure<SecretResolverOptions>(_ => { });

            services.AddSingleton<IMemoryCache>(sp =>
                new MemoryCache(new MemoryCacheOptions
                {
                    SizeLimit = sp.GetRequiredService<IOptions<SecretResolverOptions>>().Value.SizeLimit
                }));

            services.AddSingleton<ISecretReferenceProvider, EnvironmentSecretReferenceProvider>();
            services.AddSingleton<ISecretReferenceProvider, FileSecretReferenceProvider>();
            services.AddSingleton<ISecretReferenceProvider, AwsSecretsManagerReferenceProvider>();
            // تسجيل مزود أزور مغلفاً بإعادة المحاولة وقاطع الدائرة
            services.AddSingleton<ISecretReferenceProvider>(sp =>
            {
                var inner = new AzureKeyVaultReferenceProvider(
                    sp.GetRequiredService<SecretClient>(),
                    sp.GetRequiredService<IOptions<AzureKeyVaultManagerOptions>>(),
                    sp.GetRequiredService<ILogger<AzureKeyVaultReferenceProvider>>());

                var retry = new RetrySecretReferenceProvider(
                    inner,
                    sp.GetRequiredService<IOptions<SecretsRetryOptions>>(),
                    sp.GetRequiredService<ILogger<RetrySecretReferenceProvider>>());

                return new CircuitBreakerSecretReferenceProvider(
                    retry,
                    sp.GetRequiredService<IOptions<CircuitBreakerOptions>>(),
                    sp.GetRequiredService<ILogger<CircuitBreakerSecretReferenceProvider>>());
            });

            // تسجيل مزود جوجل مغلفاً بنفس الطريقة
            services.AddSingleton<ISecretReferenceProvider>(sp =>
            {
                var inner = new GoogleSecretManagerReferenceProvider(
                    sp.GetRequiredService<SecretManagerServiceClient>(),
                    sp.GetRequiredService<ILogger<GoogleSecretManagerReferenceProvider>>());

                var retry = new RetrySecretReferenceProvider(
                    inner,
                    sp.GetRequiredService<IOptions<SecretsRetryOptions>>(),
                    sp.GetRequiredService<ILogger<RetrySecretReferenceProvider>>());

                return new CircuitBreakerSecretReferenceProvider(
                    retry,
                    sp.GetRequiredService<IOptions<CircuitBreakerOptions>>(),
                    sp.GetRequiredService<ILogger<CircuitBreakerSecretReferenceProvider>>());
            });

            services.AddSingleton<CompositeSecretResolver>();
            services.AddSingleton<ISecretResolver>(sp =>
                sp.GetRequiredService<CompositeSecretResolver>());

            return services;
        }
        
    }

}
