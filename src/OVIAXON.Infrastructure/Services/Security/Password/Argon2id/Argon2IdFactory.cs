

namespace OVIAXON.Infrastructure.Services.Security
{

    internal static class Argon2IdFactory
    {

        public const string Algorithm = "argon2id";
        public const byte DefaultVersion = 19;
        public const int DefaultSaltBytes = 16;
        public const int DefaultHashBytes = 32;
        public const int DefaultIterations = 3;
        public const int DefaultMemoryKiB = 64 * 1024;
        public const int DefaultParallelism = 2;


        public static byte[] GenerateSalt(int saltBytes = DefaultSaltBytes)
        {
            if (saltBytes <= 0)
                throw new ArgumentOutOfRangeException(nameof(saltBytes));

            Span<byte> salt = saltBytes <= 64 ? stackalloc byte[saltBytes] : new byte[saltBytes];

            RandomNumberGenerator.Fill(salt);

            return salt.ToArray();
        }

        public static string HashPasswordToPhc(
            string password,
            int iterations = DefaultIterations,
            int memoryKiB = DefaultMemoryKiB,
            int parallelism = DefaultParallelism,
            int hashBytes = DefaultHashBytes,
            byte[]? salt = null,
            byte[]? pepper = null,
            byte version = DefaultVersion)
        {
            var result = HashPassword(password, iterations, memoryKiB, parallelism, hashBytes, salt, pepper, version);
            return ToPhcString(result);
        }

        public static Argon2IdHashResult HashPassword(
            string password,
            int iterations = DefaultIterations,
            int memoryKiB = DefaultMemoryKiB,
            int parallelism = DefaultParallelism,
            int hashBytes = DefaultHashBytes,
            byte[]? salt = null,
            byte[]? pepper = null,
            byte version = DefaultVersion)
        {

            ValidatePassword(password);
            ValidateParams(iterations, memoryKiB, parallelism, hashBytes, version);

            salt ??= GenerateSalt(DefaultSaltBytes);

            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[]? pepperBytes = pepper is { Length: > 0 } ? (byte[])pepper.Clone() : null;

            try
            {
                byte[] input = Combine(passwordBytes, pepperBytes);

                var argon2 = new Argon2id(input)
                {
                    Salt = salt,
                    Iterations = iterations,
                    MemorySize = memoryKiB,
                    DegreeOfParallelism = parallelism
                };

                byte[] hash = argon2.GetBytes(hashBytes);

                return new Argon2IdHashResult(
                    Algorithm,
                    version,
                    memoryKiB,
                    iterations,
                    parallelism,
                    hashBytes,
                    salt,
                    hash);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(passwordBytes);

                if (pepperBytes is not null)
                    CryptographicOperations.ZeroMemory(pepperBytes);
            }
        }

        public static bool TryHashPassword(
            string? password,
            out Argon2IdHashResult? result,
            out string? error,
            int iterations = DefaultIterations,
            int memoryKiB = DefaultMemoryKiB,
            int parallelism = DefaultParallelism,
            int hashBytes = DefaultHashBytes,
            byte[]? salt = null,
            byte[]? pepper = null,
            byte version = DefaultVersion)
        {
            result = null;
            error = null;

            try
            {
                if (string.IsNullOrWhiteSpace(password))
                    throw new ArgumentNullException(nameof(password));

                result = HashPassword(password, iterations, memoryKiB, parallelism, hashBytes, salt, pepper, version);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static bool VerifyPassword(
            string password,
            Argon2IdHashResult stored,
            byte[]? pepper = null)
        {

            if (stored is null)
                throw new ArgumentNullException(nameof(stored));

            ValidatePassword(password);

            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[]? pepperBytes = pepper is { Length: > 0 } ? (byte[])pepper.Clone() : null;

            try
            {
                byte[] input = Combine(passwordBytes, pepperBytes);

                var argon2 = new Argon2id(input)
                {
                    Salt = stored.Salt.ToArray(),
                    Iterations = stored.Iterations,
                    MemorySize = stored.MemoryKiB,
                    DegreeOfParallelism = stored.Parallelism
                };

                byte[] computed = argon2.GetBytes(stored.HashLength);

                try
                {
                    return CryptographicOperations.FixedTimeEquals(computed, stored.Hash.ToArray());
                }
                finally
                {
                    CryptographicOperations.ZeroMemory(computed);
                }
            }
            finally
            {
                CryptographicOperations.ZeroMemory(passwordBytes);

                if (pepperBytes is not null)
                    CryptographicOperations.ZeroMemory(pepperBytes);
            }
        }

        public static PhcArgon2Record ToPhcRecord(Argon2IdHashResult result)
        {
            if (result is null)
                throw new ArgumentNullException(nameof(result));

            return new PhcArgon2Record(
                variant: Algorithm,
                version: result.Version,
                memoryKiB: result.MemoryKiB,
                iterations: result.Iterations,
                parallelism: result.Parallelism,
                hashLength: result.HashLength,
                salt: result.Salt.ToArray(),
                hash: result.Hash.ToArray());
        }

        public static string ToPhcString(Argon2IdHashResult result)
            => PhcArgon2Parser.Build(ToPhcRecord(result));

        public static bool TryParsePhc(
            string? phc,
            out Argon2IdHashResult? result,
            out string? error)
        {
            result = null;
            error = null;

            try
            {
                if (!PhcArgon2Parser.TryParse(phc, out var record, out error) || record is null)
                    return false;

                result = new Argon2IdHashResult(
                    record.Variant,
                    record.Version,
                    record.MemoryKiB,
                    record.Iterations,
                    record.Parallelism,
                    record.HashLength,
                    record.Salt.ToArray(),
                    record.Hash.ToArray());

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }


        // ============================= VALIDATIONS ================================ //

        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentNullException(nameof(password), "PasswordSecretReference cannot be null or empty.");
        }

        private static void ValidateParams(int iterations, int memoryKiB, int parallelism, int hashBytes, byte version)
        {
            if (version is not (16 or 19))
                throw new ArgumentOutOfRangeException(nameof(version), "VersionId must be 16 or 19.");

            if (iterations <= 0)
                throw new ArgumentOutOfRangeException(nameof(iterations), "Iterations must be positive.");

            if (memoryKiB <= 0)
                throw new ArgumentOutOfRangeException(nameof(memoryKiB), "MemoryKiB must be positive.");

            if (parallelism <= 0)
                throw new ArgumentOutOfRangeException(nameof(parallelism), "Parallelism must be positive.");

            if (hashBytes <= 0)
                throw new ArgumentOutOfRangeException(nameof(hashBytes), "Hash length must be positive.");
        }

        private static byte[] Combine(byte[] a, byte[]? b)
        {
            if (b is null || b.Length == 0)
                return (byte[])a.Clone();

            byte[] combined = new byte[a.Length + b.Length];
            Buffer.BlockCopy(a, 0, combined, 0, a.Length);
            Buffer.BlockCopy(b, 0, combined, a.Length, b.Length);
            return combined;
        }

    }


}


