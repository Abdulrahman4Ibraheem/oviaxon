// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    internal interface ICertificatesClient<TCertificateName> where TCertificateName : struct, ICertificatesCloudResourceName
    {
        /// <summary>
        /// يسترجع شهادة X.509 من سر أو PEM بشكل غير متزامن.
        /// </summary>
        /// <param name="certificateName">اسم الشهادة.</param>
        /// <param name="cancellationToken">رمز الإلغاء.</param>
        /// <returns>الشهادة، أو null إذا لم يوجد السر.</returns>
        /// <exception cref="SecretProviderException">عند حدوث خطأ غير متوقع.</exception>
        Task<X509Certificate2?> GetPemCertificateAsync(
            TCertificateName certificateName,
            CancellationToken cancellationToken = default);

        // جلب بيانات الشهادة
        Task<byte[]> GetPemCertificateBytesAsync(
            TCertificateName certificateName,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// يسترجع مجموعة شهادات من سر PEM قد يحتوي على عدة شهادات.
        /// </summary>
        Task<X509Certificate2Collection> GetPemCertificatesCollectionAsync(
            TCertificateName certificateKeyVersion,
            CancellationToken cancellationToken = default);

        
        /// <summary>
        /// استيراد أو رفع شهادة جديدة إلى الحاوية السحابية
        /// </summary>

        Task<TCertificateName> ImportCertificateAsync(
            TCertificateName certificateName,
            ReadOnlyMemory<byte> pfxOrPemData,
            string? password = null,
            CertificateProperties? properties = null,
            CancellationToken cancellationToken = default);


        // التحقق من صحة الشهادة
        Task<bool> IsCertificateValidAsync(
            TCertificateName certificateName,
            CancellationToken cancellationToken = default);




        // -----------------------------------= PERFECT GET CERTIFICATES =-------------------------------
        
        /// <summary>
        /// يجلب عدة شهادات من الأسرار بشكل متوازٍ مع معالجة أخطاء فردية.
        /// </summary>
        /// <param name="certificateKeysVersions">المفاتيح التي تحدد أسرار الشهادات.</param>
        /// <param name="maxDegreeOfParallelism">أقصى درجة توازٍ.</param>
        /// <param name="cancellationToken">رمز الإلغاء.</param>
        /// <returns>قاموس للنتائج لكل مفتاح.</returns>
        Task<IReadOnlyDictionary<TCertificateName, CertificateResult>> GetPemCertificatesPerfectAsync(
            IEnumerable<TCertificateName> certificatesNames,
            int maxDegreeOfParallelism = 10,
            CancellationToken cancellationToken = default);



        // ====================================== Lifecycle & CSR (Certificate Signing Request)
        /// <summary>
        /// يبدأ عملية إصدار شهادة جديدة من مزود سحابي (Long Running Operation)
        /// </summary>
        Task<TCertificateName> StartCreateCertificateAsync(
            TCertificateName certificateName, 
            CertificatePolicy policy, 
            CancellationToken cancellationToken = default);

        Task DeleteCertificateAsync(
            TCertificateName certificateName,
            bool purgeImmediately = false,
            CancellationToken cancellationToken = default);
        Task UpdateCertificatePropertiesAsync(
            TCertificateName certificateName, 
            CertificateProperties properties, 
            CancellationToken cancellationToken = default);


        // ====================================== Listing
        IAsyncEnumerable<TCertificateName> ListCertificatesAsync(
            CancellationToken cancellationToken = default);

    }


}
