
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// Per-item results in request order. Dispose it when you are done: it overwrites the secret
    /// bytes it owns, so do not use any <see cref="SecretValueResult.Value"/> after disposal.
    /// </summary>
    public sealed class SecretBatchReadResult : IDisposable
    {
        private int _disposed;

        internal SecretBatchReadResult(SecretBatchItemResult[] items)
        {
            Items = items;
            var ok = 0;
            foreach (var item in items)
                if (item.IsSuccess) ok++;
            SuccessCount = ok;
        }

        /// <summary>
        /// 
        /// </summary>
        public IReadOnlyList<SecretBatchItemResult> Items { get; }

        /// <summary>
        /// 
        /// </summary>
        public int SuccessCount { get; }

        /// <summary>
        /// 
        /// </summary>
        public int FailureCount => Items.Count - SuccessCount;

        /// <summary>
        /// 
        /// </summary>
        public bool HasFailures => FailureCount > 0;

        /// <summary>
        /// Dispose all the resources
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return;
            foreach (var item in Items)
                if (item.Value is { } value)
                    ZeroValue(value.Value);
        }

        internal static void ZeroValue(ReadOnlyMemory<byte> memory)
        {
            if (MemoryMarshal.TryGetArray(memory, out ArraySegment<byte> segment) && segment.Array is not null)
                CryptographicOperations.ZeroMemory(segment.Array.AsSpan(segment.Offset, segment.Count));
        }

    }

}
