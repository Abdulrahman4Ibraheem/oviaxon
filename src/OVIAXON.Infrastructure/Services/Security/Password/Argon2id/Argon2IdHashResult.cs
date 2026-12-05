
namespace OVIAXON.Infrastructure.Services.Security
{

    internal sealed class Argon2IdHashResult
    {
        private readonly byte[] _salt;
        private readonly byte[] _hash;

        public string Algorithm { get; }
        public byte Version { get; }
        public int MemoryKiB { get; }
        public int Iterations { get; }
        public int Parallelism { get; }
        public int HashLength { get; }

        public ReadOnlyMemory<byte> Salt => _salt;
        public ReadOnlyMemory<byte> Hash => _hash;

        public Argon2IdHashResult(
            string algorithm,
            byte version,
            int memoryKiB,
            int iterations,
            int parallelism,
            int hashLength,
            byte[] salt,
            byte[] hash)
        {

            if (string.IsNullOrWhiteSpace(algorithm))
                throw new ArgumentException("Algorithm is required.", nameof(algorithm));

            if (!System.Enum.TryParse<Argon2Enums.Argon2idTypes>(algorithm.Trim().AsSpan(), out _))
                throw new ArgumentOutOfRangeException(nameof(algorithm), "algorithm is supported.");

            if (!System.Enum.IsDefined(typeof(Argon2Enums.Argon2idVersions), version))
                throw new ArgumentOutOfRangeException(nameof(version), "VersionId is invalid.");

            if (memoryKiB <= 0)
                throw new ArgumentOutOfRangeException(nameof(memoryKiB));

            if (iterations <= 0)
                throw new ArgumentOutOfRangeException(nameof(iterations));

            if (parallelism <= 0)
                throw new ArgumentOutOfRangeException(nameof(parallelism));

            if (hashLength <= 0)
                throw new ArgumentOutOfRangeException(nameof(hashLength));

            if (salt is null || salt.Length == 0)
                throw new ArgumentException("Salt is required.", nameof(salt));

            if (hash is null || hash.Length == 0)
                throw new ArgumentException("Hash is required.", nameof(hash));

            if (hash.Length != hashLength)
                throw new ArgumentException("HashLength must match the actual hash length.", nameof(hashLength));

            Algorithm = algorithm;
            Version = version;
            MemoryKiB = memoryKiB;
            Iterations = iterations;
            Parallelism = parallelism;
            HashLength = hashLength;

            _salt = (byte[])salt.Clone();
            _hash = (byte[])hash.Clone();
        }

        public Argon2IdHashResult Clone() =>
            new(Algorithm, Version, MemoryKiB, Iterations, Parallelism, HashLength, _salt, _hash);

    }


}


