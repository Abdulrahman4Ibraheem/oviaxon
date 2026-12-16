
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class GoogleCredentialServiceCollectionExtensions
    {
        public static void RegisterBoundOptions<T>(
            IServiceCollection services,
            IConfiguration configuration,
            string fullSectionName) where T : class
        {
            services.AddOptions<T>()
                .Bind(configuration.GetSection(fullSectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
        }

        public static IServiceCollection AddGoogleCredentialFactory(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            // ═══════════════════════════════════════════════════════════════
            // المرحلة 1: بناء شجرة GoogleCloudOptions وتهيئتها وربطها
            // ═══════════════════════════════════════════════════════════════
            var root = BuildAndBindTree(configuration);

            // ═══════════════════════════════════════════════════════════════
            // المرحلة 2: تسجيل الشجرة وكل أبنائها كـ Singletons
            // ═══════════════════════════════════════════════════════════════
            services.AddSingleton(root);
            RegisterTreeNodes(services, root);





            // ═══════════════════════════════════════════════════════════════
            // المرحلة 3: Options مستقلة (لا تنتمي للشجرة)
            // ═══════════════════════════════════════════════════════════════
            RegisterBoundOptions<GoogleCredentialCacheOptions>(
                services, configuration, GoogleCredentialCacheOptions.SectionName);

            RegisterBoundOptions<GoogleValidationOptions>(
                services, configuration, GoogleValidationOptions.SectionName);


            // Collaborators — one registration per interface.
            //services.TryAddSingleton<IGoogleOptionsResolver, GoogleOptionsResolver>();
            services.TryAddSingleton<IGoogleCredentialFileReader, GoogleCredentialFileReader>();
            services.TryAddSingleton<IGoogleStsEndpointResolver, GoogleStsEndpointResolver>();
            services.TryAddSingleton<IGoogleExternalAccountSecurityValidator, GoogleExternalAccountSecurityValidator>();
            services.TryAddSingleton<IGoogleExternalAccountConfigBuilder, GoogleExternalAccountConfigBuilder>();
            services.TryAddSingleton<IGoogleImpersonationLifetimeValidator, GoogleImpersonationLifetimeValidator>();
            services.TryAddSingleton<IGoogleCredentialJsonValidator, GoogleCredentialJsonValidator>();
            services.TryAddSingleton<IGoogleCredentialRetryPolicy, GoogleCredentialRetryPolicy>();
            services.TryAddSingleton(TimeProvider.System);

            // Cache is IDisposable — use singleton so DI disposes it.
            services.TryAddSingleton<IGoogleCredentialCache, GoogleCredentialCache>();

            // Dependencies bundle
            // ═══════════════════════════════════════════════════════════════
            // المرحلة 5: Dependencies + Factory
            // ═══════════════════════════════════════════════════════════════
            services.TryAddSingleton<GoogleCredentialFactoryDependencies>(sp =>
                new GoogleCredentialFactoryDependencies(
                    sp.GetRequiredService<ISecretResolver>(),
                    sp.GetRequiredService<IGoogleCredentialFileReader>(),
                    sp.GetRequiredService<IGoogleExternalAccountConfigBuilder>(),
                    sp.GetRequiredService<IGoogleStsEndpointResolver>(),
                    sp.GetRequiredService<IGoogleImpersonationLifetimeValidator>(),
                    sp.GetRequiredService<IGoogleCredentialJsonValidator>(),
                    sp.GetRequiredService<IGoogleCredentialCache>(),
                    sp.GetRequiredService<IGoogleCredentialRetryPolicy>(),
                    sp.GetRequiredService<IGoogleOptionsResolver>(),
                    sp.GetRequiredService<TimeProvider>()));

            services.TryAddSingleton<GoogleCredentialFactory>();

            return services;
        }


        private static GoogleCloudOptions BuildAndBindTree(IConfiguration configuration)
        {

            // 1. Determine root path — allows multi-tenant deployments to override.
            var rootPath = configuration[GoogleConfigurationPaths.RootPathOverrideKey];

            if (string.IsNullOrWhiteSpace(rootPath))
            {
                rootPath = GoogleConfigurationPaths.Root;
            }

            // 2. Create the root node.
            var root = new GoogleCloudOptions();

            // 3. Initialize recursively — sets FullSectionName on every node.
            //    Throws if any child fails to define SectionKeyName.
            root.Initialize(rootPath);

            // 4. Bind values from IConfiguration into the tree.
            //    After this call, every property reflects appsettings.json.
            root.Bind(configuration);

            return root;
        }

        /// <summary>
        /// Registers every node of the tree as a singleton, so consumers can
        /// inject the exact sub-options they need without traversing the tree.
        /// </summary>
        private static void RegisterTreeNodes(
            IServiceCollection services,
            GoogleCloudOptions root)
        {
            // Root already registered by caller.
            services.AddSingleton(root.DefaultsOptions);
            services.AddSingleton(root.AuthenticationOptions);
            services.AddSingleton(root.ClientOptions);
            services.AddSingleton(root.NetworkOptions);
            services.AddSingleton(root.SecurityOptions);
            services.AddSingleton(root.RetryOptions);
            services.AddSingleton(root.ResilienceOptions);
            services.AddSingleton(root.TimeoutsOptions);
            services.AddSingleton(root.DiagnosticsOptions);
            services.AddSingleton(root.TelemetryOptions);
            services.AddSingleton(root.QuotaOptions);
            services.AddSingleton(root.KillSwitchOptions);
            services.AddSingleton(root.ValidationOptions);
            services.AddSingleton(root.ServicesManagers);

            // ─── Authentication sub-nodes ───
            var auth = root.AuthenticationOptions;
            services.AddSingleton(auth.ServiceAccountOptions);
            services.AddSingleton(auth.ExternalAccountOptions);
            services.AddSingleton(auth.ExternalAccountAuthorizedUserOptions);
            services.AddSingleton(auth.ImpersonatedServiceAccountOptions);
            services.AddSingleton(auth.AuthorizedUserOptions);
            services.AddSingleton(auth.ComputeEngineOptions);
            services.AddSingleton(auth.AccessTokenOptions);
            services.AddSingleton(auth.DomainWideDelegationOptions);

            // ─── Service managers sub-nodes (اختياري، حسب الحاجة) ───
            var svc = root.ServicesManagers;
            services.AddSingleton(svc.SecretsManagerOptions);
            services.AddSingleton(svc.KeysManagerOptions);
            services.AddSingleton(svc.CertificatesManagerOptions);
            services.AddSingleton(svc.ParameterManagerOptions);
            services.AddSingleton(svc.StorageManagerOptions);
            services.AddSingleton(svc.FirestoreManagerOptions);
            services.AddSingleton(svc.DatastoreManagerOptions);
            services.AddSingleton(svc.CloudTasksManagerOptions);
            services.AddSingleton(svc.PubSubManagerOptions);
            services.AddSingleton(svc.IamCredentialsManagerOptions);
            services.AddSingleton(svc.SecurityCommandCenterManagerOptions);
            services.AddSingleton(svc.MonitoringManagerOptions);
            services.AddSingleton(svc.ComputeManagerOptions);
            services.AddSingleton(svc.NetworksManagerOptions);
            services.AddSingleton(svc.ResourceManagerOptions);
        }

    }

}


