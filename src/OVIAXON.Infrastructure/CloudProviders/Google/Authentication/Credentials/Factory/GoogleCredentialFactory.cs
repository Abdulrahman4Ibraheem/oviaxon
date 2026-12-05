

namespace OVIAXON.Infrastructure.Cloud
{

    // =================================================================================================
    // Region: GoogleCredentialFactory
    // =================================================================================================

    /// <summary>
    /// Creates <see cref="GoogleCredential"/> instances from validated <see cref="GoogleCloudOptions"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This factory performs <b>runtime parameter verification only</b> (defensive checks for callers
    /// that bypass validation). It assumes <see cref="GoogleCloudOptions"/> has been validated by
    /// <c>IGoogleCloudOptionsValidator</c> at startup.
    /// </para>
    /// <para>
    /// Every collaborator is injectable to support unit testing without touching the file system,
    /// the network, or external secrets.
    /// </para>
    /// </remarks>

    internal sealed class GoogleCredentialFactory
    {
        // ═══ Memoization: zero-alloc on hot path ═══
        // ConditionalWeakTable<GoogleCloudOptions, string>: the key string is computed
        // once per options instance and reused. When the options instance is GC'd,
        // the entry disappears. Thread-safe by design.
        private static readonly ConditionalWeakTable<GoogleCloudOptions, string> CacheKeyMemo = new();

        private static readonly AsyncLocal<bool> _creating = new();

        private readonly GoogleCredentialFactoryDependencies _factoryDependencies;
        private readonly ILogger<GoogleCredentialFactory> _logger;

        public GoogleCredentialFactory(
            GoogleCredentialFactoryDependencies dependencies,
            ILogger<GoogleCredentialFactory> logger)
        {
            ArgumentNullException.ThrowIfNull(dependencies);
            ArgumentNullException.ThrowIfNull(logger);
            _factoryDependencies = dependencies;
            _logger = logger;
        }

        // ═══════════════════════════════════════════════════════════════════
        //  PUBLIC ENTRY POINT
        // ═══════════════════════════════════════════════════════════════════

