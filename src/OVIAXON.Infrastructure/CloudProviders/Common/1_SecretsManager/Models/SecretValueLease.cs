
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// Owns a pooled buffer holding a secret. <see cref="Dispose"/> zeroes it and returns it to the pool.
    /// Not safe to read concurrently with Dispose; never keep a Span after disposing.
    /// </summary>
    public sealed class SecretValueLease : IDisposable
    {
        private byte[]? _buffer;
        private readonly int _length;

        internal SecretValueLease(SecretVersionReference version, byte[] rentedBuffer, int length)
        {
            Version = version;
            _buffer = rentedBuffer;
            _length = length;
        }

        public SecretVersionReference Version { get; }
        public int Length => _length;

        public ReadOnlySpan<byte> Span
        {
            get
            {
                var buffer = Volatile.Read(ref _buffer)
                    ?? throw new ObjectDisposedException(nameof(SecretValueLease));
                return new ReadOnlySpan<byte>(buffer, 0, _length);
            }
        }

        public void Dispose()
        {
            var buffer = Interlocked.Exchange(ref _buffer, null);
            if (buffer is null)
                return;

            CryptographicOperations.ZeroMemory(buffer.AsSpan(0, _length));
            ArrayPool<byte>.Shared.Return(buffer, clearArray: true);

        }

    }

}
