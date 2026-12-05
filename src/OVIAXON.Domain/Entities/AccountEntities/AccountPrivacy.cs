namespace OVIAXON.Domain.Entities
{


    #region ================================== ACCOUNT PRIVACY =====================================

    public sealed record AccountPrivacyComparisonKey(long AccountId);

    public sealed record AccountPrivacySnapshot(
        long AccountId,
        Guid AccountGuid,
        long FirstPrivacyBitkeys,
        long SecondPrivacyBitkeys,
        long ThirdPrivacyBitkeys,
        long FourthPrivacyBitkeys,
        long FifthPrivacyBitkeys,
        bool CustomPrivacyEnabled,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        long Status
    );

    public class AccountPrivacy
    {
        private long _account_id;
        private Guid _account_guid;
        private long _first_privacy_bitkeys;
        private long _second_privacy_bitkeys;
        private long _third_privacy_bitkeys;
        private long _fourth_privacy_bitkeys;
        private long _fifth_privacy_bitkeys;
        private bool _custom_privacy_enabled;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long _status;

        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long FirstPrivacyBitkeys { get => _first_privacy_bitkeys; private set => _first_privacy_bitkeys = value; }
        public long SecondPrivacyBitkeys { get => _second_privacy_bitkeys; private set => _second_privacy_bitkeys = value; }
        public long ThirdPrivacyBitkeys { get => _third_privacy_bitkeys; private set => _third_privacy_bitkeys = value; }
        public long FourthPrivacyBitkeys { get => _fourth_privacy_bitkeys; private set => _fourth_privacy_bitkeys = value; }
        public long FifthPrivacyBitkeys { get => _fifth_privacy_bitkeys; private set => _fifth_privacy_bitkeys = value; }
        public bool CustomPrivacyEnabled { get => _custom_privacy_enabled; private set => _custom_privacy_enabled = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long Status { get => _status; private set => _status = value; }

        public AccountPrivacy(AccountPrivacy other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountAggregation Privacy\" cannot be null.");
            _account_id = other._account_id; _account_guid = other._account_guid; _first_privacy_bitkeys = other._first_privacy_bitkeys; _second_privacy_bitkeys = other._second_privacy_bitkeys; _third_privacy_bitkeys = other._third_privacy_bitkeys; _fourth_privacy_bitkeys = other._fourth_privacy_bitkeys; _fifth_privacy_bitkeys = other._fifth_privacy_bitkeys; _custom_privacy_enabled = other._custom_privacy_enabled; _created_at = other._created_at; _updated_at = other._updated_at; _status = other._status;
        }

        private AccountPrivacy(long accountId, Guid accountGuid, long firstPrivacyBitkeys, long secondPrivacyBitkeys, long thirdPrivacyBitkeys, long fourthPrivacyBitkeys, long fifthPrivacyBitkeys, bool customPrivacyEnabled, DateTime createdAt, DateTime updatedAt, long status)
        {
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            _account_id = accountId;
            _account_guid = accountGuid;
            _first_privacy_bitkeys = firstPrivacyBitkeys;
            _second_privacy_bitkeys = secondPrivacyBitkeys;
            _third_privacy_bitkeys = thirdPrivacyBitkeys;
            _fourth_privacy_bitkeys = fourthPrivacyBitkeys;
            _fifth_privacy_bitkeys = fifthPrivacyBitkeys;
            _custom_privacy_enabled = customPrivacyEnabled;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _status = status;
        }

        private AccountPrivacy(long accountId, Guid accountGuid, DateTime updateTime)
        {
            _account_id = accountId;
            _account_guid = accountGuid;
            _created_at = updateTime;
            _updated_at = updateTime;
            _status = 1;
        }

        public static AccountPrivacy Create(long accountId, Guid accountGuid, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            return new AccountPrivacy(accountId, accountGuid, updateTime);
        }

        public static AccountPrivacy ReconstituteFromDB(long accountId, Guid accountGuid, long firstPrivacyBitkeys, long secondPrivacyBitkeys, long thirdPrivacyBitkeys, long fourthPrivacyBitkeys, long fifthPrivacyBitkeys, bool customPrivacyEnabled, DateTime createdAt, DateTime updatedAt, long status)
            => new AccountPrivacy(accountId, accountGuid, firstPrivacyBitkeys, secondPrivacyBitkeys, thirdPrivacyBitkeys, fourthPrivacyBitkeys, fifthPrivacyBitkeys, customPrivacyEnabled, createdAt, updatedAt, status);

        public AccountPrivacySnapshot ToSnapshot() => new AccountPrivacySnapshot(_account_id, _account_guid, _first_privacy_bitkeys, _second_privacy_bitkeys, _third_privacy_bitkeys, _fourth_privacy_bitkeys, _fifth_privacy_bitkeys, _custom_privacy_enabled, _created_at, _updated_at, _status);
        public AccountPrivacyComparisonKey ToComparisonKey() => new AccountPrivacyComparisonKey(_account_id);

        public void ChangeFirstPrivacyBitkeys(long value, DateTime updateTime) { ValidateUtcNow(updateTime); if (_first_privacy_bitkeys == value) return; _first_privacy_bitkeys = value; _updated_at = updateTime; }
        public void ChangeSecondPrivacyBitkeys(long value, DateTime updateTime) { ValidateUtcNow(updateTime); if (_second_privacy_bitkeys == value) return; _second_privacy_bitkeys = value; _updated_at = updateTime; }
        public void ChangeThirdPrivacyBitkeys(long value, DateTime updateTime) { ValidateUtcNow(updateTime); if (_third_privacy_bitkeys == value) return; _third_privacy_bitkeys = value; _updated_at = updateTime; }
        public void ChangeFourthPrivacyBitkeys(long value, DateTime updateTime) { ValidateUtcNow(updateTime); if (_fourth_privacy_bitkeys == value) return; _fourth_privacy_bitkeys = value; _updated_at = updateTime; }
        public void ChangeFifthPrivacyBitkeys(long value, DateTime updateTime) { ValidateUtcNow(updateTime); if (_fifth_privacy_bitkeys == value) return; _fifth_privacy_bitkeys = value; _updated_at = updateTime; }
        public void EnableCustomPrivacy(DateTime updateTime) { ValidateUtcNow(updateTime); if (_custom_privacy_enabled) return; _custom_privacy_enabled = true; _updated_at = updateTime; }
        public void DisableCustomPrivacy(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_custom_privacy_enabled) return; _custom_privacy_enabled = false; _updated_at = updateTime; }
        public void ChangeStatus(long status, DateTime updateTime) { ValidateUtcNow(updateTime); if (_status == status) return; _status = status; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is AccountPrivacy accountPrivacy && Equals(accountPrivacy);
        public bool Equals(AccountPrivacy? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _account_id == other._account_id && _account_guid == other._account_guid && _first_privacy_bitkeys == other._first_privacy_bitkeys && _second_privacy_bitkeys == other._second_privacy_bitkeys && _third_privacy_bitkeys == other._third_privacy_bitkeys && _fourth_privacy_bitkeys == other._fourth_privacy_bitkeys && _fifth_privacy_bitkeys == other._fifth_privacy_bitkeys && _custom_privacy_enabled == other._custom_privacy_enabled && _created_at == other._created_at && _updated_at == other._updated_at && _status == other._status; }
        public static bool Equals(AccountPrivacy? left, AccountPrivacy? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is AccountPrivacy accountPrivacy && ComparisonKeyEquals(accountPrivacy);
        public bool ComparisonKeyEquals(AccountPrivacy? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _account_id == other._account_id; }
        public static bool ComparisonKeyEquals(AccountPrivacy? left, AccountPrivacy? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._account_id == right._account_id; }
        public static bool operator ==(AccountPrivacy? left, AccountPrivacy? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(AccountPrivacy? left, AccountPrivacy? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_account_id); hash.Add(_account_guid); hash.Add(_first_privacy_bitkeys); hash.Add(_second_privacy_bitkeys); hash.Add(_third_privacy_bitkeys); hash.Add(_fourth_privacy_bitkeys); hash.Add(_fifth_privacy_bitkeys); hash.Add(_custom_privacy_enabled); hash.Add(_created_at); hash.Add(_updated_at); hash.Add(_status); return hash.ToHashCode(); }
        public static int GetHashCode(AccountPrivacy obj) { if (obj is null) return 0; var hash = new HashCode(); hash.Add(obj._account_id); hash.Add(obj._account_guid); hash.Add(obj._first_privacy_bitkeys); hash.Add(obj._second_privacy_bitkeys); hash.Add(obj._third_privacy_bitkeys); hash.Add(obj._fourth_privacy_bitkeys); hash.Add(obj._fifth_privacy_bitkeys); hash.Add(obj._custom_privacy_enabled); hash.Add(obj._created_at); hash.Add(obj._updated_at); hash.Add(obj._status); return hash.ToHashCode(); }
        public int GetHashCodeComparisonKey() => _account_id.GetHashCode();
        public static int ComparisonKeyGetHashCode(AccountPrivacy obj) => obj._account_id.GetHashCode();
        public static readonly IEqualityComparer<AccountPrivacy> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountPrivacy> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<AccountPrivacy> { public bool Equals(AccountPrivacy? left, AccountPrivacy? right) => AccountPrivacy.Equals(left, right); public int GetHashCode(AccountPrivacy obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountPrivacy> { public bool Equals(AccountPrivacy? left, AccountPrivacy? right) => AccountPrivacy.ComparisonKeyEquals(left, right); public int GetHashCode(AccountPrivacy obj) => obj._account_id.GetHashCode(); }
    }

    #endregion



}
