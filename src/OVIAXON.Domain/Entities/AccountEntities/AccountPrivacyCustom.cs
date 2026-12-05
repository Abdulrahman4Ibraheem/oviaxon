namespace OVIAXON.Domain.Entities
{


    #region ================================== ACCOUNT PRIVACY CUSTOM =====================================

    public sealed record AccountPrivacyCustomComparisonKey(long AccountId);

    public sealed record AccountPrivacyCustomSnapshot(
        long AccountId,
        Guid AccountGuid,
        long? TargetAccountId,
        Guid? TargetAccountGuid,
        string? PermissionsBitkeysJson,
        bool Allowed,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        long Status
    );

    public class AccountPrivacyCustom
    {
        private long _account_id;
        private Guid _account_guid;
        private long? _target_account_id;
        private Guid? _target_account_guid;
        private string? _permissions_bitkeys_json;
        private bool _allowed;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long _status;

        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long? TargetAccountId { get => _target_account_id; private set => _target_account_id = value; }
        public Guid? TargetAccountGuid { get => _target_account_guid; private set => _target_account_guid = value; }
        public string? PermissionsBitkeysJson { get => _permissions_bitkeys_json; private set => _permissions_bitkeys_json = value; }
        public bool Allowed { get => _allowed; private set => _allowed = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long Status { get => _status; private set => _status = value; }

        public AccountPrivacyCustom(AccountPrivacyCustom other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountAggregation Privacy Custom\" cannot be null.");
            _account_id = other._account_id; _account_guid = other._account_guid; _target_account_id = other._target_account_id; _target_account_guid = other._target_account_guid; _permissions_bitkeys_json = other._permissions_bitkeys_json; _allowed = other._allowed; _created_at = other._created_at; _updated_at = other._updated_at; _status = other._status;
        }

        private AccountPrivacyCustom(long accountId, Guid accountGuid, long? targetAccountId, Guid? targetAccountGuid, string? permissionsBitkeysJson, bool allowed, DateTime createdAt, DateTime updatedAt, long status)
        {
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (targetAccountId is not null && targetAccountId < 1)
                throw new ArgumentOutOfRangeException(nameof(targetAccountId), "\"target account id\" must be positive.");
            if (targetAccountGuid is not null && targetAccountGuid == Guid.Empty)
                throw new ArgumentException("\"target account guid\" cannot be empty.", nameof(targetAccountGuid));
            if (permissionsBitkeysJson is not null)
            {
                try { _ = System.Text.Json.JsonDocument.Parse(permissionsBitkeysJson); }
                catch (Exception ex) { throw new InvalidOperationException("\"permissions bitkeys json\" is invalid JSON.", ex); }
            }
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            _account_id = accountId;
            _account_guid = accountGuid;
            _target_account_id = targetAccountId;
            _target_account_guid = targetAccountGuid;
            _permissions_bitkeys_json = NormalizeNullableText(permissionsBitkeysJson);
            _allowed = allowed;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _status = status;
        }

        private AccountPrivacyCustom(long accountId, Guid accountGuid, long? targetAccountId, Guid? targetAccountGuid, string? permissionsBitkeysJson, bool allowed, DateTime updateTime)
        {
            _account_id = accountId;
            _account_guid = accountGuid;
            _target_account_id = targetAccountId;
            _target_account_guid = targetAccountGuid;
            _permissions_bitkeys_json = NormalizeNullableText(permissionsBitkeysJson);
            _allowed = allowed;
            _created_at = updateTime;
            _updated_at = updateTime;
            _status = 1;
        }

        public static AccountPrivacyCustom Create(long accountId, Guid accountGuid, DateTime updateTime, long? targetAccountId = null, Guid? targetAccountGuid = null, string? permissionsBitkeysJson = null, bool allowed = false)
        {
            ValidateUtcNow(updateTime);
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (targetAccountId is not null && targetAccountId < 1)
                throw new ArgumentOutOfRangeException(nameof(targetAccountId), "\"target account id\" must be positive.");
            if (targetAccountGuid is not null && targetAccountGuid == Guid.Empty)
                throw new ArgumentException("\"target account guid\" cannot be empty.", nameof(targetAccountGuid));
            if (permissionsBitkeysJson is not null)
            {
                try { _ = System.Text.Json.JsonDocument.Parse(permissionsBitkeysJson); }
                catch (Exception ex) { throw new InvalidOperationException("\"permissions bitkeys json\" is invalid JSON.", ex); }
            }
            return new AccountPrivacyCustom(accountId, accountGuid, targetAccountId, targetAccountGuid, permissionsBitkeysJson, allowed, updateTime);
        }

        public static AccountPrivacyCustom ReconstituteFromDB(long accountId, Guid accountGuid, long? targetAccountId, Guid? targetAccountGuid, string? permissionsBitkeysJson, bool allowed, DateTime createdAt, DateTime updatedAt, long status)
            => new AccountPrivacyCustom(accountId, accountGuid, targetAccountId, targetAccountGuid, permissionsBitkeysJson, allowed, createdAt, updatedAt, status);

        public AccountPrivacyCustomSnapshot ToSnapshot() => new AccountPrivacyCustomSnapshot(_account_id, _account_guid, _target_account_id, _target_account_guid, _permissions_bitkeys_json, _allowed, _created_at, _updated_at, _status);
        public AccountPrivacyCustomComparisonKey ToComparisonKey() => new AccountPrivacyCustomComparisonKey(_account_id);
        public void ChangeTargetAccount(long? targetAccountId, Guid? targetAccountGuid, DateTime updateTime) { ValidateUtcNow(updateTime); if (targetAccountId is not null && targetAccountId < 1) throw new ArgumentOutOfRangeException(nameof(targetAccountId), "\"target account id\" must be positive."); if (targetAccountGuid is not null && targetAccountGuid == Guid.Empty) throw new ArgumentException("\"target account guid\" cannot be empty.", nameof(targetAccountGuid)); if (_target_account_id == targetAccountId && _target_account_guid == targetAccountGuid) return; _target_account_id = targetAccountId; _target_account_guid = targetAccountGuid; _updated_at = updateTime; }
        public void ChangePermissionsBitkeysJson(string? permissionsBitkeysJson, DateTime updateTime) { ValidateUtcNow(updateTime); if (permissionsBitkeysJson is not null) { try { _ = System.Text.Json.JsonDocument.Parse(permissionsBitkeysJson); } catch (Exception ex) { throw new InvalidOperationException("\"permissions bitkeys json\" is invalid JSON.", ex); } } permissionsBitkeysJson = NormalizeNullableText(permissionsBitkeysJson); if (_permissions_bitkeys_json == permissionsBitkeysJson) return; _permissions_bitkeys_json = permissionsBitkeysJson; _updated_at = updateTime; }
        public void Allow(DateTime updateTime) { ValidateUtcNow(updateTime); if (_allowed) return; _allowed = true; _updated_at = updateTime; }
        public void Disallow(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_allowed) return; _allowed = false; _updated_at = updateTime; }
        public void ChangeStatus(long status, DateTime updateTime) { ValidateUtcNow(updateTime); if (_status == status) return; _status = status; _updated_at = updateTime; }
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
        public override bool Equals(object? obj) => obj is AccountPrivacyCustom accountPrivacyCustom && Equals(accountPrivacyCustom);
        public bool Equals(AccountPrivacyCustom? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _account_id == other._account_id && _account_guid == other._account_guid && _target_account_id == other._target_account_id && _target_account_guid == other._target_account_guid && _permissions_bitkeys_json == other._permissions_bitkeys_json && _allowed == other._allowed && _created_at == other._created_at && _updated_at == other._updated_at && _status == other._status; }
        public static bool Equals(AccountPrivacyCustom? left, AccountPrivacyCustom? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is AccountPrivacyCustom accountPrivacyCustom && ComparisonKeyEquals(accountPrivacyCustom);
        public bool ComparisonKeyEquals(AccountPrivacyCustom? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _account_id == other._account_id; }
        public static bool ComparisonKeyEquals(AccountPrivacyCustom? left, AccountPrivacyCustom? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._account_id == right._account_id; }
        public static bool operator ==(AccountPrivacyCustom? left, AccountPrivacyCustom? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(AccountPrivacyCustom? left, AccountPrivacyCustom? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_account_id); hash.Add(_account_guid); hash.Add(_target_account_id); hash.Add(_target_account_guid); hash.Add(_permissions_bitkeys_json); hash.Add(_allowed); hash.Add(_created_at); hash.Add(_updated_at); hash.Add(_status); return hash.ToHashCode(); }
        public static int GetHashCode(AccountPrivacyCustom obj) { if (obj is null) return 0; var hash = new HashCode(); hash.Add(obj._account_id); hash.Add(obj._account_guid); hash.Add(obj._target_account_id); hash.Add(obj._target_account_guid); hash.Add(obj._permissions_bitkeys_json); hash.Add(obj._allowed); hash.Add(obj._created_at); hash.Add(obj._updated_at); hash.Add(obj._status); return hash.ToHashCode(); }
        public int GetHashCodeComparisonKey() => _account_id.GetHashCode();
        public static int ComparisonKeyGetHashCode(AccountPrivacyCustom obj) => obj._account_id.GetHashCode();
        public static readonly IEqualityComparer<AccountPrivacyCustom> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountPrivacyCustom> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<AccountPrivacyCustom> { public bool Equals(AccountPrivacyCustom? left, AccountPrivacyCustom? right) => AccountPrivacyCustom.Equals(left, right); public int GetHashCode(AccountPrivacyCustom obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountPrivacyCustom> { public bool Equals(AccountPrivacyCustom? left, AccountPrivacyCustom? right) => AccountPrivacyCustom.ComparisonKeyEquals(left, right); public int GetHashCode(AccountPrivacyCustom obj) => obj._account_id.GetHashCode(); }
    }

    #endregion


}
