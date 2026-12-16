// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    // ------------------------------------ IClient INTERFACES -----------------------------------
    internal interface ISecretsClient<TSecretName> where TSecretName : struct, ISecretsCloudResourceName
    {

        /// <summary>
        /// يسترجع قيمة السر بشكل غير متزامن.
        /// </summary>
        /// <param name="secretName"> (يعتمد على المزود).</param>
        /// <param name="cancellationToken">رمز الإلغاء.</param>
        /// <returns>قيمة السر كنص، أو null إذا لم يوجد.</returns>
        /// <exception cref="SecretProviderException">عند حدوث خطأ غير متوقع.</exception>
        Task<string?> GetSecretAsync(
            TSecretName secretName,
            CancellationToken cancellationToken = default);


        Task<byte[]?> GetSecretBytesAsync(
            TSecretName secretName,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyDictionary<TSecretName, SecretResult>> GetSecretsPerfectAsync(
            IEnumerable<TSecretName> secretsNames,
            int maxDegreeOfParallelism = 10,
            CancellationToken cancellationToken = default);



        //  ================================== Lifecycle & Mutation =================================

        /// <summary>
        /// إنشاء سر جديد أو تحديث قيمته لإصدار جديد
        /// </summary>
        Task<TSecretName> SetSecretAsync(
            TSecretName secretName,
            string secretValue,
            SecretProperties tags,
            CancellationToken cancellationToken = default);

        

        // =================================== SOFT DELETE RECOVERY =================================

        /// <summary>
        /// حذف السر بجميع إصداراته أو جدولة الحذف
        /// </summary>
        Task DeleteSecretAsync(
            TSecretName secretName,
            bool purgeImmediately = false,
            CancellationToken cancellationToken = default);

        Task<TSecretName> RestoreSecretAsync(
            byte[] backup,
            CancellationToken cancellationToken = default);

        Task<TSecretName> RecoverDeletedSecretAsync(
            TSecretName secretName,
            CancellationToken cancellationToken = default);


        // =================================== UPDATE & GET PROPRTIES =================================

        Task<SecretProperties> GetSecretPropertiesAsync(
            TSecretName secretName,
            CancellationToken cancellationToken = default);
        Task UpdateSecretPropertiesAsync(
            TSecretName secretName,
            SecretProperties properties,
            CancellationToken cancellationToken = default);



        // =================================== LISTING & PAGINATION =================================

        IAsyncEnumerable<TSecretName> ListSecretsAsync(
            CancellationToken cancellationToken = default);

        IAsyncEnumerable<TSecretName> ListSecretVersionsAsync(
            TSecretName secretName,
            CancellationToken cancellationToken = default);

    }


}
