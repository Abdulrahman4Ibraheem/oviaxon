#nullable enable

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Binary;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    static class GoogleOptionsDependencies
    {
        public static IServiceCollection AddGoogleCloudOptions(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            // ─── 1. بناء الشجرة ───
            var root = new GoogleCloudOptions();

            // ─── 2. تهيئة المسارات (recursively) ───
            var rootPath = configuration[GoogleConfigurationPaths.Root + ":RootPath"]
                ?? GoogleConfigurationPaths.Root;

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
