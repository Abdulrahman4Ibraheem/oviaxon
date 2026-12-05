
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public readonly record struct SecretId
    {
        /// <summary>
        /// 
        /// </summary>
        public const int MaxLength = 2048;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="provider"></param>
        /// <param name="value"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public SecretId(CloudProvider provider, ReadOnlySpan<char> value)
        {
            // ✅ إصلاح الثغرة: فحص الطول أولاً، ثم الفحص الأمني
            if (value.Length is 0 or > MaxLength)
                throw new ArgumentException($"Secret id must be between 1 and {MaxLength} characters.", nameof(value));

            if (!value.IsNotEmptyAndSafe()) // افترض أن IsNotEmptyAndSafe تمنع الـ Whitespace والـ Zero-Width
                throw new ArgumentException("Secret id contains unsafe characters.", nameof(value));

            // 🚀 أسرع فحص للـ Enum: التحقق من النطاق الرقمي بدلاً من Reflection
            if (provider <= CloudProvider.Unknown || (int)provider > 100) // افترض أن 100 هو آخر قيمة
                throw new ArgumentOutOfRangeException(nameof(provider));

            Provider = provider;
            Value = value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        public CloudProvider Provider { get; }

        /// <summary>
        /// 
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// 
        /// </summary>
        public bool IsDefault => Value is null;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString() => Value ?? string.Empty;
    }

    
}
