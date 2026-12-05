using OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    static class AzureOptionsDependencies
    {
        public static IServiceCollection AddAzureCloudOptions(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            // ─── 1. بناء الشجرة ───
            var root = new AzureCloudOptions();

            // ─── 2. تهيئة المسارات (recursively) ───
            var rootPath = configuration[AzureConfigurationPaths.Root + ":RootPath"]
                ?? AzureConfigurationPaths.Root;

            root.Initialize(rootPath);

            // ─── 3. الربط بقيم appsettings.json ───
            root.Bind(configuration);

            // ─── 4. تسجيل الشجرة كـ Singleton (مصدر الحقيقة) ───
            services.AddSingleton(root);

            // ─── 5. تسجيل العقد الفرعية كـ Singletons ───
            // (اختياري — للتسهيل على الـ consumers)
            services.AddSingleton(root.DefaultsOptions);
            services.AddSingleton(root.AuthenticationOptions);
            services.AddSingleton(root.ClientOptions);
            services.AddSingleton(root.NetworkOptions);
            services.AddSingleton(root.SecurityOptions);
            services.AddSingleton(root.RetryOptions);
            services.AddSingleton(root.ResilienceOptions);
            services.AddSingleton(root.TimeoutsOptions);
            // ... إلخ

            return services;
        }

    }

}
