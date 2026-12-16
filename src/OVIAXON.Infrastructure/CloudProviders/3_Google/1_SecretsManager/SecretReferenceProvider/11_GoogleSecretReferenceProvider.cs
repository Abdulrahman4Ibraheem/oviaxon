using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed partial class GoogleSecretReferenceProvider : ISecretReferenceProvider
    {
        private const int ResourceNameStackBufferLength = 256;

        private readonly ISecretValueLeaseReader _leaseReader;
        private readonly ILogger<GoogleSecretReferenceProvider> _logger;

        public GoogleSecretReferenceProvider(
            ISecretsClientManager manager,
            ILogger<GoogleSecretReferenceProvider> logger)
        {
            ArgumentNullException.ThrowIfNull(manager);
            ArgumentNullException.ThrowIfNull(logger);

            _leaseReader = manager as ISecretValueLeaseReader
                ?? throw new ArgumentException(
                    $"{nameof(ISecretsClientManager)} must implement {nameof(ISecretValueLeaseReader)}.",
                    nameof(manager));

            _logger = logger;
        }

        public string Scheme => SecretReferenceSchemes.GoogleSecretManager;

        public async ValueTask<string?> ResolveAsync(
            SecretReference reference,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference.Resource);

            var request = BuildRequest(reference);

            // ✅ CA1873 محمي: نمرر name نفسه، وليس ToResourceName()
            if (_logger.IsEnabled(Microsoft.Extensions.Logging.LogLevel.Debug))
            {
                LogReadingSecretVersion(request.Name);
            }

            try
            {
                var lease = await _leaseReader
                    .GetSecretValueLeaseAsync(request.Id, request.Selector, cancellationToken)
                    .ConfigureAwait(false);


                using (lease)
                {
                    return Encoding.UTF8.GetString(lease.Span);
                }

            }
            catch (SecretVersionNotFoundException)  // ← قبل الأب مباشرة
            {
                // قرار واعٍ: هل نعيد null أم نرمي؟
                LogVersionNotFound(reference.Resource);

                // خيار (أ): أعد null — لكن مع سجل مميّز
                return null;

                // خيار (ب): ارمِ — لأن المتصل طلب نسخة صريحة وتوقع وجودها
                // throw;
            }
            catch (SecretNotFoundException) // شبكة أمان إن استُخدم Get بدل Try
            {
                LogRpcNotFound(reference.Resource);
                return null;
            }
            catch (SecretProviderException ex)
            {
                LogOperationFailed(reference.Resource, ex);
                throw;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogUnexpectedError(reference.Resource, ex);
                throw new SecretProviderException(
                    $"Unexpected error retrieving secret reference '{reference.Resource}'.", ex);
            }

        }

        private static Request BuildRequest(SecretReference reference)
        {
            var name = GoogleSecretVersionName.ParseFromSecretReference(reference);

            Span<char> buffer = stackalloc char[ResourceNameStackBufferLength];

            SecretId id;
            if (name.TryFormatResourceName(buffer, out int written))
            {
                id = new SecretId(CloudProvider.Google, buffer[..written]);
            }
            else
            {
                var longName = name.ToResourceName();
                id = new SecretId(CloudProvider.Google, longName.AsSpan());
            }

            var selector = name.VersionId == GoogleSecretVersionAliases.Latest
                ? (SecretVersionSelector)new SecretVersionSelector.Latest()
                : new SecretVersionSelector.ById(name.VersionId);

            return new Request(id, selector, name);
        }

        private readonly record struct Request(
            SecretId Id,
            SecretVersionSelector Selector,
            GoogleSecretVersionName Name);

        // ═══════════════════════════════════════════════════════════════
        //  Logging — EventId في نطاق مخصص (1300–1399) لتجنب التصادم
        // ═══════════════════════════════════════════════════════════════

        [LoggerMessage(EventId = 1300, Level = Microsoft.Extensions.Logging.LogLevel.Debug,
            Message = "Reading secret version {resource} from Google Secret Manager.")]
        private partial void LogReadingSecretVersion(GoogleSecretVersionName resource);


        [LoggerMessage(EventId = 1301, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
            Message = "Secret '{resource}' not found.")]
        private partial void LogRpcNotFound(string resource);


        [LoggerMessage(EventId = 1302, Level = Microsoft.Extensions.Logging.LogLevel.Warning,
        Message = "Secret version not found for reference '{Resource}'.")]
        private partial void LogVersionNotFound(string resource);


        [LoggerMessage(EventId = 1303, Level = Microsoft.Extensions.Logging.LogLevel.Error,
            Message = "Failed to retrieve secret reference '{resource}'.")]
        private partial void LogOperationFailed(string resource, Exception ex);

        [LoggerMessage(EventId = 1304, Level = Microsoft.Extensions.Logging.LogLevel.Error,
            Message = "Unexpected error retrieving secret reference '{resource}'.")]
        private partial void LogUnexpectedError(string resource, Exception ex);


    }

}
