// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{



    internal interface IKeysClient<TKeyName> where TKeyName : struct, IKeysCloudResourceName
    {

        
        // ================================== Symmetric Cryptography ===================================
        
        /// <summary>
        /// يقوم بتشفير البيانات باستخدام مفتاح KMS المحدد.
        /// </summary>
        /// <param name="key">مفتاح KMS مع الإصدار.</param>
        /// <param name="plaintext">البيانات النصية للتشفير.</param>
        /// <param name="cancellationToken">رمز الإلغاء.</param>
        /// <returns>البيانات المشفرة.</returns>
        Task<byte[]> SymmetricEncryptAsync(
            TKeyName keyName,
            byte[] plaintext,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// يقوم بفك تشفير البيانات باستخدام مفتاح KMS المحدد.
        /// </summary>
        Task<byte[]> SymmetricDecryptAsync(
            TKeyName keyName,
            byte[] ciphertext,
            CancellationToken cancellationToken = default);


        // 2. Asymmetric Cryptography (RSA/EC)
        Task<byte[]> AsymmetricEncryptAsync(
            TKeyName keyName,
            byte[] plaintext, 
            CancellationToken cancellationToken = default);
        Task<byte[]> AsymmetricDecryptAsync(
            TKeyName keyName,
            byte[] ciphertext, 
            CancellationToken cancellationToken = default);

        // ===================================== Sign & Verify =====================================
        /// <summary>
        /// يقوم بتوقيع البيانات رقميًا باستخدام مفتاح KMS.
        /// </summary>
        Task<byte[]> SignAsync(
            TKeyName keyName,
            byte[] digest,
            CancellationToken cancellationToken = default);
        /// <summary>
        /// يتحقق من صحة التوقيع الرقمي للبيانات باستخدام مفتاح KMS.
        /// </summary>
        Task<bool> VerifySignatureAsync(
            TKeyName keyName,
            byte[] data,
            byte[] signature,
            CancellationToken cancellationToken = default);


        // 4. Public Key
        /// <summary>
        /// يجلب المفتاح العام من KMS.
        /// </summary>
        Task<byte[]> GetPublicKeyAsync(
            TKeyName keyName,
            CancellationToken cancellationToken = default);

        //  ==================================== Bulk Operations ====================================
        
        /// <summary>
        /// ينفذ عملية تشفير لعدة نصوص بشكل متوازٍ مع معالجة أخطاء فردية.
        /// </summary>
        Task<IReadOnlyDictionary<TKeyName, KeyResult>> EncryptBulkAsync(
            IEnumerable<TKeyName> keysNames,
            IEnumerable<byte[]> plaintexts,
            int maxDegreeOfParallelism = 10,
            CancellationToken cancellationToken = default);


        // =================================== Key Lifecycle & SecretRotationOptions ===================================
        
        Task<TKeyName> CreateKeyAsync(
            TKeyName keyName,
            KeyProperties? properties = null, 
            CancellationToken cancellationToken = default);
        
        Task<TKeyName> RotateKeyAsync(
            TKeyName keyName,
            CancellationToken cancellationToken = default);
        
        Task DeleteKeyAsync(TKeyName keyName, 
            bool purgeImmediately = false,
            CancellationToken cancellationToken = default);
        
        Task UpdateKeyPropertiesAsync(
            TKeyName keyName,
            KeyProperties properties,
            CancellationToken cancellationToken = default);

        // ============================== [] 7. Listing
        IAsyncEnumerable<TKeyName> ListKeysAsync(
            CancellationToken cancellationToken = default);

    }


}
