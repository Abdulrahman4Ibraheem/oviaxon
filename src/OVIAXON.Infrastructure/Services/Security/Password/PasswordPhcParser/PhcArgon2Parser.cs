
namespace OVIAXON.Infrastructure.Services.Security
{

    internal static class PhcArgon2Parser
    {
        private const string DefaultVariant = "argon2id";
        private const byte DefaultVersion = 19;
        private const int Base64StackAllocThreshold = 256;
        private const int MaxPhcStringLength = 16384;
        private const int MaxParameters = 32;
        private const int MaxExtraParameters = 16;
        private const int MaxBinaryLength = 8192;

        private static readonly HashSet<string> ReservedKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "v", "m", "t", "p", "h", "keyid", "data"
    };

        private static readonly sbyte[] PhcReverseAlphabet = BuildPhcReverseAlphabet();

        public static bool IsSupportedVersion(byte version)
        {
            return System.Enum.IsDefined(typeof(Argon2Enums.Argon2idVersions), version);
        }

        public static string NormalizeVariantOrThrow(string variant)
        {
            if (string.IsNullOrWhiteSpace(variant))
                throw new ArgumentNullException(nameof(variant));

            variant = variant.Trim().ToLowerInvariant();
            return variant is "argon2id" or "argon2i" or "argon2d"
                ? variant
                : throw new ArgumentOutOfRangeException(nameof(variant), "Variant must be argon2i, argon2d, or argon2id.");
        }

        public static byte ValidateVersionOrThrow(byte version)
            => IsSupportedVersion(version)
                ? version
                : throw new ArgumentOutOfRangeException(nameof(version), "version is invalid.");

        public static int ValidatePositiveOrThrow(int value, string paramName)
            => value > 0 ? value : throw new ArgumentOutOfRangeException(paramName, "Value must be greater than zero.");

        public static int ValidateHashLengthOrThrow(int hashLength, int actualLength)
        {
            if (hashLength <= 0)
                throw new ArgumentOutOfRangeException(nameof(hashLength), "HashLength must be greater than zero.");

            if (hashLength != actualLength)
                throw new ArgumentException("HashLength must match the actual hash byte length.", nameof(hashLength));

            return hashLength;
        }

        public static byte[] ValidateNonEmptyBytesOrThrow(byte[] bytes, string paramName)
        {
            if (bytes is null)
                throw new ArgumentNullException(paramName);

            if (bytes.Length == 0)
                throw new ArgumentException($"{paramName} cannot be empty.", paramName);

            return CloneBytes(bytes);
        }

        public static IReadOnlyDictionary<string, string> SnapshotExtraParameters(IReadOnlyDictionary<string, string>? extraParameters)
        {
            if (extraParameters is null || extraParameters.Count == 0)
                return new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

            var copy = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var kv in extraParameters)
            {
                string key = NormalizeExtraKeyOrThrow(kv.Key);
                string value = NormalizeExtraValueOrThrow(kv.Value, key);

                if (ReservedKeys.Contains(key))
                    throw new ArgumentException($"'{key}' is a reserved PHC SecretIdOrNameOrArn and cannot be used as an extra parameter.");

                if (!copy.TryAdd(key, value))
                    throw new ArgumentException($"Duplicate extra parameter SecretIdOrNameOrArn: '{key}'.");
            }

