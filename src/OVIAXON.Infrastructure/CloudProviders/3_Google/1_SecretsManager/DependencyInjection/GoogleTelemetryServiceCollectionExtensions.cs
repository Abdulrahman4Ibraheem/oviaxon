using Microsoft.Extensions.Configuration;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    /// <summary>
    /// 
    /// </summary>
    public static class GoogleTelemetryServiceCollectionExtensions
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <param name="sectionName"></param>
        /// <returns></returns>
        public static IServiceCollection AddGoogleOpenTelemetry(
            this IServiceCollection services,
            IConfiguration configuration,
            string sectionName = "Secrets:Google:ClientManager")
        {
            
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            // القيم لازمة وقت التسجيل (لا وقت التشغيل)، فنربطها هنا مباشرة
            var t = configuration.GetSection(GoogleTelemetryOptions.SectionName).Get<GoogleTelemetryOptions>()
                    ?? new GoogleTelemetryOptions();

            services.AddOpenTelemetry()
                .ConfigureResource(
                r => r.AddService(
                    t.ServiceName ?? "app", serviceVersion: t.ServiceVersion))
                .WithMetrics(
                m =>
                {
                    if (t.EnableMetrics)
                        m.AddMeter(GoogleSecretsTelemetry.Name, GoogleSecretCache.MeterName);

                })
                .WithTracing(
                b =>
                {
                    if (t.EnableTracing)
                        b.AddSource(GoogleSecretsTelemetry.Name);
                    /* + sampler من SamplingOptions */
                }
                );

            
            return services;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection AddGoogleCloudOpenTelemetry(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            // القيم لازمة وقت التسجيل (لا وقت التشغيل)، فنربطها هنا مباشرة
            var t = configuration.GetSection(GoogleTelemetryOptions.SectionName).Get<GoogleTelemetryOptions>()
                    ?? new GoogleTelemetryOptions();

            services.AddOpenTelemetry()
                .ConfigureResource(
                r => r.AddService(
                    serviceName: t.ServiceName ?? "app",
                    serviceVersion: t.ServiceVersion))
                .WithMetrics(m =>
                {
                    if (!t.EnableMetrics)
                        return;
                    m.AddMeter(GoogleSecretsTelemetry.Name, GoogleSecretCache.MeterName);
                })
                .WithTracing(b =>
                {
                    if (!t.EnableTracing)
                        return;
                    b.AddSource(GoogleSecretsTelemetry.Name);
                    // b.SetSampler(...) من t.SamplingOptions حسب ما يخزنه GoogleSamplingOptions
                });

            services.Configure<GoogleSecretsClientManagerOptions>(configuration.GetSection(GoogleSecretsClientManagerOptions.SectionName));
            services.TryAddEnumerable(ServiceDescriptor.Singleton<
                IValidateOptions<GoogleSecretsClientManagerOptions>, GoogleSecretsClientManagerOptionsValidator>());
            services.TryAddSingleton<GoogleSecretsClientManagerFactory>();
            services.AddSingleton<ISecretsClientManagerFactory>(sp => sp.GetRequiredService<GoogleSecretsClientManagerFactory>());

            return services;
        }

    }
}
