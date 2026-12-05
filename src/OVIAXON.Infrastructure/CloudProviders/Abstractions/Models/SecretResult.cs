// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    // ═════════════════════════════════════════════════════════════════════════════════════════════════
    //  RESULT TYPES (immutable, thread-safe, allocation-friendly)
    // ═════════════════════════════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// نتيجة جلب سر واحد، تحتوي على القيمة أو تفاصيل الخطأ لتمكين المتصل من معالجة الفشل بدقة.
    /// </summary>

    internal readonly record struct SecretResult
    {
        public bool IsSuccess { get; }
        public string? Value { get; }
        public byte[]? Bytes { get; }
        public Exception? Error { get; }
        public DateTimeOffset RetrievedAt { get; }

        private SecretResult(bool ok, string? value, byte[]? bytes, Exception? error)
        {
            IsSuccess = ok; 
            Value = value;
            Bytes = bytes; 
            Error = error;
            RetrievedAt = DateTimeOffset.UtcNow;
        }

        public SecretResult(string? value) : this(true, value, null, null) { }
        public SecretResult(byte[]? bytes) : this(true, null, bytes, null) { }
        public SecretResult(Exception error) : this(false, null, null, error) { }

        public void Deconstruct(out bool ok, out string? value, out Exception? error)
        { 
            ok = IsSuccess;
            value = Value; 
            error = Error;
        }

    }

}
