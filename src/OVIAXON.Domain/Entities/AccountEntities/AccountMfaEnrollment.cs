namespace OVIAXON.Domain.Entities
{


    #region ================================== ACCOUNT MFA ENROLLMENT =====================================

    public sealed record AccountMfaEnrollmentComparisonKey(Guid AccountGuid, int MfaMethodCode);

    public sealed record AccountMfaEnrollmentSnapshot(
        long ID,
        Guid GUID,
        long AccountId,
        Guid AccountGuid,
        int MfaMethodCode,
        string? Label,
        byte[]? SecretCiphertext,
        byte[]? SecretNonce,
        bool IsEnabled,
        bool IsPrimary,
        DateTime EnrolledAt,
        DateTime? VerifiedAt,
        DateTime? LastUsedAt,
        DateTime? DisabledAt,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        DateTime? DeletedAt,
        byte[] RowVersion
    );

    public class AccountMfaEnrollment
    {
        private const int MaxLabelLength = 255;

        private long _ID;
        private Guid _GUID;
        private long _account_id;
        private Guid _account_guid;
        private int _mfa_method_code;
        private string? _label;
        private byte[]? _secret_ciphertext;
        private byte[]? _secret_nonce;
        private bool _is_enabled;
        private bool _is_primary;
        private DateTime _enrolled_at;
        private DateTime? _verified_at;
        private DateTime? _last_used_at;
        private DateTime? _disabled_at;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private byte[] _row_version;

        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }
        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public int MfaMethodCode { get => _mfa_method_code; private set => _mfa_method_code = value; }
        public string? Label { get => _label; private set => _label = value; }
        public byte[]? SecretCiphertext { get => _secret_ciphertext; private set => _secret_ciphertext = value; }
        public byte[]? SecretNonce { get => _secret_nonce; private set => _secret_nonce = value; }
        public bool IsEnabled { get => _is_enabled; private set => _is_enabled = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public DateTime EnrolledAt { get => _enrolled_at; private set => _enrolled_at = value; }
        public DateTime? VerifiedAt { get => _verified_at; private set => _verified_at = value; }
        public DateTime? LastUsedAt { get => _last_used_at; private set => _last_used_at = value; }
        public DateTime? DisabledAt { get => _disabled_at; private set => _disabled_at = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public AccountMfaEnrollment(AccountMfaEnrollment other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountAggregation MFA Enrollment\" cannot be null.");
            _ID = other._ID; _GUID = other._GUID; _account_id = other._account_id; _account_guid = other._account_guid; _mfa_method_code = other._mfa_method_code; _label = other._label; _secret_ciphertext = other._secret_ciphertext; _secret_nonce = other._secret_nonce; _is_enabled = other._is_enabled; _is_primary = other._is_primary; _enrolled_at = other._enrolled_at; _verified_at = other._verified_at; _last_used_at = other._last_used_at; _disabled_at = other._disabled_at; _created_at = other._created_at; _updated_at = other._updated_at; _deleted_at = other._deleted_at; _row_version = other._row_version;
        }

        private AccountMfaEnrollment(long id, Guid guid, long accountId, Guid accountGuid, int mfaMethodCode, string? label, byte[]? secretCiphertext, byte[]? secretNonce, bool isEnabled, bool isPrimary, DateTime enrolledAt, DateTime? verifiedAt, DateTime? lastUsedAt, DateTime? disabledAt, DateTime createdAt, DateTime updatedAt, DateTime? deletedAt, byte[] rowVersion)
        {
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (mfaMethodCode < 1)
                throw new ArgumentOutOfRangeException(nameof(mfaMethodCode), "\"mfa method code\" must be positive.");
            if (label is not null && label.Length > MaxLabelLength)
                throw new InvalidOperationException($"Maximum \"label\" Length is {MaxLabelLength} characters.");
            if (secretNonce is not null && secretNonce.Length != 24)
                throw new ArgumentOutOfRangeException(nameof(secretNonce), "\"secret nonce\" must be 24 bytes when provided.");
            if (enrolledAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(enrolledAt), "\"enrolled at\" cannot be in the future.");
            if (verifiedAt is not null && verifiedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(verifiedAt), "\"verified at\" cannot be in the future.");
            if (lastUsedAt is not null && lastUsedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(lastUsedAt), "\"last used at\" cannot be in the future.");
            if (disabledAt is not null && disabledAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(disabledAt), "\"disabled at\" cannot be in the future.");
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (deletedAt is not null && deletedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(deletedAt), "\"deleted at\" cannot be in the future.");
            if (rowVersion is null)
                throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");

            _ID = id; _GUID = guid; _account_id = accountId; _account_guid = accountGuid; _mfa_method_code = mfaMethodCode; _label = NormalizeNullableText(label); _secret_ciphertext = secretCiphertext; _secret_nonce = secretNonce; _is_enabled = isEnabled; _is_primary = isPrimary; _enrolled_at = enrolledAt; _verified_at = verifiedAt; _last_used_at = lastUsedAt; _disabled_at = disabledAt; _created_at = createdAt; _updated_at = updatedAt; _deleted_at = deletedAt; _row_version = rowVersion;
        }

        private AccountMfaEnrollment(long accountId, Guid accountGuid, int mfaMethodCode, string? label, byte[]? secretCiphertext, byte[]? secretNonce, bool isEnabled, bool isPrimary, DateTime updateTime)
        {
            _account_id = accountId; _account_guid = accountGuid; _mfa_method_code = mfaMethodCode; _label = NormalizeNullableText(label); _secret_ciphertext = secretCiphertext; _secret_nonce = secretNonce; _is_enabled = isEnabled; _is_primary = isPrimary; _enrolled_at = updateTime; _created_at = updateTime; _updated_at = updateTime;
        }

        public static AccountMfaEnrollment Create(long accountId, Guid accountGuid, int mfaMethodCode, DateTime updateTime, string? label = null, byte[]? secretCiphertext = null, byte[]? secretNonce = null, bool isPrimary = false, bool isEnabled = true)
        {
            ValidateUtcNow(updateTime);
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (mfaMethodCode < 1)
                throw new ArgumentOutOfRangeException(nameof(mfaMethodCode), "\"mfa method code\" must be positive.");
            label = NormalizeNullableText(label);
            if (label is not null && label.Length > MaxLabelLength)
                throw new InvalidOperationException($"Maximum \"label\" Length is {MaxLabelLength} characters.");
            if (secretNonce is not null && secretNonce.Length != 24)
                throw new ArgumentOutOfRangeException(nameof(secretNonce), "\"secret nonce\" must be 24 bytes when provided.");
            return new AccountMfaEnrollment(accountId, accountGuid, mfaMethodCode, label, secretCiphertext, secretNonce, isEnabled, isPrimary, updateTime);
        }

        public static AccountMfaEnrollment ReconstituteFromDB(long id, Guid guid, long accountId, Guid accountGuid, int mfaMethodCode, string? label, byte[]? secretCiphertext, byte[]? secretNonce, bool isEnabled, bool isPrimary, DateTime enrolledAt, DateTime? verifiedAt, DateTime? lastUsedAt, DateTime? disabledAt, DateTime createdAt, DateTime updatedAt, DateTime? deletedAt, byte[] rowVersion)
            => new AccountMfaEnrollment(id, guid, accountId, accountGuid, mfaMethodCode, label, secretCiphertext, secretNonce, isEnabled, isPrimary, enrolledAt, verifiedAt, lastUsedAt, disabledAt, createdAt, updatedAt, deletedAt, rowVersion);

        public AccountMfaEnrollmentSnapshot ToSnapshot() => new AccountMfaEnrollmentSnapshot(_ID, _GUID, _account_id, _account_guid, _mfa_method_code, _label, _secret_ciphertext, _secret_nonce, _is_enabled, _is_primary, _enrolled_at, _verified_at, _last_used_at, _disabled_at, _created_at, _updated_at, _deleted_at, _row_version);
        public AccountMfaEnrollmentComparisonKey ToComparisonKey() => new AccountMfaEnrollmentComparisonKey(_account_guid, _mfa_method_code);

        public void ChangeLabel(string? label, DateTime updateTime) { ValidateUtcNow(updateTime); label = NormalizeNullableText(label); if (label is not null && label.Length > MaxLabelLength) throw new InvalidOperationException($"Maximum \"label\" Length is {MaxLabelLength} characters."); if (_label == label) return; _label = label; _updated_at = updateTime; }
        public void SetSecret(byte[]? secretCiphertext, byte[]? secretNonce, DateTime updateTime) { ValidateUtcNow(updateTime); if (secretNonce is not null && secretNonce.Length != 24) throw new ArgumentOutOfRangeException(nameof(secretNonce), "\"secret nonce\" must be 24 bytes when provided."); _secret_ciphertext = secretCiphertext; _secret_nonce = secretNonce; _updated_at = updateTime; }
        public void Verify(DateTime updateTime) { ValidateUtcNow(updateTime); _verified_at = updateTime; _updated_at = updateTime; }
        public void MarkLastUsed(DateTime updateTime) { ValidateUtcNow(updateTime); _last_used_at = updateTime; _updated_at = updateTime; }
        public void Disable(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_is_enabled && _disabled_at is not null) return; _is_enabled = false; _disabled_at = updateTime; _updated_at = updateTime; }
        public void Enable(DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_enabled && _disabled_at is null) return; _is_enabled = true; _disabled_at = null; _updated_at = updateTime; }
        public void Prime(DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_primary) return; _is_primary = true; _updated_at = updateTime; }
        public void Unprime(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_is_primary) return; _is_primary = false; _updated_at = updateTime; }
        public void Delete(DateTime updateTime) { ValidateUtcNow(updateTime); if (_deleted_at is not null) return; _deleted_at = updateTime; _is_enabled = false; _is_primary = false; _updated_at = updateTime; }
        public void Restore(DateTime updateTime) { ValidateUtcNow(updateTime); if (_deleted_at is null) return; _deleted_at = null; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;
        private static string? NormalizeNullableText(string? value) { if (string.IsNullOrWhiteSpace(value)) return null; return value.Trim(); }
        
        private static void ValidateUtcNow(DateTime updateTime) 
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow) 
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future."); 
        }

        public override bool Equals(object? obj) => obj is AccountMfaEnrollment accountMfaEnrollment && Equals(accountMfaEnrollment);
        public bool Equals(AccountMfaEnrollment? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _ID == other._ID && _GUID == other._GUID && _account_id == other._account_id && _account_guid == other._account_guid && _mfa_method_code == other._mfa_method_code && _label == other._label && SequenceEqual(_secret_ciphertext, other._secret_ciphertext) && SequenceEqual(_secret_nonce, other._secret_nonce) && _is_enabled == other._is_enabled && _is_primary == other._is_primary && _enrolled_at == other._enrolled_at && _verified_at == other._verified_at && _last_used_at == other._last_used_at && _disabled_at == other._disabled_at && _created_at == other._created_at && _updated_at == other._updated_at && _deleted_at == other._deleted_at && SequenceEqual(_row_version, other._row_version); }
        public static bool Equals(AccountMfaEnrollment? left, AccountMfaEnrollment? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is AccountMfaEnrollment accountMfaEnrollment && ComparisonKeyEquals(accountMfaEnrollment);
        public bool ComparisonKeyEquals(AccountMfaEnrollment? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _account_guid == other._account_guid && _mfa_method_code == other._mfa_method_code; }
        public static bool ComparisonKeyEquals(AccountMfaEnrollment? left, AccountMfaEnrollment? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._account_guid == right._account_guid && left._mfa_method_code == right._mfa_method_code; }
        public static bool operator ==(AccountMfaEnrollment? left, AccountMfaEnrollment? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(AccountMfaEnrollment? left, AccountMfaEnrollment? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_ID); hash.Add(_GUID); hash.Add(_account_id); hash.Add(_account_guid); hash.Add(_mfa_method_code); hash.Add(_label); hash.AddBytes(_secret_ciphertext); hash.AddBytes(_secret_nonce); hash.Add(_is_enabled); hash.Add(_is_primary); hash.Add(_enrolled_at); hash.Add(_verified_at); hash.Add(_last_used_at); hash.Add(_disabled_at); hash.Add(_created_at); hash.Add(_updated_at); hash.Add(_deleted_at); hash.AddBytes(_row_version); return hash.ToHashCode(); }
        public static int GetHashCode(AccountMfaEnrollment obj) { if (obj is null) return 0; var hash = new HashCode(); hash.Add(obj._ID); hash.Add(obj._GUID); hash.Add(obj._account_id); hash.Add(obj._account_guid); hash.Add(obj._mfa_method_code); hash.Add(obj._label); hash.AddBytes(obj._secret_ciphertext); hash.AddBytes(obj._secret_nonce); hash.Add(obj._is_enabled); hash.Add(obj._is_primary); hash.Add(obj._enrolled_at); hash.Add(obj._verified_at); hash.Add(obj._last_used_at); hash.Add(obj._disabled_at); hash.Add(obj._created_at); hash.Add(obj._updated_at); hash.Add(obj._deleted_at); hash.AddBytes(obj._row_version); return hash.ToHashCode(); }
        public int GetHashCodeComparisonKey() => HashCode.Combine(_account_guid, _mfa_method_code);
        public static int ComparisonKeyGetHashCode(AccountMfaEnrollment obj) => HashCode.Combine(obj._account_guid, obj._mfa_method_code);


        public static bool SequenceEqual(byte[]? x, byte[]? y)
        {
            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return x.AsSpan().SequenceEqual(y);
        }



        public static readonly IEqualityComparer<AccountMfaEnrollment> FullComparer = new FullEqualityComparer();

        public static readonly IEqualityComparer<AccountMfaEnrollment> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();


        private sealed class FullEqualityComparer : IEqualityComparer<AccountMfaEnrollment>
        {
            public bool Equals(AccountMfaEnrollment? left, AccountMfaEnrollment? right)
                => AccountMfaEnrollment.Equals(left, right);
            public int GetHashCode(AccountMfaEnrollment obj)
                => obj?.GetHashCode() ?? 0;
        }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountMfaEnrollment>
        {
            public bool Equals(AccountMfaEnrollment? left, AccountMfaEnrollment? right)
                => AccountMfaEnrollment.ComparisonKeyEquals(left, right);
            public int GetHashCode(AccountMfaEnrollment obj)
                => obj.GetHashCodeComparisonKey();
        }


    }

    #endregion


}
