
namespace OVIAXON.Infrastructure.Services.Security
{
    internal sealed class PhcArgon2Record : IEquatable<PhcArgon2Record>
    {
        private readonly byte[] _salt;
        private readonly byte[] _hash;
        private readonly byte[]? _keyId;
        private readonly byte[]? _data;
        private readonly IReadOnlyDictionary<string, string> _extraParameters;

        public string Variant { get; }
        public byte Version { get; }
        public int MemoryKiB { get; }
        public int Iterations { get; }
        public int Parallelism { get; }
        public int HashLength { get; }

        public ReadOnlyMemory<byte> Salt => _salt;
        public ReadOnlyMemory<byte> Hash => _hash;
        public ReadOnlyMemory<byte>? KeyId => _keyId is null ? null : _keyId;
        public ReadOnlyMemory<byte>? Data => _data is null ? null : _data;
        public IReadOnlyDictionary<string, string> ExtraParameters => _extraParameters;


        public PhcArgon2Record(
            string variant,
            byte version,
            int memoryKiB,
            int iterations,
            int parallelism,
            int hashLength,
            byte[] salt,
            byte[] hash,
            byte[]? keyId = null,
            byte[]? data = null,
            IReadOnlyDictionary<string, string>? extraParameters = null)
        {

            Variant = PhcArgon2Parser.NormalizeVariantOrThrow(variant);
            Version = PhcArgon2Parser.ValidateVersionOrThrow(version);
            MemoryKiB = PhcArgon2Parser.ValidatePositiveOrThrow(memoryKiB, nameof(memoryKiB));
            Iterations = PhcArgon2Parser.ValidatePositiveOrThrow(iterations, nameof(iterations));
            Parallelism = PhcArgon2Parser.ValidatePositiveOrThrow(parallelism, nameof(parallelism));

            if (salt is null || salt.Length == 0)
                throw new ArgumentException("Salt is required.", nameof(salt));
            if (hash is null || hash.Length == 0)
                throw new ArgumentException("Hash is required.", nameof(hash));

            HashLength = PhcArgon2Parser.ValidateHashLengthOrThrow(hashLength == 0 ? hash.Length : hashLength, hash.Length);

            _salt = CloneBytes(salt);
            _hash = CloneBytes(hash);
            _keyId = keyId is null ? null : PhcArgon2Parser.ValidateNonEmptyBytesOrThrow(keyId, nameof(keyId));
            _data = data is null ? null : PhcArgon2Parser.ValidateNonEmptyBytesOrThrow(data, nameof(data));
            _extraParameters = PhcArgon2Parser.SnapshotExtraParameters(extraParameters);
        }

        public string ToPhcString() => PhcArgon2Parser.Build(this);
        public string Normalize() => PhcArgon2Parser.Normalize(this);

        public bool Equals(PhcArgon2Record? other)
        {
            if (other is null)
                return false;

            return string.Equals(Variant, other.Variant, StringComparison.OrdinalIgnoreCase)
                && Version == other.Version
                && MemoryKiB == other.MemoryKiB
                && Iterations == other.Iterations
                && Parallelism == other.Parallelism
                && HashLength == other.HashLength
                && Salt.Span.SequenceEqual(other.Salt.Span)
                && Hash.Span.SequenceEqual(other.Hash.Span)
                && MemoryEquals(KeyId, other.KeyId)
                && MemoryEquals(Data, other.Data)
                && ExtraParametersEqual(ExtraParameters, other.ExtraParameters);
        }

        public override bool Equals(object? obj)
            => obj is PhcArgon2Record other && Equals(other);

        public override int GetHashCode()
        {
            var hc = new HashCode();
            hc.Add(Variant, StringComparer.OrdinalIgnoreCase);
            hc.Add(Version);
            hc.Add(MemoryKiB);
            hc.Add(Iterations);
            hc.Add(Parallelism);
            hc.Add(HashLength);
            AddBytesHash(hc, _salt);
            AddBytesHash(hc, _hash);
            AddBytesHash(hc, _keyId);
            AddBytesHash(hc, _data);

            foreach (var kv in _extraParameters.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase).ThenBy(k => k.Key, StringComparer.Ordinal))
            {
                hc.Add(kv.Key, StringComparer.OrdinalIgnoreCase);
                hc.Add(kv.Value, StringComparer.Ordinal);
            }

            return hc.ToHashCode();
        }

        public static bool operator ==(PhcArgon2Record? left, PhcArgon2Record? right)
            => Equals(left, right);

        public static bool operator !=(PhcArgon2Record? left, PhcArgon2Record? right)
            => !Equals(left, right);

        private static byte[] CloneBytes(byte[] source)
        {
            var clone = new byte[source.Length];
            Buffer.BlockCopy(source, 0, clone, 0, source.Length);
            return clone;
        }

        private static bool MemoryEquals(ReadOnlyMemory<byte>? a, ReadOnlyMemory<byte>? b)
        {
            if (a is null || b is null)
                return a is null && b is null;

            return a.Value.Span.SequenceEqual(b.Value.Span);
        }

        private static bool ExtraParametersEqual(IReadOnlyDictionary<string, string> a, IReadOnlyDictionary<string, string> b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (a.Count != b.Count)
                return false;

            foreach (var kv in a)
            {
                if (!b.TryGetValue(kv.Key, out var value))
                    return false;

                if (!string.Equals(kv.Value, value, StringComparison.Ordinal))
                    return false;
            }

            return true;
        }

        private static void AddBytesHash(HashCode hc, byte[]? bytes)
        {
            if (bytes is null)
            {
                hc.Add(0);
                return;
            }

            hc.Add(bytes.Length);
            for (int i = 0; i < bytes.Length; i++)
                hc.Add(bytes[i]);
        }

    }

}
