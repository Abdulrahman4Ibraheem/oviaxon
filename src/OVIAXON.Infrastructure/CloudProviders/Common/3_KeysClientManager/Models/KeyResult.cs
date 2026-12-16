// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    internal readonly record struct KeyResult
    {
        public bool IsSuccess { get; }
        public byte[]? Data { get; }
        public Exception? Error { get; }
        public DateTimeOffset RetrievedAt { get; }

        private KeyResult(bool ok, byte[]? data, Exception? error)
        { 
            IsSuccess = ok;
            Data = data;
            Error = error; 
            RetrievedAt = DateTimeOffset.UtcNow; 
        }

        public KeyResult(byte[]? data) : this(true, data, null) 
        { 

        }

        public KeyResult(Exception error) : this(false, null, error) 
        {

        }

    }


}
