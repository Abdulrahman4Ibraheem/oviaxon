namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// AwsCredentialSourceOptions SecretsManagerOptions Manager provider. The IAmazonSecretsManager client must already
    /// be authenticated; this class never creates bootstrap credentials itself.
    /// </summary>
    internal sealed class AwsSecretsManagerReferenceProvider : ISecretReferenceProvider
    {
        private readonly IAmazonSecretsManager _secretsClient;
        private readonly ILogger<AwsSecretsManagerReferenceProvider> _logger;

        public AwsSecretsManagerReferenceProvider(
            IAmazonSecretsManager client,
            ILogger<AwsSecretsManagerReferenceProvider> logger)
        {
            ArgumentNullException.ThrowIfNull(client);
            ArgumentNullException.ThrowIfNull(logger);

            _secretsClient = client;
            _logger = logger;
        }

        public string Scheme => SecretReferenceSchemes.AwsSecretsManager;

        public async ValueTask<string?> ResolveAsync(
            SecretReference reference,
            CancellationToken cancellationToken = default)
        {

            ArgumentException.ThrowIfNullOrWhiteSpace(reference.Resource);

            var awsSecretVersionName = AwsSecretVersionName.ParseFromSecretReference(reference);
            var request = BuildGetSecretValueRequest(awsSecretVersionName);

            try
            {
                _logger.LogDebug("Reading secret from AWS SecretsManager.");

                var response = await _secretsClient.GetSecretValueAsync(request, cancellationToken).ConfigureAwait(false);

                // ملاحظة: استخدام is not null أكثر دقة من IsNullOrEmpty لأن السر قد يكون فارغاً (Empty)
                if (response.SecretString is not null)
                {
                    return response.SecretString;
                }

                if (response.SecretBinary is { Length: > 0 } secretBinary)
                {
                    return System.Text.Encoding.UTF8.GetString(secretBinary.ToArray());
                }

                return null;
            }
            catch (AmazonCloud_SecretManager_ResourceNotFoundException ex) // تصحيح اسم الاستثناء
            {
                _logger.LogWarning(ex, "Secret '{SecretId}' was not found in AWS Secrets Manager. VersionStage: {Stage}, VersionId: {Id}.",
                    awsSecretVersionName.SecretId, awsSecretVersionName.VersionStage ?? "AWSCURRENT", awsSecretVersionName.VersionId ?? "<latest>");
                return null;
            }
            catch (OperationCanceledException)
            {
                // 4. تمرير الإلغاء دون اعتراضه كخطأ
                _logger.LogInformation("Secret retrieval was cancelled by the caller.");
                throw;
            }
            catch (AmazonSecretsManagerException ex)
            {
                _logger.LogError(ex, "AWS SecretsManager request failed for secret '{SecretId}'. ErrorCode: {ErrorCode}, StatusCode: {StatusCode}",
                    awsSecretVersionName.SecretId, ex.ErrorCode, ex.StatusCode);

                // 5. استخدام throw; للحفاظ على الـ Stack Trace (بدون new)
                throw;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Unexpected error retrieving secret '{SecretId}' from AWS SecretsManager.", awsSecretVersionName.SecretId);

                // 6. إنشاء استثناء مخصص (Custom Exception) بدلاً من Exception العام
                throw;
            }

        }

        private static GetSecretValueRequest BuildGetSecretValueRequest(
            AwsSecretVersionName awsSecretVersionName)
        {

            ArgumentNullException.ThrowIfNull(awsSecretVersionName.SecretId);

            var request = new GetSecretValueRequest
            {
                SecretId = awsSecretVersionName.SecretId
            };

            // إذا لم يُحدد أي إصدار، استخدم المرحلة الافتراضية
            if (string.IsNullOrWhiteSpace(awsSecretVersionName.VersionStage) &&
                string.IsNullOrWhiteSpace(awsSecretVersionName.VersionId))
            {
                request.VersionStage = "AWSCURRENT";
                return request;
            }

            // إذا حُددت المرحلة فقط
            if (!string.IsNullOrWhiteSpace(awsSecretVersionName.VersionStage))
            {
                request.VersionStage = awsSecretVersionName.VersionStage;
            }

            // إذا حُدد المعرّف فقط
            if (!string.IsNullOrWhiteSpace(awsSecretVersionName.VersionId))
            {
                request.VersionId = awsSecretVersionName.VersionId;
            }

            return request;
        }


    }

}