            return new ReadOnlyDictionary<string, string>(copy);
        }

        public static PhcArgon2Record Parse(string phc)
        {
            if (!TryParse(phc, out var result, out var error) || result is null)
                throw new FormatException(error ?? "Invalid PHC Argon2 string.");

            return result;
        }

        public static bool TryParse(string? phc, out PhcArgon2Record? result)
            => TryParse(phc, out result, out _);

        public static bool TryParse(string? phc, out PhcArgon2Record? result, out string? error)
            => TryParseInternal(phc, out result, out error);

        public static bool Validate(string? phc) => TryParse(phc, out _);

        public static void Validate(PhcArgon2Record value)
        {
            if (!TryValidateRecord(value, out var error))
                throw new ArgumentException(error, nameof(value));
        }

        public static string Normalize(string phc)
            => Normalize(Parse(phc));

        public static string Normalize(PhcArgon2Record value)
        {
            Validate(value);
            return BuildCore(
                variant: value.Variant,
                version: value.Version,
                memoryKiB: value.MemoryKiB,
                iterations: value.Iterations,
                parallelism: value.Parallelism,
                salt: value.Salt.ToArray(),
                hash: value.Hash.ToArray(),
                hashLength: value.HashLength,
                keyId: value.KeyId?.ToArray(),
                data: value.Data?.ToArray(),
                extraParameters: value.ExtraParameters);
        }

        public static bool TryNormalize(string? phc, out string? normalized, out string? error)
        {
            normalized = null;
            error = null;

            if (!TryParse(phc, out var record, out error) || record is null)
                return false;

            normalized = BuildCore(
                variant: record.Variant,
                version: record.Version,
                memoryKiB: record.MemoryKiB,
                iterations: record.Iterations,
                parallelism: record.Parallelism,
                salt: record.Salt.ToArray(),
                hash: record.Hash.ToArray(),
                hashLength: record.HashLength,
                keyId: record.KeyId?.ToArray(),
                data: record.Data?.ToArray(),
                extraParameters: record.ExtraParameters);

            return true;
        }

        public static bool TryNormalize(PhcArgon2Record value, out string? normalized, out string? error)
        {
            normalized = null;
            error = null;

            if (!TryValidateRecord(value, out error))
                return false;

            normalized = BuildCore(
                variant: value.Variant,
                version: value.Version,
                memoryKiB: value.MemoryKiB,
                iterations: value.Iterations,
                parallelism: value.Parallelism,
                salt: value.Salt.ToArray(),
                hash: value.Hash.ToArray(),
                hashLength: value.HashLength,
                keyId: value.KeyId?.ToArray(),
                data: value.Data?.ToArray(),
                extraParameters: value.ExtraParameters);

            return true;
        }

        public static string Build(PhcArgon2Record value)
        {
            Validate(value);
            return BuildCore(
                variant: value.Variant,
                version: value.Version,
                memoryKiB: value.MemoryKiB,
                iterations: value.Iterations,
                parallelism: value.Parallelism,
                salt: value.Salt.ToArray(),
                hash: value.Hash.ToArray(),
                hashLength: value.HashLength,
                keyId: value.KeyId?.ToArray(),
                data: value.Data?.ToArray(),
                extraParameters: value.ExtraParameters);
        }

        public static string Build(
            string variant,
            byte version,
            int memoryKiB,
            int iterations,
            int parallelism,
            byte[] salt,
            byte[] hash,
            int hashLength = 0,
            byte[]? keyId = null,
            byte[]? data = null,
            IReadOnlyDictionary<string, string>? extraParameters = null)
        {
            if (!TryBuild(
                    variant,
                    version,
                    memoryKiB,
                    iterations,
                    parallelism,
                    salt,
                    hash,
                    out var phc,
                    out var error,
                    hashLength,
                    keyId,
                    data,
                    extraParameters))
            {
                throw new ArgumentException(error ?? "Invalid PHC Argon2 build arguments.");
            }

            return phc!;
        }

        public static bool TryBuild(
            string variant,
            byte version,
            int memoryKiB,
            int iterations,
            int parallelism,
            byte[] salt,
            byte[] hash,
            out string? phc,
            out string? error,
            int hashLength = 0,
            byte[]? keyId = null,
            byte[]? data = null,
            IReadOnlyDictionary<string, string>? extraParameters = null)
        {
            phc = null;
            error = null;

            if (!TryValidateBuildArguments(
                    variant,
                    version,
                    memoryKiB,
                    iterations,
                    parallelism,
                    salt,
                    hash,
                    hashLength,
                    keyId,
                    data,
                    extraParameters,
                    out error))
            {
                return false;
            }

            phc = BuildCore(
                variant: NormalizeVariantOrThrow(variant),
                version: version,
                memoryKiB: memoryKiB,
                iterations: iterations,
                parallelism: parallelism,
                salt: salt,
                hash: hash,
                hashLength: hashLength == 0 ? hash.Length : hashLength,
                keyId: keyId,
                data: data,
                extraParameters: extraParameters);

            return true;
        }

        private static string BuildCore(
            string variant,
            byte version,
            int memoryKiB,
            int iterations,
            int parallelism,
            byte[] salt,
            byte[] hash,
            int hashLength,
            byte[]? keyId,
            byte[]? data,
            IReadOnlyDictionary<string, string>? extraParameters)
        {
            var extras = SnapshotExtraParameters(extraParameters);
            var orderedExtras = extras.Count == 0
                ? Array.Empty<KeyValuePair<string, string>>()
                : extras.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase)
                        .ThenBy(k => k.Key, StringComparer.Ordinal)
                        .ToArray();

            var sb = new StringBuilder(128);
            sb.Append('$').Append(variant.Trim().ToLowerInvariant());
            sb.Append("$v=").Append(version.ToString(CultureInfo.InvariantCulture));
            sb.Append('$');

            sb.Append("m=").Append(memoryKiB.ToString(CultureInfo.InvariantCulture));
            sb.Append(",t=").Append(iterations.ToString(CultureInfo.InvariantCulture));
            sb.Append(",p=").Append(parallelism.ToString(CultureInfo.InvariantCulture));
            sb.Append(",h=").Append(hashLength.ToString(CultureInfo.InvariantCulture));

            if (keyId is not null && keyId.Length > 0)
                sb.Append(",keyid=").Append(EncodePhcBase64(keyId));

            if (data is not null && data.Length > 0)
                sb.Append(",data=").Append(EncodePhcBase64(data));

            foreach (var kv in orderedExtras)
                sb.Append(',').Append(kv.Key.Trim()).Append('=').Append(kv.Value.Trim());

            sb.Append('$').Append(EncodePhcBase64(salt));
            sb.Append('$').Append(EncodePhcBase64(hash));
            return sb.ToString();
        }

        private static bool TryParseInternal(string? phc, out PhcArgon2Record? result, out string? error)
        {
            result = null;
            error = null;

            if (string.IsNullOrWhiteSpace(phc))
            {
                error = "PHC string is null or empty.";
                return false;
            }

            if (phc.Length > MaxPhcStringLength)
            {
                error = $"PHC string exceeds the maximum allowed length of {MaxPhcStringLength}.";
                return false;
            }

            ReadOnlySpan<char> s = phc.AsSpan();
            if (s.IsEmpty || s[0] != '$')
            {
                error = "PHC string must start with '$'.";
                return false;
            }

            int pos = 1;

            if (!TryReadSegment(s, ref pos, out var variantSpan) || variantSpan.IsEmpty)
            {
                error = "Missing variant.";
                return false;
            }

            string variant;
            try
            {
                variant = NormalizeVariantOrThrow(variantSpan.ToString());
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }

            if (!TryReadSegment(s, ref pos, out var firstSpan) || firstSpan.IsEmpty)
            {
                error = "Missing parameter section.";
                return false;
            }

            byte version = DefaultVersion;
            ReadOnlySpan<char> paramSection = firstSpan;

            if (firstSpan.StartsWith("v=".AsSpan(), StringComparison.OrdinalIgnoreCase))
            {
                if (!TryParsePositiveByte(firstSpan.Slice(2), out version) || !IsSupportedVersion(version))
                {
                    error = "Invalid version.";
                    return false;
                }

                if (!TryReadSegment(s, ref pos, out paramSection) || paramSection.IsEmpty)
                {
                    error = "Missing parameter section.";
                    return false;
                }
            }

            if (!TryParseParameters(
                    paramSection,
                    out int memoryKiB,
                    out int iterations,
                    out int parallelism,
                    out int hashLength,
                    out bool hashLengthSpecified,
                    out byte[]? keyId,
                    out byte[]? data,
                    out Dictionary<string, string>? extras,
                    out error))
            {
                return false;
            }

            if (memoryKiB <= 0 || iterations <= 0 || parallelism <= 0)
            {
                error = "Invalid Argon2 parameters.";
                return false;
            }

            if (!TryReadSegment(s, ref pos, out var saltSpan) || saltSpan.IsEmpty)
            {
                error = "Missing salt.";
                return false;
            }

            if (!TryReadSegment(s, ref pos, out var hashSpan) || hashSpan.IsEmpty)
            {
                error = "Missing hash.";
                return false;
            }

            if (pos < s.Length)
            {
                error = "Unexpected trailing data in PHC string.";
                return false;
            }

            if (!TryDecodePhcBase64(saltSpan, out var salt) || salt is null)
            {
                error = "Invalid salt Base64.";
                return false;
            }

            if (!TryDecodePhcBase64(hashSpan, out var hash) || hash is null)
            {
                error = "Invalid hash Base64.";
                return false;
            }

            if (salt.Length == 0)
            {
                error = "Salt cannot be empty.";
                return false;
            }

            if (hash.Length == 0)
            {
                error = "Hash cannot be empty.";
                return false;
            }

            if (salt.Length > MaxBinaryLength || hash.Length > MaxBinaryLength)
            {
                error = $"Salt/Hash exceeds the maximum allowed binary length of {MaxBinaryLength}.";
                return false;
            }

            if (!hashLengthSpecified)
                hashLength = hash.Length;

            if (hashLength != hash.Length)
            {
                error = "HashLength does not match the actual hash length.";
                return false;
            }

            if (!TryValidateRecord(new PhcArgon2Record(
                    variant,
                    version,
                    memoryKiB,
                    iterations,
                    parallelism,
                    hashLength,
                    salt,
                    hash,
                    keyId,
                    data,
                    extras), out error))
            {
                return false;
            }

            result = new PhcArgon2Record(
                variant,
                version,
                memoryKiB,
                iterations,
                parallelism,
                hashLength,
                salt,
                hash,
                keyId,
                data,
                extras);

            return true;
        }

        private static bool TryParseParameters(
            ReadOnlySpan<char> section,
            out int memoryKiB,
            out int iterations,
            out int parallelism,
            out int hashLength,
            out bool hashLengthSpecified,
            out byte[]? keyId,
            out byte[]? data,
            out Dictionary<string, string>? extras,
            out string? error)
        {
            memoryKiB = 0;
            iterations = 0;
            parallelism = 0;
            hashLength = 0;
            hashLengthSpecified = false;
            keyId = null;
            data = null;
            extras = null;
            error = null;

            int itemCount = 0;

            while (!section.IsEmpty)
            {
                if (++itemCount > MaxParameters)
                {
                    error = $"Too many parameters. Maximum allowed is {MaxParameters}.";
                    return false;
                }

                int comma = section.IndexOf(',');
                ReadOnlySpan<char> item;

                if (comma < 0)
                {
                    item = section;
                    section = ReadOnlySpan<char>.Empty;
                }
                else
                {
                    item = section[..comma];
                    section = section[(comma + 1)..];
                }

                item = item.Trim();
                if (item.IsEmpty)
                {
                    error = "Empty parameter item.";
                    return false;
                }

                int eq = item.IndexOf('=');
                if (eq <= 0 || eq == item.Length - 1)
                {
                    error = $"Invalid parameter pair: '{item.ToString()}'.";
                    return false;
                }

                ReadOnlySpan<char> keySpan = item[..eq].Trim();
                ReadOnlySpan<char> valueSpan = item[(eq + 1)..].Trim();
                string key = keySpan.ToString();

                if (key.Equals("m", StringComparison.OrdinalIgnoreCase))
                {
                    if (!TryParsePositiveInt(valueSpan, out memoryKiB))
                    {
                        error = $"Invalid value for 'm': '{valueSpan.ToString()}'.";
                        return false;
                    }
                }
                else if (key.Equals("t", StringComparison.OrdinalIgnoreCase))
                {
                    if (!TryParsePositiveInt(valueSpan, out iterations))
                    {
                        error = $"Invalid value for 't': '{valueSpan.ToString()}'.";
                        return false;
                    }
                }
                else if (key.Equals("p", StringComparison.OrdinalIgnoreCase))
                {
                    if (!TryParsePositiveInt(valueSpan, out parallelism))
                    {
                        error = $"Invalid value for 'p': '{valueSpan.ToString()}'.";
                        return false;
                    }
                }
                else if (key.Equals("h", StringComparison.OrdinalIgnoreCase))
                {
                    if (!TryParsePositiveInt(valueSpan, out hashLength))
                    {
                        error = $"Invalid value for 'h': '{valueSpan.ToString()}'.";
                        return false;
                    }

                    hashLengthSpecified = true;
                }
                else if (key.Equals("keyid", StringComparison.OrdinalIgnoreCase))
                {
                    if (!TryDecodePhcBase64(valueSpan, out keyId))
                    {
                        error = "Invalid Base64 in 'keyid'.";
                        return false;
                    }
                }
                else if (key.Equals("data", StringComparison.OrdinalIgnoreCase))
                {
                    if (!TryDecodePhcBase64(valueSpan, out data))
                    {
                        error = "Invalid Base64 in 'data'.";
                        return false;
                    }
                }
                else
                {
                    if (ReservedKeys.Contains(key))
                    {
                        error = $"'{key}' is a reserved PHC SecretIdOrNameOrArn and cannot appear in parameters.";
                        return false;
                    }

                    if (!IsSafeExtraKey(key))
                    {
                        error = $"Invalid extra parameter SecretIdOrNameOrArn: '{key}'.";
                        return false;
                    }

                    string value = valueSpan.ToString();
                    if (!IsSafeExtraValue(value))
                    {
                        error = $"Invalid extra parameter value for SecretIdOrNameOrArn '{key}'.";
                        return false;
                    }

                    extras ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    if (!extras.TryAdd(key, value))
                    {
                        error = $"Duplicate parameter: '{key}'.";
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool TryValidateBuildArguments(
            string variant,
            byte version,
            int memoryKiB,
            int iterations,
            int parallelism,
            byte[] salt,
            byte[] hash,
            int hashLength,
            byte[]? keyId,
            byte[]? data,
            IReadOnlyDictionary<string, string>? extraParameters,
            out string? error)
        {
            error = null;

            try
            {
                NormalizeVariantOrThrow(variant);
                ValidateVersionOrThrow(version);
                ValidatePositiveOrThrow(memoryKiB, nameof(memoryKiB));
                ValidatePositiveOrThrow(iterations, nameof(iterations));
                ValidatePositiveOrThrow(parallelism, nameof(parallelism));

                if (salt is null || salt.Length == 0)
                    throw new ArgumentException("Salt is required.", nameof(salt));

                if (hash is null || hash.Length == 0)
                    throw new ArgumentException("Hash is required.", nameof(hash));

                if (salt.Length > MaxBinaryLength || hash.Length > MaxBinaryLength)
                    throw new ArgumentOutOfRangeException(nameof(hash), $"Salt/Hash exceeds the maximum allowed binary length of {MaxBinaryLength}.");

                if (hashLength < 0)
                    throw new ArgumentOutOfRangeException(nameof(hashLength));

                int effectiveHashLength = hashLength == 0 ? hash.Length : hashLength;
                if (effectiveHashLength != hash.Length)
                    throw new ArgumentException("HashLength must match the actual hash byte length.", nameof(hashLength));

                if (keyId is not null && keyId.Length == 0)
                    throw new ArgumentException("keyid cannot be empty.", nameof(keyId));

                if (data is not null && data.Length == 0)
                    throw new ArgumentException("data cannot be empty.", nameof(data));

                if (keyId is not null && keyId.Length > MaxBinaryLength)
                    throw new ArgumentOutOfRangeException(nameof(keyId));

                if (data is not null && data.Length > MaxBinaryLength)
                    throw new ArgumentOutOfRangeException(nameof(data));

                SnapshotExtraParameters(extraParameters);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool TryValidateRecord(PhcArgon2Record value, out string? error)
        {
            error = null;

            if (value is null)
            {
                error = "PHC result cannot be null.";
                return false;
            }

            try
            {
                NormalizeVariantOrThrow(value.Variant);
                ValidateVersionOrThrow(value.Version);
                ValidatePositiveOrThrow(value.MemoryKiB, nameof(value.MemoryKiB));
                ValidatePositiveOrThrow(value.Iterations, nameof(value.Iterations));
                ValidatePositiveOrThrow(value.Parallelism, nameof(value.Parallelism));
                ValidateHashLengthOrThrow(value.HashLength, value.Hash.Length);

                if (value.Salt.IsEmpty)
                    throw new ArgumentException("Salt is required.");

                if (value.Hash.IsEmpty)
                    throw new ArgumentException("Hash is required.");

                if (value.Salt.Length > MaxBinaryLength || value.Hash.Length > MaxBinaryLength)
                    throw new ArgumentOutOfRangeException(nameof(value), $"Salt/Hash exceeds the maximum allowed binary length of {MaxBinaryLength}.");

                if (value.KeyId is { Length: 0 })
                    throw new ArgumentException("keyid cannot be empty.");

                if (value.Data is { Length: 0 })
                    throw new ArgumentException("data cannot be empty.");

                if (value.KeyId is { Length: > MaxBinaryLength } || value.Data is { Length: > MaxBinaryLength })
                    throw new ArgumentOutOfRangeException(nameof(value));

                SnapshotExtraParameters(value.ExtraParameters);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool TryReadSegment(ReadOnlySpan<char> s, ref int pos, out ReadOnlySpan<char> segment)
        {
            if (pos > s.Length)
            {
                segment = default;
                return false;
            }

            ReadOnlySpan<char> rest = s.Slice(pos);
            int next = rest.IndexOf('$');

            if (next < 0)
            {
                segment = rest;
                pos = s.Length;
                return true;
            }

            segment = rest[..next];
            pos += next + 1;
            return true;
        }

        private static bool TryParsePositiveByte(ReadOnlySpan<char> text, out byte value)
            => byte.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value > 0;

        private static bool TryParsePositiveInt(ReadOnlySpan<char> text, out int value)
            => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value > 0;

        private static string NormalizeExtraKeyOrThrow(string? key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Extra parameter SecretIdOrNameOrArn cannot be empty.");

            key = key.Trim();
            if (!IsSafeExtraKey(key))
                throw new ArgumentException($"Invalid extra parameter SecretIdOrNameOrArn: '{key}'.");

            return key;
        }

        private static string NormalizeExtraValueOrThrow(string? value, string key)
        {
            if (value is null)
                throw new ArgumentException($"Extra parameter '{key}' has null value.");

            if (!IsSafeExtraValue(value))
                throw new ArgumentException($"Invalid extra parameter value for SecretIdOrNameOrArn '{key}'.");

            return value.Trim();
        }

        private static bool IsSafeExtraKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;

            foreach (char c in key)
            {
                if (c is '$' or ',' or '=' or ' ' or '\t' or '\r' or '\n')
                    return false;
            }

            return true;
        }

        private static bool IsSafeExtraValue(string? value)
        {
            if (value is null)
                return false;

            foreach (char c in value)
            {
                if (c is '$' or ',')
                    return false;
            }

            return true;
        }

        private static string EncodePhcBase64(byte[] bytes)
        {
            if (bytes is null)
                throw new ArgumentNullException(nameof(bytes));

            if (bytes.Length == 0)
                return string.Empty;

            string standard = Convert.ToBase64String(bytes).TrimEnd('=');
            Span<char> buffer = standard.Length <= Base64StackAllocThreshold
                ? stackalloc char[standard.Length]
                : new char[standard.Length];

            standard.AsSpan().CopyTo(buffer);
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] = buffer[i] switch
                {
                    '+' => '.',
                    '/' => '/',
                    _ => buffer[i]
                };
            }

            return new string(buffer);
        }

        public static byte[] DecodeBase64(ReadOnlySpan<char> text, Argon2Enums.PhcBase64Flavor flavor = Argon2Enums.PhcBase64Flavor.Auto)
        {
            if (!TryDecodeBase64(text, flavor, out var bytes) || bytes is null)
                throw new FormatException("Invalid Base64 value.");

            return bytes;
        }

        public static bool TryDecodeBase64(ReadOnlySpan<char> text, out byte[]? bytes)
            => TryDecodeBase64(text, Argon2Enums.PhcBase64Flavor.Auto, out bytes);

        public static bool TryDecodeBase64(ReadOnlySpan<char> text, Argon2Enums.PhcBase64Flavor flavor, out byte[]? bytes)
        {
            bytes = null;

            return flavor switch
            {
                Argon2Enums.PhcBase64Flavor.Auto => TryDecodeAuto(text, out bytes),
                Argon2Enums.PhcBase64Flavor.Standard => TryDecodeStandardBase64(text, out bytes),
                Argon2Enums.PhcBase64Flavor.Phc => TryDecodePhcBase64(text, out bytes),
                _ => throw new ArgumentOutOfRangeException(nameof(flavor))
            };
        }

        public static bool TryDecodeStandardBase64(ReadOnlySpan<char> text, out byte[]? bytes)
        {
            bytes = null;

            if (text.IsEmpty)
            {
                bytes = Array.Empty<byte>();
                return true;
            }

            if (!ValidateStandardBase64(text, out int padCount, out bool hasPadding))
                return false;

            int len = text.Length;
            int mod = len & 3;
            int padToAdd = hasPadding ? 0 : (mod == 2 ? 2 : mod == 3 ? 1 : 0);

            int outputLength = hasPadding
                ? (len / 4) * 3 - padCount
                : ((len + padToAdd) >> 2) * 3 - padToAdd;

            if (outputLength < 0 || outputLength > MaxBinaryLength)
                return false;

            byte[] result = new byte[outputLength];

            if (padToAdd == 0)
            {
                if (!Convert.TryFromBase64Chars(text, result, out int written) || written != outputLength)
                    return false;

                bytes = result;
                return true;
            }

            int normalizedLength = len + padToAdd;
            char[]? rented = null;
            Span<char> normalized = normalizedLength <= Base64StackAllocThreshold
                ? stackalloc char[normalizedLength]
                : (rented = ArrayPool<char>.Shared.Rent(normalizedLength)).AsSpan(0, normalizedLength);

            try
            {
                text.CopyTo(normalized);
                normalized.Slice(len).Fill('=');

                if (!Convert.TryFromBase64Chars(normalized, result, out int written) || written != outputLength)
                    return false;

                bytes = result;
                return true;
            }
            finally
            {
                if (rented is not null)
                    ArrayPool<char>.Shared.Return(rented, clearArray: true);
            }
        }

        public static bool TryDecodePhcBase64(ReadOnlySpan<char> text, out byte[]? bytes)
        {
            bytes = null;

            if (text.IsEmpty)
            {
                bytes = Array.Empty<byte>();
                return true;
            }

            int len = text.Length;
            int mod = len & 3;
            if (mod == 1)
                return false;

            int outputLength = (len / 4) * 3 + (mod == 2 ? 1 : mod == 3 ? 2 : 0);
            if (outputLength < 0 || outputLength > MaxBinaryLength)
                return false;

            byte[] result = new byte[outputLength];
            int si = 0;
            int di = 0;

            while (si + 4 <= len)
            {
                if (!TryMapPhcBase64Char(text[si++], out int a) ||
                    !TryMapPhcBase64Char(text[si++], out int b) ||
                    !TryMapPhcBase64Char(text[si++], out int c) ||
                    !TryMapPhcBase64Char(text[si++], out int d))
                {
                    return false;
                }

                result[di++] = (byte)((a << 2) | (b >> 4));
                result[di++] = (byte)(((b & 0x0F) << 4) | (c >> 2));
                result[di++] = (byte)(((c & 0x03) << 6) | d);
            }

            if (mod == 2)
            {
                if (!TryMapPhcBase64Char(text[si++], out int a) || !TryMapPhcBase64Char(text[si++], out int b))
                    return false;

                result[di++] = (byte)((a << 2) | (b >> 4));
            }
            else if (mod == 3)
            {
                if (!TryMapPhcBase64Char(text[si++], out int a) ||
                    !TryMapPhcBase64Char(text[si++], out int b) ||
                    !TryMapPhcBase64Char(text[si++], out int c))
                {
                    return false;
                }

                result[di++] = (byte)((a << 2) | (b >> 4));
                result[di++] = (byte)(((b & 0x0F) << 4) | (c >> 2));
            }

            bytes = result;
            return true;
        }

        private static bool TryDecodeAuto(ReadOnlySpan<char> text, out byte[]? bytes)
        {
            bytes = null;

            if (text.IsEmpty)
            {
                bytes = Array.Empty<byte>();
                return true;
            }

            bool sawStandardMarker = false;
            bool sawPhcMarker = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (char.IsWhiteSpace(c) || c == '\0')
                    return false;

                if (c == '+' || c == '=')
                    sawStandardMarker = true;
                else if (c == '.')
                    sawPhcMarker = true;
                else if (c is '-' or '_')
                    return false;
                else if (!IsAsciiLetterOrDigitOrSlash(c))
                    return false;
            }

            if (sawStandardMarker == sawPhcMarker)
                return false;

            return sawStandardMarker
                ? TryDecodeStandardBase64(text, out bytes)
                : TryDecodePhcBase64(text, out bytes);
        }

        private static bool ValidateStandardBase64(ReadOnlySpan<char> text, out int padCount, out bool hasPadding)
        {
            padCount = 0;
            hasPadding = false;
            int firstPadIndex = -1;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (c == '=')
                {
                    if (firstPadIndex < 0)
                        firstPadIndex = i;

                    continue;
                }

                if (firstPadIndex >= 0)
                    return false;

                if (char.IsWhiteSpace(c) || !IsStandardAlphabetChar(c))
                    return false;
            }

            if (firstPadIndex >= 0)
            {
                hasPadding = true;
                padCount = text.Length - firstPadIndex;

                if (padCount is not (1 or 2))
                    return false;

                if ((text.Length & 3) != 0)
                    return false;
            }
            else if ((text.Length & 3) == 1)
            {
                return false;
            }

            return true;
        }


        // ============================= NORMALIZATIONS =============================

        // ============================== VALIDATIONS ===============================


        // ================================ HELPERS =================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsStandardAlphabetChar(char c)
            => (uint)(c - 'A') <= 25u
            || (uint)(c - 'a') <= 25u
            || (uint)(c - '0') <= 9u
            || c is '+' or '/';

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsAsciiLetterOrDigitOrSlash(char c)
            => (uint)(c - 'A') <= 25u
            || (uint)(c - 'a') <= 25u
            || (uint)(c - '0') <= 9u
            || c == '/';

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool TryMapPhcBase64Char(char c, out int value)
        {
            if (c > 127)
            {
                value = default;
                return false;
            }

            int mapped = PhcReverseAlphabet[c];
            if (mapped < 0)
            {
                value = default;
                return false;
            }

            value = mapped;
            return true;
        }

        private static sbyte[] BuildPhcReverseAlphabet()
        {
            var map = new sbyte[128];
            Array.Fill(map, (sbyte)-1);

            map['.'] = 0;
            map['/'] = 1;

            for (int i = 0; i < 26; i++)
                map['A' + i] = (sbyte)(2 + i);

            for (int i = 0; i < 26; i++)
                map['a' + i] = (sbyte)(28 + i);

            for (int i = 0; i < 10; i++)
                map['0' + i] = (sbyte)(54 + i);

            return map;
        }

        private static byte[] CloneBytes(byte[] source)
        {
            var clone = new byte[source.Length];
            Buffer.BlockCopy(source, 0, clone, 0, source.Length);
            return clone;
        }

    }


}
