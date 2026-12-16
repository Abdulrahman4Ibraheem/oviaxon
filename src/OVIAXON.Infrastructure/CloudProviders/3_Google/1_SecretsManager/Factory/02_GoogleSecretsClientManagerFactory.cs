using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed class GoogleSecretsClientManagerFactory : ISecretsClientManagerFactory, IAsyncDisposable, IDisposable
    {
        
        private readonly Lazy<GoogleSecretsClientManagerSettings> _settings;
        private readonly Lazy<IGoogleSecretManagerClientFactory> _clientsManagerPool;
        private readonly Lazy<GoogleSecretsClientManager> _secretsManager;

        public GoogleSecretsClientManagerFactory(
            GoogleCredentialFactory credentials,
            IOptions<GoogleCloudOptions> cloud,
            ILoggerFactory loggerFactory)
        {

            var cloudOptions = cloud.Value;
            
            // Lazy — لا ينفجر التطبيق إن كانت الخدمة معطّلة/غير مستخدمة
            _settings = new(() => SecretsClientSettingsResolver.Resolve(cloudOptions),
                            LazyThreadSafetyMode.ExecutionAndPublication);

            _clientsManagerPool = new(() => new GoogleSecretsClientManagerPool(
                                            ct => credentials.CreateCredentialAsync(cloudOptions, ct),
                                            _settings.Value),
                                 LazyThreadSafetyMode.ExecutionAndPublication);

            _secretsManager = new(() => new GoogleSecretsClientManager(
                                    _clientsManagerPool.Value,
                                    _settings.Value,
                                    loggerFactory.CreateLogger<GoogleSecretsClientManager>()),
                           LazyThreadSafetyMode.ExecutionAndPublication);

            
        }

        public GoogleSecretsClientManager GetManager()
        {
            ThrowIfDisabled();
            return _secretsManager.Value;
        }

        public GoogleSecretsClientManagerSettings Settings => _settings.Value;


        public CloudProvider Provider => CloudProvider.Google;

        // إرجاع نفس النسخة المحسنة (Singleton) لضمان عدم إنشاء اتصالات جديدة
        public ISecretsClientManager Create()
        {
            ThrowIfDisabled();
            return _secretsManager.Value;
        }

        public async ValueTask WarmUpAsync(CancellationToken cancellationToken = default)
        {
            if (_settings.Value.IsDisabled)
                return;
            // تسخين الاتصال مسبقاً لتجنب تأخير الطلب الأول
            await _clientsManagerPool.Value.GetClientAsync(
                _settings.Value.DefaultLocationId,
                cancellationToken).ConfigureAwait(false);
        }

        private void ThrowIfDisabled()
        {
            if (_settings.Value.IsDisabled)
                throw new SecretCapabilityNotSupportedException(
                    "Google Secret Manager is disabled by configuration.", providerName: "Google");
        }

        public void Dispose()
            => DisposeAsync().AsTask().GetAwaiter().GetResult();

        public async ValueTask DisposeAsync()
        {
            // تنظيف آمن ومتزامن
            if (_secretsManager.IsValueCreated)
                await _secretsManager.Value.DisposeAsync().ConfigureAwait(false);

            if (_clientsManagerPool.IsValueCreated)
                await _clientsManagerPool.Value.DisposeAsync().ConfigureAwait(false);

        }

    }

}