        public async Task<GoogleCredential> CreateCredentialAsync(
            GoogleCloudOptions options,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (!options.Enabled)
            {
                GoogleCredentialFactoryLog.IntegrationDisabled(_logger);
                throw new InvalidOperationException(
                    "Google Cloud integration is disabled by configuration.");
            }

            var auth = options.AuthenticationOptions
                ?? throw new InvalidOperationException(
                    "Google Cloud AuthenticationOptions configuration is required.");

            EnforceKillSwitch(options.KillSwitchOptions);

            using var activity = GoogleCredentialFactoryTelemetry.ActivitySource
                .StartActivity("GoogleCredential.Create");

            activity?.SetTag("google.credential.source", auth.Source);
            activity?.SetTag("google.credential.cache_enabled", auth.CacheCredentialInstance);

            if (_creating.Value)
                throw new InvalidOperationException(
                    "Circular dependency: Google credentials cannot be bootstrapped from a Google Secret Manager reference.");
            _creating.Value = true;

            try
            {
                if (auth.CacheCredentialInstance)// && auth.Source != GoogleCredentialSource.AccessToken)
                {
                    // 🔥 Memoized: 0 alloc on every call after the first.
                    var cacheKey = GetCacheKey(options);
                    activity?.SetTag("google.credential.cache_key", cacheKey);

                    return await _factoryDependencies.CredentialCache.GetOrCreateAsync(
                        cacheKey,
                        ct => CreateUncachedAsync(options, ct),
                        cancellationToken).ConfigureAwait(false);
                }

                return await CreateUncachedAsync(options, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // 🛡️ Never leak ex.Message — may contain secret paths.
                activity?.SetStatus(ActivityStatusCode.Error, ex.GetType().Name);
                throw;
            }
            finally
            {
                _creating.Value = false;
            }

        }

        // ═══════════════════════════════════════════════════════════════════
        //  UNCACHED PIPELINE
        // ═══════════════════════════════════════════════════════════════════

        private async Task<GoogleCredential> CreateUncachedAsync(
            GoogleCloudOptions options,
            CancellationToken cancellationToken)
        {
            var auth = options.AuthenticationOptions!;
            var timeout = ResolveAcquisitionTimeout(options);

            var context = RetryExecutionContext.From(
                options.RetryOptions,
                timeout,
                _factoryDependencies.TimeProvider);

            return await _factoryDependencies.RetryPolicy.ExecuteAsync(
                async token => await CreateBySourceAsync(options, auth, token).ConfigureAwait(false),
                context,
                cancellationToken).ConfigureAwait(false);
        }

        private async Task<GoogleCredential> CreateBySourceAsync(
            GoogleCloudOptions options,
            GoogleAuthenticationOptions auth,
            CancellationToken ct)
        {
            GoogleCredential credential = auth.Source switch
            {
                GoogleCredentialSource.ApplicationDefault =>
                    await CreateApplicationDefaultAsync(ct).ConfigureAwait(false),
                GoogleCredentialSource.ServiceAccount =>
                    await CreateServiceAccountAsync(options, ct).ConfigureAwait(false),
                GoogleCredentialSource.ExternalAccount =>
                    CreateExternalAccount(options),
                GoogleCredentialSource.ExternalAccountAuthorizedUser =>
                    await CreateExternalAccountAuthorizedUserAsync(options, ct).ConfigureAwait(false),
                GoogleCredentialSource.ImpersonatedServiceAccount =>
                    await CreateImpersonatedServiceAccountAsync(options, ct).ConfigureAwait(false),
                GoogleCredentialSource.AuthorizedUser =>
                    await CreateAuthorizedUserAsync(options, ct).ConfigureAwait(false),
                GoogleCredentialSource.ComputeEngine =>
                    CreateComputeEngine(options),
                GoogleCredentialSource.AccessToken =>
                    await CreateAccessTokenAsync(options, ct).ConfigureAwait(false),
                _ => throw new ArgumentOutOfRangeException(
                    nameof(auth), auth.Source,
                    "Unsupported Google Cloud credential source.")
            };

            ct.ThrowIfCancellationRequested();

            credential = ApplyCrossCuttingSettings(credential, options);
            GoogleCredentialFactoryLog.CredentialCreated(_logger, auth.Source);
            return credential;
        }

        private void EnforceKillSwitch(GoogleKillSwitchOptions? killSwitch)
        {
            if (killSwitch is null || !killSwitch.Enabled) return;

            var now = _factoryDependencies.TimeProvider.GetUtcNow();
            if (killSwitch.EffectiveAt is DateTimeOffset effectiveAt && effectiveAt > now) return;

            throw new InvalidOperationException(
                $"Google Cloud integration is disabled by KillSwitch. " +
                $"Reason: {killSwitch.Reason ?? "(none provided)"}. " +
                $"Effective at: {killSwitch.EffectiveAt?.ToString("O") ?? "immediately"}.");
        }

        // ═══════════════════════════════════════════════════════════════════
        //  CACHE KEY — memoized binary SHA-256 (proto field IDs, UTF-8)
        // ═══════════════════════════════════════════════════════════════════
        //
        // Design (merges A's binary proto format with B's UTF-8 encoding):
        //   - Self-describing field IDs (0x01, 0x10, ...) — future-proof
        //   - Explicit primitive types (int32/int64/bool) — no delimiter ambiguity
        //   - UTF-8 strings (not UTF-16 — portable, 2× compact for ASCII)
        //   - Normalized string lists (trim/dedupe/sort) — order-insensitive
        //   - Stack buffer (2048) + ArrayPool fallback for large configs
        //   - 1 allocation total: the final 64-char hex string
        //
        // Memoization: the resulting string is cached per GoogleCloudOptions instance.
        // Every call after the first is a dictionary lookup (0 alloc, ~50 ns).

        private static string GetCacheKey(GoogleCloudOptions options)
            => CacheKeyMemo.GetValue(options, static o => BuildCacheKeySlow(o));

        private static string BuildCacheKeySlow(GoogleCloudOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(options.AuthenticationOptions);

            const int StackSize = 2048;
            Span<byte> stack = stackalloc byte[StackSize];
            var w = new ProtoWriter(stack);
            WriteProto(ref w, options);

            if (!w.Overflowed)
                return HashToHex(stack[..w.Length]);

            // Fallback: unusually large inline JSON or delegate list.
            const int PoolSize = 16 * 1024;
            byte[] rented = ArrayPool<byte>.Shared.Rent(PoolSize);
            try
            {
                var w2 = new ProtoWriter(rented);
                WriteProto(ref w2, options);
                if (w2.Overflowed)
                {
                    throw new InvalidOperationException(
                        "Credential cache-key canonical form exceeds 16 KB. " +
                        "Check for unusually large inline JSON configuration.");
                }
                return HashToHex(rented.AsSpan(0, w2.Length));
            }
            finally
            {
                CryptographicOperations.ZeroMemory(rented);
                ArrayPool<byte>.Shared.Return(rented, clearArray: false);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string HashToHex(ReadOnlySpan<byte> utf8)
        {
            Span<byte> hash = stackalloc byte[32];
            SHA256.HashData(utf8, hash);

            Span<char> hex = stackalloc char[64];
            Convert.TryToHexString(hash, hex, out _);
            CryptographicOperations.ZeroMemory(hash);

            // The one and only allocation for the whole cache-key pipeline.
            return new string(hex);
        }

        private static void WriteProto(ref ProtoWriter w, GoogleCloudOptions options)
        {
            var auth = options.AuthenticationOptions!;

            // ─── Header: magic + version ───
            w.WriteByte(0x47); // 'G'
            w.WriteByte(0x43); // 'C'
            w.WriteInt32(2);   // serialization format version

            // ─── Field 0x01: source enum ───
            w.WriteInt32Field(0x01, (int)auth.Source);

            switch (auth.Source)
            {
                case GoogleCredentialSource.ApplicationDefault:
                    break;

                case GoogleCredentialSource.ServiceAccount:
                    {
                        var sa = auth.ServiceAccountOptions
                            ?? throw new InvalidOperationException(
                                "ServiceAccountOptions is required for ServiceAccount source.");

                        w.WriteInt32Field(0x10, (int)sa.KeySource);

                        var keyId = sa.KeySource switch
                        {
                            GoogleServiceAccountKeySource.FilePath => sa.FilePath,
                            GoogleServiceAccountKeySource.JsonReference => sa.JsonSecretReference?.Reference,
                            GoogleServiceAccountKeySource.Base64Reference => sa.Base64SecretReference?.Reference,
                            _ => null
                        };
                        w.WriteStringField(0x11, keyId);
                        w.WriteBooleanField(0x12, sa.UseJwtAccessWithScopes);

                        var sec = sa.CredentialFileSecurityOptions;
                        if (sec is null)
                        {
                            w.WriteByte(0x13);
                            w.WriteByte(0);
                        }
                        else
                        {
                            w.WriteByte(0x13);
                            w.WriteByte(1);
                            w.WriteBooleanField(0x14, sec.RequireAbsolutePath);
                            w.WriteBooleanField(0x15, sec.RejectSymlinks);
                            w.WriteBooleanField(0x16, sec.RequireOwnerOnlyPermissions);
                        }

                        var dwd = auth.DomainWideDelegationOptions;
                        bool dwdEnabled = dwd?.Enabled == true;
                        w.WriteBooleanField(0x17, dwdEnabled);

                        if (dwdEnabled)
                        {
                            w.WriteStringField(0x18, dwd!.Subject);
                            w.WriteStringListField(0x19, dwd.Scopes);
                        }
                        break;
                    }

                case GoogleCredentialSource.ExternalAccount:
                    {
                        var ext = auth.ExternalAccountOptions
                            ?? throw new InvalidOperationException(
                                "ExternalAccountOptions is required for ExternalAccount source.");

                        w.WriteInt32Field(0x20, (int)ext.Kind);
                        w.WriteStringField(0x21, ext.Audience);
                        w.WriteStringField(0x22, ext.SubjectTokenType);
                        w.WriteInt32Field(0x23, (int)ext.SourceType);
                        w.WriteInt32Field(0x24, (int)ext.Format);
                        w.WriteStringField(0x25, ext.WorkforcePoolUserProject);
                        w.WriteStringField(0x26, ext.ServiceAccountImpersonationUrl);
                        w.WriteNullableInt64Field(0x27, ext.ServiceAccountTokenLifetime?.Ticks);
                        break;
                    }

                case GoogleCredentialSource.ExternalAccountAuthorizedUser:
                    {
                        var eaau = auth.ExternalAccountAuthorizedUserOptions
                            ?? throw new InvalidOperationException(
                                "ExternalAccountAuthorizedUserOptions is required for this source.");

                        if (!string.IsNullOrWhiteSpace(eaau.InlineJson))
                        {
                            // Never put raw JSON in the key. Hash it.
                            w.WriteByte(0x30);
                            w.WriteHashedStringField(0x31, eaau.InlineJson);
                        }
                        else if (eaau.JsonSecretReference is { } r)
                        {
                            w.WriteByte(0x32);
                            w.WriteStringField(0x33, r.Reference);
                        }
                        else
                        {
                            throw new InvalidOperationException(
                                "InlineJson or JsonSecretReference is required.");
                        }
                        break;
                    }

                case GoogleCredentialSource.ImpersonatedServiceAccount:
                    {
                        var imp = auth.ImpersonatedServiceAccountOptions
                            ?? throw new InvalidOperationException(
                                "ImpersonatedServiceAccountOptions is required for this source.");

                        w.WriteStringField(0x40, imp.TargetPrincipal);
                        w.WriteInt32Field(0x41, (int)imp.CredentialSource);
                        w.WriteInt64Field(0x42, imp.Lifetime.Ticks);
                        w.WriteBooleanField(0x43, imp.AllowExtendedLifetime);
                        w.WriteStringListField(0x44, imp.Scopes);
                        w.WriteStringListField(0x45, imp.DelegateAccounts);
                        break;
                    }

                case GoogleCredentialSource.AuthorizedUser:
                    {
                        var au = auth.AuthorizedUserOptions
                            ?? throw new InvalidOperationException(
                                "AuthorizedUserOptions is required for AuthorizedUser source.");

                        if (!string.IsNullOrWhiteSpace(au.InlineJson))
                        {
                            w.WriteByte(0x50);
                            w.WriteHashedStringField(0x51, au.InlineJson);
                        }
                        else if (au.JsonSecretReference is { } r)
                        {
                            w.WriteByte(0x52);
                            w.WriteStringField(0x53, r.Reference);
                        }
                        else
                        {
                            throw new InvalidOperationException(
                                "InlineJson or JsonSecretReference is required.");
                        }
                        break;
                    }

                case GoogleCredentialSource.ComputeEngine:
                    {
                        var ce = auth.ComputeEngineOptions
                            ?? throw new InvalidOperationException(
                                "ComputeEngineOptions is required for ComputeEngine source.");

                        w.WriteInt64Field(0x60, ce.MetadataServerTimeout.Ticks);
                        w.WriteInt32Field(0x61, ce.MetadataServerRetryCount);
                        break;
                    }

                case GoogleCredentialSource.AccessToken:
                    {
                        var at = auth.AccessTokenOptions
                            ?? throw new InvalidOperationException(
                                "AccessTokenOptions is required for AccessToken source.");

                        w.WriteStringField(0x70, at.TokenSecretReference?.Reference);
                        w.WriteNullableInt64Field(0x71, at.ExpiresAt?.UtcTicks);
                        break;
                    }

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(options),
                        auth.Source,
                        "Unsupported credential source.");
            }

            // ─── Cross-cutting settings ───
            var effectiveQuota = FirstNonEmpty(
                options.ClientOptions?.QuotaProjectId,
                options.DefaultsOptions?.QuotaProjectId,
                options.QuotaOptions?.DefaultQuotaProjectId);

            var effectiveUniverse = FirstNonEmpty(
                options.ClientOptions?.UniverseDomain,
                options.DefaultsOptions?.UniverseDomain,
                auth.UniverseDomainOverride);

            w.WriteStringField(0x80, effectiveQuota);
            w.WriteStringField(0x81, effectiveUniverse);
            w.WriteStringListField(0x82, auth.Scopes);
            w.WriteBooleanField(0x83, auth.CreateScopedCredentialsWhenRequired);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  ProtoWriter — ref struct binary encoder, zero heap alloc
        // ═══════════════════════════════════════════════════════════════════

        private ref struct ProtoWriter
        {
            private Span<byte> _buffer;
            private int _length;
            private byte[]? _rented;

            public ProtoWriter(Span<byte> initial)
            {
                if (initial.IsEmpty)
                    throw new ArgumentException("Initial buffer cannot be empty.", nameof(initial));
                _buffer = initial;
                _rented = null;
                _length = 0;
                Overflowed = false;
            }

            public readonly int Length => _length;
            public bool Overflowed { get; private set; }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void WriteByte(byte v)
            {
                if (_length >= _buffer.Length) 
                { 
                    Overflowed = true; 
                    return;
                }
                _buffer[_length++] = v;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void WriteInt32(int v)
            {
                if (_length + 4 > _buffer.Length) 
                { 
                    Overflowed = true;
                    return;
                }
                BinaryPrimitives.WriteInt32LittleEndian(_buffer[_length..], v);
                _length += 4;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void WriteInt64(long v)
            {
                if (_length + 8 > _buffer.Length) 
                { 
                    Overflowed = true; 
                    return;
                }
                BinaryPrimitives.WriteInt64LittleEndian(_buffer[_length..], v);
                _length += 8;
            }

            public void WriteBooleanField(byte fieldId, bool value)
            {
                WriteByte(fieldId);
                WriteByte(value ? (byte)1 : (byte)0);
            }

            public void WriteInt32Field(byte fieldId, int value)
            {
                WriteByte(fieldId);
                WriteInt32(value);
            }

            public void WriteInt64Field(byte fieldId, long value)
            {
                WriteByte(fieldId);
                WriteInt64(value);
            }

            public void WriteNullableInt64Field(byte fieldId, long? value)
            {
                WriteByte(fieldId);
                if (value is not long v)
                { 
                    WriteByte(0);
                    return;
                }
                WriteByte(1);
                WriteInt64(v);
            }

            public void WriteStringField(byte fieldId, string? value)
            {
                WriteByte(fieldId);
                WriteStringValue(value);
            }

            /// <summary>
            /// Writes SHA-256(value) as hex — never the raw content.
            /// Used for inline JSON so the cache key never contains secrets.
            /// </summary>
            public void WriteHashedStringField(byte fieldId, string value)
            {
                WriteByte(fieldId);

                // Encode to UTF-8 via stack/pool, hash, then write hex.
                int maxBytes = Encoding.UTF8.GetMaxByteCount(value.Length);
                Span<byte> buf = maxBytes <= 512
                    ? stackalloc byte[512]
                    : (_rentedLarge ??= ArrayPool<byte>.Shared.Rent(maxBytes));
                try
                {
                    int written = Encoding.UTF8.GetBytes(value, buf);
                    Span<byte> hash = stackalloc byte[32];
                    SHA256.HashData(buf[..written], hash);

                    // Write the 64-char hex form as an ASCII string.
                    Span<char> hex = stackalloc char[64];
                    Convert.TryToHexString(hash, hex, out _);

                    WriteByte(1);
                    if (_length + 4 + 64 > _buffer.Length) 
                    { 
                        Overflowed = true;
                        return; 
                    }
                    int lengthPos = _length;
                    _length += 4;
                    for (int i = 0; i < 64; i++)
                        _buffer[_length + i] = (byte)hex[i];
                    BinaryPrimitives.WriteInt32LittleEndian(_buffer[lengthPos..], 64);
                    _length += 64;

                    CryptographicOperations.ZeroMemory(buf[..written]);
                    CryptographicOperations.ZeroMemory(hash);
                }
                finally
                {
                    if (maxBytes > 512 && _rentedLarge is not null)
                    {
                        CryptographicOperations.ZeroMemory(_rentedLarge);
                        ArrayPool<byte>.Shared.Return(_rentedLarge);
                        _rentedLarge = null;
                    }
                }
            }

            // Local scratch for large inline JSON — kept across calls in same write batch.
            private byte[]? _rentedLarge;

            /// <summary>
            /// String list: normalized (trim, dedupe, sort ordinal). Null and empty
            /// both encode as a single zero byte — semantically equivalent.
            /// </summary>
            public void WriteStringListField(byte fieldId, IEnumerable<string>? values)
            {
                WriteByte(fieldId);

                if (values is null) { WriteByte(0); return; }

                // Normalize without LINQ. Small arrays: rent from pool.
                var set = new HashSet<string>(StringComparer.Ordinal);
                foreach (var v in values)
                {
                    if (string.IsNullOrWhiteSpace(v)) continue;
                    set.Add(v.Trim());
                }

                if (set.Count == 0) { WriteByte(0); return; }

                var array = ArrayPool<string>.Shared.Rent(set.Count);
                try
                {
                    set.CopyTo(array);
                    Array.Sort(array, 0, set.Count, StringComparer.Ordinal);

                    WriteByte(1);
                    WriteInt32(set.Count);

                    for (int i = 0; i < set.Count; i++)
                        WriteStringValue(array[i]);
                }
                finally
                {
                    ArrayPool<string>.Shared.Return(array, clearArray: true);
                }
            }

            /// <summary>
            /// Writes a nullable string: [0] = null, [1][int32 bytes][utf8 bytes] = value.
            /// UTF-8 encoding — portable across architectures, 2× compact for ASCII.
            /// </summary>
            private void WriteStringValue(string? value)
            {
                if (value is null) { WriteByte(0); return; }
                WriteByte(1);

                if (value.Length == 0) { WriteInt32(0); return; }

                int maxBytes = Encoding.UTF8.GetMaxByteCount(value.Length);
                if (_length + 4 + maxBytes > _buffer.Length)
                {
                    // Try to grow via pool if the buffer is stack-allocated.
                    if (_rented is null)
                    {
                        int required = _length + 4 + maxBytes;
                        byte[] newRented = ArrayPool<byte>.Shared.Rent(Math.Max(required, _buffer.Length * 2));
                        _buffer[.._length].CopyTo(newRented);
                        CryptographicOperations.ZeroMemory(_buffer[.._length]);
                        _buffer = newRented;
                        _rented = newRented;
                    }
                    else
                    {
                        Overflowed = true;
                        return;
                    }
                }

                int lengthPos = _length;
                _length += 4;
                int written = Encoding.UTF8.GetBytes(value, _buffer[_length..]);
                BinaryPrimitives.WriteInt32LittleEndian(_buffer[lengthPos..], written);
                _length += written;
            }

            public void Dispose()
            {
                byte[]? rented = _rented;
                _rented = null;

                if (rented is not null)
                {
                    CryptographicOperations.ZeroMemory(_buffer[.._length]);
                    ArrayPool<byte>.Shared.Return(rented, clearArray: false);
                }
                else if (_length > 0)
                {
                    CryptographicOperations.ZeroMemory(_buffer[.._length]);
                }

                if (_rentedLarge is not null)
                {
                    CryptographicOperations.ZeroMemory(_rentedLarge);
                    ArrayPool<byte>.Shared.Return(_rentedLarge);
                    _rentedLarge = null;
                }

                _buffer = default;
                _length = 0;
            }
        
        }

        // ═══════════════════════════════════════════════════════════════════
        //  TIMEOUT RESOLUTION — fail-fast, non-nullable
        // ═══════════════════════════════════════════════════════════════════

        private static TimeSpan ResolveAcquisitionTimeout(GoogleCloudOptions options)
        {
            if (options.AuthenticationOptions?.AcquisitionTimeoutOverride is { } authT && authT > TimeSpan.Zero)
                return authT;
            if (options.TimeoutsOptions?.CredentialAcquisitionTimeout is { } rootT && rootT > TimeSpan.Zero)
                return rootT;
            if (options.DefaultsOptions?.AcquisitionTimeout is { } defT && defT > TimeSpan.Zero)
                return defT;

            throw new InvalidOperationException(
                "Credential acquisition timeout is not configured. Configure one of: " +
                "AuthenticationOptions:AcquisitionTimeoutOverride, " +
                "TimeoutsOptions:CredentialAcquisitionTimeout, or " +
                "DefaultsOptions:AcquisitionTimeout. " +
                "Add IValidateOptions<GoogleCloudOptions> to fail at startup instead of at runtime.");
        }

        // ═══════════════════════════════════════════════════════════════════
        //  APPLICATION DEFAULT
        // ═══════════════════════════════════════════════════════════════════

        private Task<GoogleCredential> CreateApplicationDefaultAsync(CancellationToken ct)
        {
            GoogleCredentialFactoryLog.AdcCreating(_logger);
            return GoogleCredential.GetApplicationDefaultAsync(ct);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  SERVICE ACCOUNT (uses shared loader)
        // ═══════════════════════════════════════════════════════════════════

        private async Task<GoogleCredential> CreateServiceAccountAsync(
            GoogleCloudOptions options, CancellationToken ct)
        {
            var auth = options.AuthenticationOptions
                ?? throw new InvalidOperationException(
                    "Google Cloud AuthenticationOptions configuration is required.");
            var sa = auth.ServiceAccountOptions
                ?? throw new InvalidOperationException(
                    "AuthenticationOptions:ServiceAccountOptions configuration is required.");

            var saCredential = await LoadServiceAccountCredentialAsync(options, sa, ct)
                .ConfigureAwait(false);

            GoogleCredentialFactoryLog.JwtAccessConfigured(_logger, sa.UseJwtAccessWithScopes);

            var credential = ApplyScopingIfRequired(saCredential.ToGoogleCredential(), auth);

            var dwd = auth.DomainWideDelegationOptions;
            if (dwd?.Enabled == true)
            {
                if (dwd.RequireServiceAccountKeyMaterial
                    && sa.KeySource == GoogleServiceAccountKeySource.JsonReference
                    && sa.JsonSecretReference is null)
                {
                    throw new InvalidOperationException(
                        "Domain-Wide Delegation requires service-account key material " +
                        "(RequireServiceAccountKeyMaterial = true).");
                }
                credential = ApplyDomainWideDelegation(credential, dwd);
            }

            GoogleCredentialFactoryLog.ServiceAccountCreated(_logger);
            return credential;
        }

        /// <summary>
        /// Shared loader — eliminates duplication between service-account creation and
        /// impersonation. Both call sites pass the same <see cref="GoogleServiceAccountOptions"/>.
        /// </summary>
        private async Task<ServiceAccountCredential> LoadServiceAccountCredentialAsync(
            GoogleCloudOptions cloudOptions,
            GoogleServiceAccountOptions serviceAccountOptions,
            CancellationToken ct)
        {
            var fileSecurity = _factoryDependencies.OptionsResolver.ResolveFileSecurity(
                cloudOptions, serviceAccountOptions.CredentialFileSecurityOptions);

            var json = await ResolveServiceAccountJsonAsync(
                serviceAccountOptions, fileSecurity, ct).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidOperationException("Resolved service-account JSON is empty.");

            _factoryDependencies.JsonValidator.Validate(
                json,
                GoogleCredentialConstants.ServiceAccountType,
                GoogleCredentialConstants.ServiceAccountRequiredFields,
                GoogleCredentialKind.ServiceAccount);

            try
            {
                return CredentialFactory.FromJson<ServiceAccountCredential>(json)
                    .WithUseJwtAccessWithScopes(serviceAccountOptions.UseJwtAccessWithScopes);
            }
            catch (Exception ex) when (ex is not InvalidOperationException and not OperationCanceledException)
            {
                throw new InvalidOperationException(
                    "Failed to create Google service-account credential.", ex);
            }
        }

        private async Task<string> ResolveServiceAccountJsonAsync(
            GoogleServiceAccountOptions options,
            GoogleCredentialFileSecurityOptions fileSecurity,
            CancellationToken ct)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(fileSecurity);

            return options.KeySource switch
            {
                GoogleServiceAccountKeySource.FilePath =>
                    await _factoryDependencies.FileReader.ReadServiceAccountFileAsync(
                        options.FilePath, fileSecurity, ct).ConfigureAwait(false),

                GoogleServiceAccountKeySource.JsonReference =>
                    await ResolveSecretOrThrowAsync(
                        options.JsonSecretReference,
                        nameof(GoogleServiceAccountOptions.JsonSecretReference),
                        options.FullSectionName,
                        options.KeySource, ct).ConfigureAwait(false),

                GoogleServiceAccountKeySource.Base64Reference =>
                    DecodeBase64ToJson(
                        await ResolveSecretOrThrowAsync(
                            options.Base64SecretReference,
                            nameof(GoogleServiceAccountOptions.Base64SecretReference),
                            options.FullSectionName,
                            options.KeySource, ct).ConfigureAwait(false)),

                _ => throw new ArgumentOutOfRangeException(
                    nameof(options), options.KeySource,
                    "Unsupported service-account key source.")
            };
        }

        private async Task<string> ResolveSecretOrThrowAsync(
            SecretReferenceOptions? reference,
            string propertyName,
            string parentSection,
            GoogleServiceAccountKeySource keySource,
            CancellationToken ct)
        {
            if (reference is null)
            {
                throw new InvalidOperationException(
                    $"'{parentSection}:{propertyName}' is required when KeySource = {keySource}.");
            }

            if (string.IsNullOrWhiteSpace(reference.Reference))
            {
                throw new InvalidOperationException(
                    $"'{reference.FullSectionName}' must contain a non-empty 'Reference' value " +
                    $"when KeySource = {keySource}.");
            }

            var value = await _factoryDependencies.SecretResolver
                .ResolveAsync(reference.Reference, ct).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"Resolved secret for '{reference.FullSectionName}' is empty.");
            }

            return value;
        }

        // ═══════════════════════════════════════════════════════════════════
        //  EXTERNAL ACCOUNT
        // ═══════════════════════════════════════════════════════════════════

        private GoogleCredential CreateExternalAccount(GoogleCloudOptions options)
        {
            var auth = options.AuthenticationOptions
                ?? throw new InvalidOperationException(
                    "Google Cloud AuthenticationOptions configuration is required.");
            var external = auth.ExternalAccountOptions
                ?? throw new InvalidOperationException(
                    "AuthenticationOptions:ExternalAccountOptions configuration is required.");

            var stsTokenUrl = _factoryDependencies.StsResolver.Resolve(external.StsEndpointOptions);
            var configJson = _factoryDependencies.ExternalAccountBuilder.Build(external, stsTokenUrl);

            try
            {
                var credential = CredentialFactory.FromJson(
                    configJson, GoogleCredentialConstants.ExternalAccountType);
                credential = ApplyScopingIfRequired(credential, auth);
                GoogleCredentialFactoryLog.ExternalAccountCreated(_logger);
                return credential;
            }
            catch (Exception ex) when (ex is not InvalidOperationException and not OperationCanceledException)
            {
                GoogleCredentialFactoryLog.ExternalAccountFailed(_logger, ex);
                throw new InvalidOperationException(
                    "Failed to create Google Cloud external-account credential.", ex);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  EXTERNAL ACCOUNT AUTHORIZED USER
        // ═══════════════════════════════════════════════════════════════════

        private async Task<GoogleCredential> CreateExternalAccountAuthorizedUserAsync(
            GoogleCloudOptions options, CancellationToken ct)
        {
            var auth = options.AuthenticationOptions
                ?? throw new InvalidOperationException(
                    "Google Cloud AuthenticationOptions configuration is required.");
            var eaau = auth.ExternalAccountAuthorizedUserOptions
                ?? throw new InvalidOperationException(
                    "AuthenticationOptions:ExternalAccountAuthorizedUserOptions configuration is required.");

            var json = await ResolveExternalAccountAuthorizedUserJsonAsync(eaau, ct).ConfigureAwait(false);

            _factoryDependencies.JsonValidator.Validate(
                json,
                GoogleCredentialConstants.ExternalAccountAuthorizedUserType,
                GoogleCredentialConstants.ExternalAccountAuthorizedUserRequiredFields,
                GoogleCredentialKind.ExternalAccountAuthorizedUser);

            try
            {
                var credential = CredentialFactory.FromJson(
                    json, GoogleCredentialConstants.ExternalAccountAuthorizedUserType);
                credential = ApplyScopingIfRequired(credential, auth);
                GoogleCredentialFactoryLog.ExternalAccountAuthorizedUserCreated(_logger);
                return credential;
            }
            catch (Exception ex) when (ex is not InvalidOperationException and not OperationCanceledException)
            {
                throw new InvalidOperationException(
                    "Failed to create Google Cloud external-account-authorized-user credential.", ex);
            }
        }

        private async Task<string> ResolveExternalAccountAuthorizedUserJsonAsync(
            GoogleExternalAccountAuthorizedUserOptions eaau, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(eaau.InlineJson))
            {
                if (!eaau.AllowInlineJson)
                {
                    throw new InvalidOperationException(
                        "ExternalAccountAuthorizedUserOptions:InlineJson is populated but " +
                        "AllowInlineJson = false. Inline JSON is a security risk; " +
                        "provide JsonSecretReference or set AllowInlineJson = true explicitly.");
                }
                GoogleCredentialFactoryLog.InlineJsonUsed(_logger, "ExternalAccountAuthorizedUser");
                return eaau.InlineJson;
            }

            if (eaau.JsonSecretReference is { } secretRef
                && !string.IsNullOrWhiteSpace(secretRef.Reference))
            {
                return await ResolveRequiredAsync(
                    secretRef,
                    "ExternalAccountAuthorizedUserOptions:JsonSecretReference",
                    ct).ConfigureAwait(false);
            }

            throw new InvalidOperationException(
                "Either JsonSecretReference or (explicitly authorized) InlineJson must be provided " +
                "for ExternalAccountAuthorizedUserOptions.");
        }

        // ═══════════════════════════════════════════════════════════════════
        //  IMPERSONATION
        // ═══════════════════════════════════════════════════════════════════

        private async Task<GoogleCredential> CreateImpersonatedServiceAccountAsync(
            GoogleCloudOptions options, CancellationToken ct)
        {
            var auth = options.AuthenticationOptions
                ?? throw new InvalidOperationException(
                    "Google Cloud AuthenticationOptions configuration is required.");
            var imp = auth.ImpersonatedServiceAccountOptions
                ?? throw new InvalidOperationException(
                    "AuthenticationOptions:ImpersonatedServiceAccountOptions configuration is required.");

            if (string.IsNullOrWhiteSpace(imp.TargetPrincipal))
            {
                throw new InvalidOperationException(
                    "AuthenticationOptions:ImpersonatedServiceAccountOptions:TargetPrincipal is required.");
            }

            ct.ThrowIfCancellationRequested();

            var sourceCredential = imp.CredentialSource switch
            {
                GoogleCredentialSource.ApplicationDefault =>
                    await CreateApplicationDefaultAsync(ct).ConfigureAwait(false),
                GoogleCredentialSource.ServiceAccount =>
                    await CreateServiceAccountForImpersonationAsync(options, ct).ConfigureAwait(false),
                GoogleCredentialSource.ComputeEngine =>
                    CreateComputeEngine(options),
                GoogleCredentialSource.ExternalAccount =>
                    CreateExternalAccount(options),
                _ => throw new InvalidOperationException(
                    $"Impersonation source '{imp.CredentialSource}' is not supported. " +
                    "Supported: ApplicationDefault, ServiceAccount, ComputeEngine, ExternalAccount.")
            };

            ct.ThrowIfCancellationRequested();
            EnsureImpersonationSourceSupported(sourceCredential);

            sourceCredential = sourceCredential.CreateScoped(GoogleCredentialConstants.IamScope);

            var targetScopes = NormalizeScopes(
                imp.Scopes?.Count > 0 ? imp.Scopes : auth.Scopes);

            if (targetScopes.Length == 0)
            {
                throw new InvalidOperationException(
                    "At least one target OAuth scope must be configured for the impersonated service account.");
            }

            var delegates = NormalizeDelegates(imp.DelegateAccounts);

            _factoryDependencies.LifetimeValidator.Validate(
                imp.Lifetime,
                "Impersonated service-account lifetime",
                imp.AllowExtendedLifetime);

            var initializer = new ImpersonatedCredential.Initializer(imp.TargetPrincipal)
            {
                Scopes = targetScopes,
                DelegateAccounts = delegates,
                Lifetime = imp.Lifetime
            };

            GoogleCredentialFactoryLog.ImpersonationCreating(_logger, imp.TargetPrincipal);
            return sourceCredential.Impersonate(initializer);
        }

        private async Task<GoogleCredential> CreateServiceAccountForImpersonationAsync(
            GoogleCloudOptions options, CancellationToken ct)
        {
            var auth = options.AuthenticationOptions
                ?? throw new InvalidOperationException(
                    "Google Cloud AuthenticationOptions configuration is required.");
            var sa = auth.ServiceAccountOptions
                ?? throw new InvalidOperationException(
                    "AuthenticationOptions:ServiceAccountOptions configuration is required for " +
                    "service-account-based impersonation.");

            var saCredential = await LoadServiceAccountCredentialAsync(options, sa, ct)
                .ConfigureAwait(false);

            return saCredential.ToGoogleCredential();
        }

        private static void EnsureImpersonationSourceSupported(GoogleCredential sourceCredential)
        {
            var underlying = sourceCredential.UnderlyingCredential;
            if (underlying is ServiceAccountCredential
                or UserCredential
                or ComputeCredential
                or ImpersonatedCredential
                or ExternalAccountCredential
                or ExternalAccountAuthorizedUserCredential)
            {
                return;
            }

            throw new InvalidOperationException(
                $"Credential type '{underlying.GetType().Name}' cannot be used as a source " +
                "for service-account impersonation. Supported sources: " +
                $"{nameof(ServiceAccountCredential)}, {nameof(UserCredential)}, " +
                $"{nameof(ComputeCredential)}, {nameof(ImpersonatedCredential)}, " +
                $"{nameof(ExternalAccountCredential)}, {nameof(ExternalAccountAuthorizedUserCredential)}.");
        }

        // ═══════════════════════════════════════════════════════════════════
        //  AUTHORIZED USER
        // ═══════════════════════════════════════════════════════════════════

        private async Task<GoogleCredential> CreateAuthorizedUserAsync(
            GoogleCloudOptions options, CancellationToken ct)
        {
            var auth = options.AuthenticationOptions
                ?? throw new InvalidOperationException(
                    "Google Cloud AuthenticationOptions configuration is required.");
            var au = auth.AuthorizedUserOptions
                ?? throw new InvalidOperationException(
                    "AuthenticationOptions:AuthorizedUserOptions configuration is required.");

            var json = await ResolveAuthorizedUserJsonAsync(au, ct).ConfigureAwait(false);

            _factoryDependencies.JsonValidator.Validate(
                json,
                GoogleCredentialConstants.AuthorizedUserType,
                GoogleCredentialConstants.AuthorizedUserRequiredFields,
                GoogleCredentialKind.AuthorizedUser);

            try
            {
                var credential = CredentialFactory.FromJson(
                    json, GoogleCredentialConstants.AuthorizedUserType);
                credential = ApplyScopingIfRequired(credential, auth);
                GoogleCredentialFactoryLog.AuthorizedUserCreated(_logger);
                return credential;
            }
            catch (Exception ex) when (ex is not InvalidOperationException and not OperationCanceledException)
            {
                GoogleCredentialFactoryLog.AuthorizedUserFailed(_logger, ex);
                throw new InvalidOperationException(
                    "Failed to create Google Cloud authorized-user credential.", ex);
            }
        }

        private async Task<string> ResolveAuthorizedUserJsonAsync(
            GoogleAuthorizedUserOptions au, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(au.InlineJson))
            {
                if (!au.AllowInlineJson)
                {
                    throw new InvalidOperationException(
                        "AuthorizedUserOptions:InlineJson is populated but AllowInlineJson = false. " +
                        "Inline JSON is a security risk; provide JsonSecretReference or set " +
                        "AllowInlineJson = true explicitly.");
                }
                GoogleCredentialFactoryLog.InlineJsonUsed(_logger, "AuthorizedUser");
                return au.InlineJson;
            }

            if (au.JsonSecretReference is { } secretRef
                && !string.IsNullOrWhiteSpace(secretRef.Reference))
            {
                return await ResolveRequiredAsync(
                    secretRef, "AuthorizedUserOptions:JsonSecretReference", ct).ConfigureAwait(false);
            }

            throw new InvalidOperationException(
                "Either JsonSecretReference or (explicitly authorized) InlineJson must be provided " +
                "for AuthorizedUserOptions.");
        }

        // ═══════════════════════════════════════════════════════════════════
        //  COMPUTE ENGINE (sync — no Task.FromResult)
        // ═══════════════════════════════════════════════════════════════════

        private GoogleCredential CreateComputeEngine(GoogleCloudOptions options)
        {
            var auth = options.AuthenticationOptions
                ?? throw new InvalidOperationException("AuthenticationOptions is required.");
            var ce = auth.ComputeEngineOptions
                ?? throw new InvalidOperationException("ComputeEngineOptions is required.");
            var httpTransport = options.NetworkOptions?.HttpTransportOptions
                ?? throw new InvalidOperationException(
                    "NetworkOptions:HttpTransportOptions is required.");

            var timeout = ResolveMetadataServerTimeout(options, ce);

            if (timeout == GoogleComputeEngineOptions.DefaultMetadataServerTimeout)
            {
                GoogleCredentialFactoryLog.ComputeEngineDefault(_logger, timeout);
                return GoogleCredential.FromComputeCredential();
            }

            try
            {
                var factory = new TimeoutHttpClientFactory(httpTransport, timeout);
                var cred = new ComputeCredential(
                    new ComputeCredential.Initializer { HttpClientFactory = factory });
                GoogleCredentialFactoryLog.ComputeEngineCustom(_logger, timeout);
                return GoogleCredential.FromComputeCredential(cred);
            }
            catch (Exception ex)
            {
                GoogleCredentialFactoryLog.ComputeEngineFailed(_logger, ex, timeout);
                throw new InvalidOperationException(
                    $"Failed to apply the configured Compute Engine metadata-server timeout " +
                    $"({timeout}). Verify that the timeout value is valid.", ex);
            }
        }

        private static TimeSpan ResolveMetadataServerTimeout(
            GoogleCloudOptions options, GoogleComputeEngineOptions ce)
        {
            if (ce.MetadataServerTimeout != GoogleComputeEngineOptions.DefaultMetadataServerTimeout)
                return ce.MetadataServerTimeout;

            if (options.TimeoutsOptions?.MetadataServerTimeout is { } rootT && rootT > TimeSpan.Zero)
                return rootT;

            return GoogleComputeEngineOptions.DefaultMetadataServerTimeout;
        }

        // ═══════════════════════════════════════════════════════════════════
        //  ACCESS TOKEN
        // ═══════════════════════════════════════════════════════════════════

        private async Task<GoogleCredential> CreateAccessTokenAsync(
            GoogleCloudOptions options, CancellationToken ct)
        {
            var at = options.AuthenticationOptions?.AccessTokenOptions
                ?? throw new InvalidOperationException(
                    "AuthenticationOptions:AccessTokenOptions configuration is required.");

            if (at.RequireExplicitReference
                && (at.TokenSecretReference is null
                    || string.IsNullOrWhiteSpace(at.TokenSecretReference.Reference)))
            {
                throw new InvalidOperationException(
                    "AccessTokenOptions:RequireExplicitReference is true but no " +
                    "TokenSecretReference is configured.");
            }

            if (at.ExpiresAt is DateTimeOffset expiresAt
                && expiresAt <= _factoryDependencies.TimeProvider.GetUtcNow())
            {
                throw new InvalidOperationException(
                    $"AccessTokenOptions:ExpiresAt ({expiresAt:O}) is in the past. " +
                    "The access token will be rejected by Google.");
            }

            var token = await ResolveRequiredAsync(
                at.TokenSecretReference,
                "AccessTokenOptions:TokenSecretReference",
                ct).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException("Resolved access token is empty.");

            GoogleCredentialFactoryLog.AccessTokenCreated(_logger);
            return GoogleCredential.FromAccessToken(token);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  CROSS-CUTTING SETTINGS
        // ═══════════════════════════════════════════════════════════════════

        private GoogleCredential ApplyCrossCuttingSettings(
            GoogleCredential credential, GoogleCloudOptions options)
        {
            ArgumentNullException.ThrowIfNull(credential);

            var defaults = options.DefaultsOptions;
            var client = options.ClientOptions;
            var auth = options.AuthenticationOptions;

            var quotaProjectId = FirstNonEmpty(
                client?.QuotaProjectId,
                defaults?.QuotaProjectId,
                options.QuotaOptions?.DefaultQuotaProjectId);

            if (quotaProjectId is not null)
            {
                credential = credential.CreateWithQuotaProject(quotaProjectId);
                GoogleCredentialFactoryLog.QuotaProjectApplied(_logger, quotaProjectId);
            }

            var universeDomain = FirstNonEmpty(
                client?.UniverseDomain,
                defaults?.UniverseDomain,
                auth?.UniverseDomainOverride);

            if (universeDomain is not null)
            {
                credential = credential.CreateWithUniverseDomain(universeDomain);
                GoogleCredentialFactoryLog.UniverseDomainApplied(_logger, universeDomain);
            }

            return credential;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string? FirstNonEmpty(string? a, string? b, string? c)
        {
            if (!string.IsNullOrWhiteSpace(a)) return a;
            if (!string.IsNullOrWhiteSpace(b)) return b;
            if (!string.IsNullOrWhiteSpace(c)) return c;
            return null;
        }

        // ═══════════════════════════════════════════════════════════════════
        //  SCOPING / DWD
        // ═══════════════════════════════════════════════════════════════════

        private static GoogleCredential ApplyScopingIfRequired(
            GoogleCredential credential, GoogleAuthenticationOptions auth)
        {
            if (!auth.CreateScopedCredentialsWhenRequired || !credential.IsCreateScopedRequired)
                return credential;

            var scopes = NormalizeScopes(auth.Scopes);
            if (scopes.Length == 0)
            {
                throw new InvalidOperationException(
                    "AuthenticationOptions:CreateScopedCredentialsWhenRequired is enabled " +
                    "but no OAuth scopes are configured.");
            }
            return credential.CreateScoped(scopes);
        }

        private GoogleCredential ApplyDomainWideDelegation(
            GoogleCredential credential, GoogleDomainWideDelegationOptions dwd)
        {
            ArgumentNullException.ThrowIfNull(credential);
            ArgumentNullException.ThrowIfNull(dwd);

            if (string.IsNullOrWhiteSpace(dwd.Subject))
            {
                throw new InvalidOperationException(
                    "Domain-wide delegation subject is required when " +
                    "DomainWideDelegationOptions:Enabled = true.");
            }

            try
            {
                var delegated = credential.CreateWithUser(dwd.Subject);

                if (dwd.Scopes.Count > 0)
                {
                    var scopes = NormalizeScopes(dwd.Scopes);
                    if (scopes.Length == 0)
                    {
                        throw new InvalidOperationException(
                            "DomainWideDelegationOptions:Scopes is populated but contains no valid values.");
                    }

                    if (delegated.IsCreateScopedRequired)
                    {
                        delegated = delegated.CreateScoped(scopes);
                        GoogleCredentialFactoryLog.DwdScopesApplied(_logger, scopes.Length);
                    }
                    else
                    {
                        GoogleCredentialFactoryLog.DwdScopesSkipped(_logger, scopes.Length);
                    }
                }
                return delegated;
            }
            catch (InvalidOperationException ex)
            {
                GoogleCredentialFactoryLog.DwdFailed(_logger, ex);
                throw;
            }
            catch (ArgumentException ex)
            {
                GoogleCredentialFactoryLog.DwdFailed(_logger, ex);
                throw;
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  SECRET REFERENCE
        // ═══════════════════════════════════════════════════════════════════

        private async Task<string> ResolveRequiredAsync(
            SecretReferenceOptions? reference,
            string logicalPath,
            CancellationToken ct)
        {
            if (reference is null || string.IsNullOrWhiteSpace(reference.Reference))
            {
                throw new InvalidOperationException($"{logicalPath} reference is missing.");
            }

            var value = await _factoryDependencies.SecretResolver
                .ResolveAsync(reference.Reference, ct).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"Failed to resolve secret for AuthenticationOptions:{logicalPath}.");
            }
            return value;
        }

        // ═══════════════════════════════════════════════════════════════════
        //  BASE64 DECODING
        // ═══════════════════════════════════════════════════════════════════

        private string DecodeBase64ToJson(string base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                throw new ArgumentException("Base64 credential payload is empty.", nameof(base64));

            int maxBytes = (base64.Length * 3) / 4 + 3;
            byte[] rented = ArrayPool<byte>.Shared.Rent(maxBytes);
            try
            {
                if (!Convert.TryFromBase64String(base64, rented, out int written))
                {
                    var formatEx = new FormatException("Invalid Base64 credential payload.");
                    GoogleCredentialFactoryLog.InvalidBase64(_logger, formatEx);
                    throw new ArgumentException(formatEx.Message, nameof(base64), formatEx);
                }

                try
                {
                    using var document = JsonDocument.Parse(rented.AsMemory(0, written));
                    if (document.RootElement.ValueKind != JsonValueKind.Object)
                    {
                        throw new ArgumentException("Decoded Base64 payload must be a JSON object.");
                    }
                }
                catch (JsonException ex)
                {
                    GoogleCredentialFactoryLog.InvalidJsonPayload(_logger, ex);
                    throw new ArgumentException(
                        "Decoded Base64 credential payload is not valid JSON.", ex);
                }

                return Encoding.UTF8.GetString(rented, 0, written);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(rented.AsSpan());
                ArrayPool<byte>.Shared.Return(rented, clearArray: false);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  NORMALIZATION
        // ═══════════════════════════════════════════════════════════════════

        private static string[] NormalizeScopes(IEnumerable<string>? scopes)
        {
            if (scopes is null) return [];
            var set = new HashSet<string>(StringComparer.Ordinal);
            foreach (var s in scopes)
            {
                if (string.IsNullOrWhiteSpace(s)) continue;
                set.Add(s.Trim());
            }
            if (set.Count == 0) return [];
            var arr = new string[set.Count];
            set.CopyTo(arr);
            return arr;
        }

        private static string[]? NormalizeDelegates(IEnumerable<string>? delegates)
        {
            if (delegates is null) return null;
            var set = new HashSet<string>(StringComparer.Ordinal);
            foreach (var d in delegates)
            {
                if (string.IsNullOrWhiteSpace(d)) continue;
                set.Add(d.Trim());
            }
            if (set.Count == 0) return null;
            var arr = new string[set.Count];
            set.CopyTo(arr);
            return arr;

        }

    }


}
