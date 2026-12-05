using Isopoh.Cryptography.Argon2;
using Isopoh.Cryptography.SecureArray;
using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Security.Password
{

    public sealed class Argon2PasswordHasher : IDisposable
    {
        private static readonly UTF8Encoding StrictUtf8 =
            new(false, true);

        private readonly Argon2PasswordHasherOptions _options;

        private readonly IArgon2PepperProvider? _pepperProvider;

        private readonly SemaphoreSlim _slots;

        private bool _disposed;

        public Argon2PasswordHasher(
            Argon2PasswordHasherOptions options,
            IArgon2PepperProvider? pepperProvider = null)
        {
            ArgumentNullException.ThrowIfNull(options);

            options.Validate();

            _options = options;
            _pepperProvider = pepperProvider;

            _slots = new SemaphoreSlim(
                options.MaximumConcurrentOperations,
                options.MaximumConcurrentOperations);
        }

        public async Task<string> HashAsync(
            string password,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            byte[] passwordBytes = EncodePassword(password);

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[]? secret = null;
            byte[]? keyId = null;

            bool acquired = false;

            try
            {
                if (_pepperProvider is not null)
                {
                    Argon2PepperKey currentKey =
                        await _pepperProvider.GetCurrentKeyAsync(
                            cancellationToken).ConfigureAwait(false);

                    ValidatePepperKey(currentKey);

                    keyId = currentKey.KeyId.ToArray();
                    secret = currentKey.Secret;
                }

                acquired = await _slots.WaitAsync(
                    TimeSpan.FromMilliseconds(
                        _options.QueueTimeoutMilliseconds),
                    cancellationToken).ConfigureAwait(false);

                if (!acquired)
                {
                    throw new TimeoutException(
                        "Argon2 operation queue is full.");
                }

                return await Task.Run(
                    () =>
                    {
                        Isopoh.Cryptography.Argon2.Argon2Config config = new()
                        {
                            Version = Isopoh.Cryptography.Argon2.Argon2Version.Nineteen,

                            Type = Isopoh.Cryptography.Argon2.Argon2Type.HybridAddressing,

                            Password = passwordBytes,

                            Salt = salt,

                            Secret = secret,

                            KeyIdentifier = keyId,

                            TimeCost = _options.TimeCost,

                            MemoryCost = _options.MemoryCostKiB,

                            Lanes = _options.Lanes,

                            Threads = _options.Threads,

                            HashLength = _options.HashLengthBytes,

                            ClearPassword = true,

                            ClearSecret = secret is not null,

                            SecureArrayCall = Isopoh.Cryptography.SecureArray.SecureArray.DefaultCall
                        };
                        
                        return Isopoh.Cryptography.Argon2.Argon2.Hash(config);
                    },
                    CancellationToken.None).ConfigureAwait(false);
            }
            finally
            {
                if (acquired)
                {
                    _slots.Release();
                }

                CryptographicOperations.ZeroMemory(passwordBytes);

                if (secret is not null)
                {
                    CryptographicOperations.ZeroMemory(secret);
                }
            }
        }

        public async Task<bool> VerifyAsync(
            string password,
            string encodedHash,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            if (!PhcArgon2Parser.TryParse(
                    encodedHash,
                    _options,
                    out ParsedArgon2Phc? parsed,
                    out _)
                || parsed is null)
            {
                return false;
            }

            byte[] passwordBytes = EncodePassword(password);

            byte[]? secret = null;

            bool acquired = false;

            try
            {
                if (parsed.KeyId is not null)
                {
                    if (_pepperProvider is null)
                    {
                        throw new CryptographicException(
                            "The required pepper provider is unavailable.");
                    }

                    secret = await _pepperProvider.GetSecretCopyAsync(
                        parsed.KeyId,
                        cancellationToken).ConfigureAwait(false);

                    if (secret is null || secret.Length < 32)
                    {
                        throw new CryptographicException(
                            "The required pepper key could not be resolved.");
                    }
                }

                acquired = await _slots.WaitAsync(
                    TimeSpan.FromMilliseconds(
                        _options.QueueTimeoutMilliseconds),
                    cancellationToken).ConfigureAwait(false);

                if (!acquired)
                {
                    throw new TimeoutException(
                        "Argon2 operation queue is full.");
                }

                return await Task.Run(
                    () =>
                    {
                        Isopoh.Cryptography.Argon2.Argon2Config config = new()
                        {
                            Version = parsed.Version == 16
                                ? Isopoh.Cryptography.Argon2.Argon2Version.Sixteen
                                : Isopoh.Cryptography.Argon2.Argon2Version.Nineteen,

                            Type = Isopoh.Cryptography.Argon2.Argon2Type.HybridAddressing,

                            Password = passwordBytes,

                            Salt = parsed.Salt,

                            Secret = secret,

                            AssociatedData = parsed.AssociatedData,

                            KeyIdentifier = parsed.KeyId,

                            TimeCost = parsed.TimeCost,

                            MemoryCost = parsed.MemoryCostKiB,

                            Lanes = parsed.Parallelism,

                            Threads = _options.Threads,

                            HashLength = parsed.Hash.Length,

                            ClearPassword = true,

                            ClearSecret = secret is not null,

                            SecureArrayCall = SecureArray.DefaultCall
                        };
                        
                        return Isopoh.Cryptography.Argon2.Argon2.Verify(encodedHash, config);
                    },
                    CancellationToken.None).ConfigureAwait(false);
            }
            finally
            {
                if (acquired)
                {
                    _slots.Release();
                }

                CryptographicOperations.ZeroMemory(passwordBytes);

                if (secret is not null)
                {
                    CryptographicOperations.ZeroMemory(secret);
                }
            }
        }

        public bool NeedsRehash(string encodedHash)
        {
            ThrowIfDisposed();

            ParsedArgon2Phc parsed = PhcArgon2Parser.Parse(
                encodedHash,
                _options);

            return NeedsRehash(parsed);
        }

        public async Task<bool> NeedsRehashAsync(
            string encodedHash,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            ParsedArgon2Phc parsed = PhcArgon2Parser.Parse(
                encodedHash,
                _options);

            if (NeedsRehash(parsed))
            {
                return true;
            }

            if (_pepperProvider is null)
            {
                return parsed.KeyId is not null;
            }

            Argon2PepperKey currentKey =
                await _pepperProvider.GetCurrentKeyAsync(
                    cancellationToken).ConfigureAwait(false);

            try
            {
                return parsed.KeyId is null
                    || !parsed.KeyId.AsSpan().SequenceEqual(
                        currentKey.KeyId);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(currentKey.Secret);
            }
        }

        private bool NeedsRehash(ParsedArgon2Phc parsed)
        {
            return parsed.Version != 19
                || parsed.MemoryCostKiB < _options.MemoryCostKiB
                || parsed.TimeCost < _options.TimeCost
                || parsed.Parallelism != _options.Lanes
                || parsed.Hash.Length != _options.HashLengthBytes
                || (_pepperProvider is not null && parsed.KeyId is null);
        }

        private byte[] EncodePassword(string password)
        {
            ArgumentNullException.ThrowIfNull(password);

            int byteCount = StrictUtf8.GetByteCount(password);

            if (byteCount == 0
                || byteCount > _options.MaximumPasswordUtf8Bytes)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(password),
                    "Password has an invalid UTF-8 byte length.");
            }

            return StrictUtf8.GetBytes(password);
        }

        private static void ValidatePepperKey(
            Argon2PepperKey key)
        {
            ArgumentNullException.ThrowIfNull(key);

            if (key.KeyId is null
                || key.KeyId.Length is < 1 or > 8)
            {
                throw new CryptographicException(
                    "Pepper key identifier must contain 1 to 8 bytes.");
            }

            if (key.Secret is null
                || key.Secret.Length < 32)
            {
                throw new CryptographicException(
                    "Pepper secret must contain at least 32 bytes.");
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    nameof(Argon2PasswordHasher));
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _slots.Dispose();
            _disposed = true;
        }

    }

}
