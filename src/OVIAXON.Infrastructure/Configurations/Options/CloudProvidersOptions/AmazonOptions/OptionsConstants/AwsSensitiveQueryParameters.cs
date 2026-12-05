namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    internal static class AwsSensitiveQueryParameters
    {

        public static HashSet<string> CreateDefault()
        {
            return new(StringComparer.OrdinalIgnoreCase)
            {
                // معاملات التوقيع والإصدار 4 (SigV4) للروابط الموقعة مسبقاً (Presigned URLs)
                "X-Amz-Signature",          // التوقيع الرقمي نفسه
                "X-Amz-Credential",         // معرّف مفتاح الوصول (Access Key ID) مع النطاق
                "X-Amz-Security-Token",     // رمز الجلسة المؤقت من خدمة STS
                "X-Amz-SignedHeaders",      // رؤوس الطلب التي تم توقيعها

                // معاملات الإصدار 2 (SigV2) القديمة
                "AWSAccessKeyId",           // معرّف مفتاح الوصول
                "Signature",                // التوقيع الرقمي (في الإصدار الثاني)

                // معاملات عامة شائعة قد تحتوي على بيانات حساسة
                "key",                      // قد يُستخدم في بعض الخدمات (مثل API Gateway)
                "access_token"              // رمز وصول OAuth
            };
        }

    }

}