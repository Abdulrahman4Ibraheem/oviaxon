using OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    static class AwsOptionsDependencies
    {
        public static IServiceCollection AddAwsCloudOptions(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            // ─── 1. بناء الشجرة ───
            var root = new AwsCloudOptions();

            // ─── 2. تهيئة المسارات (recursively) ───
            var rootPath = configuration[AwsConfigurationPaths.Root + ":RootPath"]
                ?? AwsConfigurationPaths.Root;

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
