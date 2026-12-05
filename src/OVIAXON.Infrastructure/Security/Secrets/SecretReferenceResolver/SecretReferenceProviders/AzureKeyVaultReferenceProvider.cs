namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// Azure SecretId Vault provider. The SecretClient must already be authenticated.
    /// </summary>
    internal sealed class AzureKeyVaultReferenceProvider : ISecretReferenceProvider
    {

        private readonly SecretClient _secretClient;
        private readonly ILogger<AzureKeyVaultReferenceProvider> _logger;

        public AzureKeyVaultReferenceProvider(
            SecretClient secretClient,
            ILogger<AzureKeyVaultReferenceProvider> logger)
        {
            ArgumentNullException.ThrowIfNull(secretClient);
            ArgumentNullException.ThrowIfNull(logger);

            _secretClient = secretClient;
            _logger = logger;
        }

        public string Scheme
            => SecretReferenceSchemes.AzureKeyVault;
        

        public async ValueTask<string?> ResolveAsync(
            SecretReference reference,
            CancellationToken cancellationToken = default)
        {

            ArgumentException.ThrowIfNullOrWhiteSpace(reference.Resource);
            var secretVersionName = AzureSecretVersionName.ParseFromSecretReference(reference);

            try
            {
                _logger.LogDebug("Reading secret '{SecretName}' from Vault '{VaultBaseUri}'.",
                    secretVersionName.SecretName, secretVersionName.VaultBaseUri);

                var response = await _secretClient.GetSecretAsync(
                    secretVersionName.SecretName,
                    secretVersionName.VersionId,
                    cancellationToken: cancellationToken).ConfigureAwait(false);

                return response?.Value?.Value;

            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                _logger.LogWarning("Secret '{SecretName}' was not found in Azure Vault '{VaultBaseUri}'.",
                    reference.Resource, "Unknown Vault"); // استخدمنا reference.Resource كـ Fallback لتجنب NullRef
                return null;
            }
            catch (OperationCanceledException)
            {
                // 4. تمرير الإلغاء دون اعتباره خطأ
                _logger.LogInformation("Secret retrieval was cancelled by the caller.");
                throw;
            }
            catch (RequestFailedException ex)
            {
                // تغليف أخطاء Azure API في استثناء النطاق الخاص بنا مع الاحتفاظ بالـ ErrorCode
                throw new SecretResolutionException(
                    $"Azure Key Vault operation failed with status {ex.Status} (Code: {ex.ErrorCode}).", ex);
            }
            catch (Exception ex) when (ex is not SecretResolutionException and not OperationCanceledException)
            {
                // 5. تغليف أي خطأ آخر (مثل FormatException من دالة Parse) في استثناء موحد
                throw new SecretResolutionException(
                    $"Failed to resolve Azure Key Vault reference.", ex);
            }

        }

    }

}
