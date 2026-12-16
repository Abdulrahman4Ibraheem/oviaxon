
namespace OVIAXON.Infrastructure.Cloud
{

    internal interface ISecretsClientManager
    {
        CloudProvider Provider { get; }

        SecretProviderFeatures Features { get; }


        // ============================================================
        // SECRET CREATION
        // ============================================================

        Task<SecretMetadata> CreateSecretAsync(
            SecretCreateRequest request,
            CancellationToken cancellationToken = default);


        // ============================================================
        // SECRET RETRIEVAL
        // ============================================================

        Task<SecretMetadata> GetSecretMetadataAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);

        Task<SecretValueResult> GetSecretValueAsync(
            SecretId secretId,
            SecretVersionSelector? versionSelector = null,
            CancellationToken cancellationToken = default);


        // ============================================================
        // SECRET VERSION MANAGEMENT
        // ============================================================

        Task<SecretVersionMetadata> AddSecretVersionAsync(
            SecretId secretId,
            ReadOnlyMemory<byte> secretValue,
            SecretVersionCreateOptions? options = null,
            CancellationToken cancellationToken = default);

        Task<SecretVersionMetadata> GetSecretVersionMetadataAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);


        // ============================================================
        // SECRET METADATA MANAGEMENT
        // ============================================================

        Task<SecretMetadata> UpdateSecretMetadataAsync(
            SecretId secretId,
            SecretMetadataUpdate update,
            CancellationToken cancellationToken = default);


        // ============================================================
        // SECRET DELETION
        // ============================================================

        Task<SecretDeletionResult> DeleteSecretAsync(
            SecretId secretId,
            SecretDeleteOptions options,
            CancellationToken cancellationToken = default);


        // ============================================================
        // SECRET LISTING & PAGINATION
        // ============================================================

        IAsyncEnumerable<SecretMetadata> ListSecretsAsync(
            SecretListOptions? options = null,
            CancellationToken cancellationToken = default);


        // ============================================================
        // SECRET VERSION LISTING
        // ============================================================

        IAsyncEnumerable<SecretVersionMetadata> ListSecretVersionsAsync(
            SecretId secretId,
            SecretVersionListOptions? options = null,
            CancellationToken cancellationToken = default);


        // ============================================================
        // BATCH SECRET RETRIEVAL
        // ============================================================

        Task<SecretBatchReadResult> GetSecretValuesAsync(
            IReadOnlyCollection<SecretValueRequest> requests,
            SecretBatchReadOptions? options = null,
            CancellationToken cancellationToken = default);

    }

}
