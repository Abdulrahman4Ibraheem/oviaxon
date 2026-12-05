namespace OVIAXON.Domain.Entities
{


    #region ================================== ACCOUNT SECURITY =====================================

    public sealed record AccountSecurityComparisonKey(Guid AccountGuid);

    public sealed record AccountSecuritySnapshot(
        long AccountId,
        Guid AccountGuid,
        int FailedLoginAttempts,
        DateTime? LastFailedLoginAt,
        DateTime? LockedUntil,
        DateTime? LastLoginAt,
        string? LastLoginIp,
        string? LastLoginUserAgent,
        bool MfaRequired,
        bool PasswordResetRequired,
        DateTime UpdatedAt,
        byte[] RowVersion
    );

    public class AccountSecurity
    {
        private const int MaxLastLoginIpLength = 50;
        private const int MaxLastLoginUserAgentLength = 512;

        private long _account_id;
        private Guid _account_guid;
        private int _failed_login_attempts;
        private DateTime? _last_failed_login_at;
        private DateTime? _locked_until;
        private DateTime? _last_login_at;
        private string? _last_login_ip;
        private string? _last_login_user_agent;
        private bool _mfa_required;
        private bool _password_reset_required;
        private DateTime _updated_at;
        private byte[] _row_version;

        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public int FailedLoginAttempts { get => _failed_login_attempts; private set => _failed_login_attempts = value; }
        public DateTime? LastFailedLoginAt { get => _last_failed_login_at; private set => _last_failed_login_at = value; }
        public DateTime? LockedUntil { get => _locked_until; private set => _locked_until = value; }
        public DateTime? LastLoginAt { get => _last_login_at; private set => _last_login_at = value; }
        public string? LastLoginIp { get => _last_login_ip; private set => _last_login_ip = value; }
        public string? LastLoginUserAgent { get => _last_login_user_agent; private set => _last_login_user_agent = value; }
        public bool MfaRequired { get => _mfa_required; private set => _mfa_required = value; }
        public bool PasswordResetRequired { get => _password_reset_required; private set => _password_reset_required = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public AccountSecurity(AccountSecurity other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountAggregation SecurityHelper\" cannot be null.");

            _account_id = other._account_id;
            _account_guid = other._account_guid;
            _failed_login_attempts = other._failed_login_attempts;
            _last_failed_login_at = other._last_failed_login_at;
            _locked_until = other._locked_until;
            _last_login_at = other._last_login_at;
            _last_login_ip = other._last_login_ip;
            _last_login_user_agent = other._last_login_user_agent;
            _mfa_required = other._mfa_required;
            _password_reset_required = other._password_reset_required;
            _updated_at = other._updated_at;
            _row_version = other._row_version;
        }

        private AccountSecurity(long accountId, Guid accountGuid, int failedLoginAttempts, DateTime? lastFailedLoginAt, DateTime? lockedUntil, DateTime? lastLoginAt, string? lastLoginIp, string? lastLoginUserAgent, bool mfaRequired, bool passwordResetRequired, DateTime updatedAt, byte[] rowVersion)
        {
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (failedLoginAttempts < 0)
                throw new ArgumentOutOfRangeException(nameof(failedLoginAttempts), "\"failed login attempts\" must be non-negative.");
            if (lastFailedLoginAt is not null && lastFailedLoginAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(lastFailedLoginAt), "\"last failed login at\" cannot be in the future.");
            if (lockedUntil is not null && lockedUntil > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(lockedUntil), "\"locked until\" cannot be in the future.");
            if (lastLoginAt is not null && lastLoginAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(lastLoginAt), "\"last login at\" cannot be in the future.");
            if (lastLoginIp is not null && lastLoginIp.Length > MaxLastLoginIpLength)
                throw new InvalidOperationException($"Maximum \"last login ip\" Length is {MaxLastLoginIpLength} characters.");
            if (lastLoginUserAgent is not null && lastLoginUserAgent.Length > MaxLastLoginUserAgentLength)
                throw new InvalidOperationException($"Maximum \"last login user agent\" Length is {MaxLastLoginUserAgentLength} characters.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (rowVersion is null)
                throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");

            _account_id = accountId;
            _account_guid = accountGuid;
            _failed_login_attempts = failedLoginAttempts;
            _last_failed_login_at = lastFailedLoginAt;
            _locked_until = lockedUntil;
            _last_login_at = lastLoginAt;
            _last_login_ip = NormalizeNullableText(lastLoginIp);
            _last_login_user_agent = NormalizeNullableText(lastLoginUserAgent);
            _mfa_required = mfaRequired;
            _password_reset_required = passwordResetRequired;
            _updated_at = updatedAt;
            _row_version = rowVersion;
        }

        private AccountSecurity(long accountId, Guid accountGuid, DateTime updateTime)
        {
            _account_id = accountId;
            _account_guid = accountGuid;
            _updated_at = updateTime;
        }

        public static AccountSecurity Create(long accountId, Guid accountGuid, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));

            return new AccountSecurity(accountId, accountGuid, updateTime);
        }

        public static AccountSecurity ReconstituteFromDB(long accountId, Guid accountGuid, int failedLoginAttempts, DateTime? lastFailedLoginAt, DateTime? lockedUntil, DateTime? lastLoginAt, string? lastLoginIp, string? lastLoginUserAgent, bool mfaRequired, bool passwordResetRequired, DateTime updatedAt, byte[] rowVersion)
            => new AccountSecurity(accountId, accountGuid, failedLoginAttempts, lastFailedLoginAt, lockedUntil, lastLoginAt, lastLoginIp, lastLoginUserAgent, mfaRequired, passwordResetRequired, updatedAt, rowVersion);

        public AccountSecuritySnapshot ToSnapshot()
            => new AccountSecuritySnapshot(_account_id, _account_guid, _failed_login_attempts, _last_failed_login_at, _locked_until, _last_login_at, _last_login_ip, _last_login_user_agent, _mfa_required, _password_reset_required, _updated_at, _row_version);

        public AccountSecurityComparisonKey ToComparisonKey() => new AccountSecurityComparisonKey(_account_guid);

        public void SetLoginSuccess(DateTime updateTime, string? loginIp = null, string? loginUserAgent = null)
        {
            ValidateUtcNow(updateTime);
            loginIp = NormalizeNullableText(loginIp);
            loginUserAgent = NormalizeNullableText(loginUserAgent);
            if (loginIp is not null && loginIp.Length > MaxLastLoginIpLength)
                throw new InvalidOperationException($"Maximum \"last login ip\" Length is {MaxLastLoginIpLength} characters.");
            if (loginUserAgent is not null && loginUserAgent.Length > MaxLastLoginUserAgentLength)
                throw new InvalidOperationException($"Maximum \"last login user agent\" Length is {MaxLastLoginUserAgentLength} characters.");

            _failed_login_attempts = 0;
            _last_failed_login_at = null;
            _locked_until = null;
            _last_login_at = updateTime;
            _last_login_ip = loginIp;
            _last_login_user_agent = loginUserAgent;
            _updated_at = updateTime;
        }

        public void RegisterFailedLogin(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _failed_login_attempts++;
            _last_failed_login_at = updateTime;
            _updated_at = updateTime;
        }

        public void LockUntil(DateTime lockedUntil, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (lockedUntil <= updateTime)
                throw new ArgumentOutOfRangeException(nameof(lockedUntil), "\"locked until\" must be after update time.");
            _locked_until = lockedUntil;
            _updated_at = updateTime;
        }

        public void Unlock(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_locked_until is null)
                return;
            _locked_until = null;
            _updated_at = updateTime;
        }

        public void RequireMfa(DateTime updateTime) { ValidateUtcNow(updateTime); if (_mfa_required) return; _mfa_required = true; _updated_at = updateTime; }
        public void UnrequireMfa(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_mfa_required) return; _mfa_required = false; _updated_at = updateTime; }
        public void RequirePasswordReset(DateTime updateTime) { ValidateUtcNow(updateTime); if (_password_reset_required) return; _password_reset_required = true; _updated_at = updateTime; }
        public void UnrequirePasswordReset(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_password_reset_required) return; _password_reset_required = false; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;

        private static string? NormalizeNullableText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            return value.Trim();
        }
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }

        public override bool Equals(object? obj) => obj is AccountSecurity accountSecurity && Equals(accountSecurity);
        public bool Equals(AccountSecurity? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;
            return _account_id == other._account_id && _account_guid == other._account_guid && _failed_login_attempts == other._failed_login_attempts && _last_failed_login_at == other._last_failed_login_at && _locked_until == other._locked_until && _last_login_at == other._last_login_at && _last_login_ip == other._last_login_ip && _last_login_user_agent == other._last_login_user_agent && _mfa_required == other._mfa_required && _password_reset_required == other._password_reset_required && _updated_at == other._updated_at && SequenceEqual(_row_version, other._row_version);
        }
        public static bool Equals(AccountSecurity? left, AccountSecurity? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is AccountSecurity accountSecurity && ComparisonKeyEquals(accountSecurity);
        public bool ComparisonKeyEquals(AccountSecurity? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _account_guid == other._account_guid; }
        public static bool ComparisonKeyEquals(AccountSecurity? left, AccountSecurity? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._account_guid == right._account_guid; }
        public static bool operator ==(AccountSecurity? left, AccountSecurity? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(AccountSecurity? left, AccountSecurity? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_account_id); hash.Add(_account_guid); hash.Add(_failed_login_attempts); hash.Add(_last_failed_login_at); hash.Add(_locked_until); hash.Add(_last_login_at); hash.Add(_last_login_ip); hash.Add(_last_login_user_agent); hash.Add(_mfa_required); hash.Add(_password_reset_required); hash.Add(_updated_at); hash.AddBytes(_row_version); return hash.ToHashCode(); }
        public static int GetHashCode(AccountSecurity obj) { if (obj is null) return 0; var hash = new HashCode(); hash.Add(obj._account_id); hash.Add(obj._account_guid); hash.Add(obj._failed_login_attempts); hash.Add(obj._last_failed_login_at); hash.Add(obj._locked_until); hash.Add(obj._last_login_at); hash.Add(obj._last_login_ip); hash.Add(obj._last_login_user_agent); hash.Add(obj._mfa_required); hash.Add(obj._password_reset_required); hash.Add(obj._updated_at); hash.AddBytes(obj._row_version); return hash.ToHashCode(); }
        public int GetHashCodeComparisonKey() => _account_guid.GetHashCode();
        public static int ComparisonKeyGetHashCode(AccountSecurity obj) => obj._account_guid.GetHashCode();
        public static bool SequenceEqual(byte[]? x, byte[]? y) { if (ReferenceEquals(x, y)) return true; if (x is null || y is null) return false; return x.AsSpan().SequenceEqual(y); }
        public static readonly IEqualityComparer<AccountSecurity> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountSecurity> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<AccountSecurity> { public bool Equals(AccountSecurity? left, AccountSecurity? right) => AccountSecurity.Equals(left, right); public int GetHashCode(AccountSecurity obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountSecurity> { public bool Equals(AccountSecurity? left, AccountSecurity? right) => AccountSecurity.ComparisonKeyEquals(left, right); public int GetHashCode(AccountSecurity obj) => obj._account_guid.GetHashCode(); }
    }

    #endregion


}
