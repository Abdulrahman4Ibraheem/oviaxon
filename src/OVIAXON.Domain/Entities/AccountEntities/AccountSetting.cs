namespace OVIAXON.Domain.Entities
{


    #region ================================== ACCOUNT SETTINGS =====================================

    public sealed record AccountSettingsComparisonKey(Guid AccountGuid);

    public sealed record AccountSettingsSnapshot(
        long AccountId,
        Guid AccountGuid,
        string? Locale,
        short? Timezone,
        string? UsageLocation,
        long ConsentStatus,
        bool MarketingOptIn,
        DateTime? DataProcessingConsentAt,
        DateTime? GdprDeletedAt,
        string? AccountRecoveryEmail,
        string? AccountRecoveryPhone,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        byte[] RowVersion
    );

    public class AccountSettings
    {
        private const int MaxLocaleLength = 50;
        private const int MaxUsageLocationLength = 2;
        private const int MaxRecoveryEmailLength = 320;
        private const int MaxRecoveryPhoneLength = 20;

        private long _account_id;
        private Guid _account_guid;
        private string? _locale;
        private short? _timezone;
        private string? _usage_location;
        private long _consent_status;
        private bool _marketing_opt_in;
        private DateTime? _data_processing_consent_at;
        private DateTime? _gdpr_deleted_at;
        private string? _account_recovery_email;
        private string? _account_recovery_phone;
        private DateTime _created_at;
        private DateTime _updated_at;
        private byte[] _row_version;

        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public string? Locale { get => _locale; private set => _locale = value; }
        public short? Timezone { get => _timezone; private set => _timezone = value; }
        public string? UsageLocation { get => _usage_location; private set => _usage_location = value; }
        public long ConsentStatus { get => _consent_status; private set => _consent_status = value; }
        public bool MarketingOptIn { get => _marketing_opt_in; private set => _marketing_opt_in = value; }
        public DateTime? DataProcessingConsentAt { get => _data_processing_consent_at; private set => _data_processing_consent_at = value; }
        public DateTime? GdprDeletedAt { get => _gdpr_deleted_at; private set => _gdpr_deleted_at = value; }
        public string? AccountRecoveryEmail { get => _account_recovery_email; private set => _account_recovery_email = value; }
        public string? AccountRecoveryPhone { get => _account_recovery_phone; private set => _account_recovery_phone = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public AccountSettings(AccountSettings other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountAggregation Settings\" cannot be null.");
            _account_id = other._account_id; _account_guid = other._account_guid; _locale = other._locale; _timezone = other._timezone; _usage_location = other._usage_location; _consent_status = other._consent_status; _marketing_opt_in = other._marketing_opt_in; _data_processing_consent_at = other._data_processing_consent_at; _gdpr_deleted_at = other._gdpr_deleted_at; _account_recovery_email = other._account_recovery_email; _account_recovery_phone = other._account_recovery_phone; _created_at = other._created_at; _updated_at = other._updated_at; _row_version = other._row_version;
        }

        private AccountSettings(long accountId, Guid accountGuid, string? locale, short? timezone, string? usageLocation, long consentStatus, bool marketingOptIn, DateTime? dataProcessingConsentAt, DateTime? gdprDeletedAt, string? accountRecoveryEmail, string? accountRecoveryPhone, DateTime createdAt, DateTime updatedAt, byte[] rowVersion)
        {
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (locale is not null && locale.Length > MaxLocaleLength)
                throw new InvalidOperationException($"Maximum \"locale\" Length is {MaxLocaleLength} characters.");
            if (usageLocation is not null && usageLocation.Length != 2)
                throw new ArgumentOutOfRangeException(nameof(usageLocation), "\"usage location\" must contain exactly 2 characters.");
            if (timezone is not null && timezone < 0)
                throw new ArgumentOutOfRangeException(nameof(timezone), "\"timezone\" must be non-negative.");
            if (consentStatus < 1)
                throw new ArgumentOutOfRangeException(nameof(consentStatus), "\"consent status\" must be positive.");
            if (accountRecoveryEmail is not null && accountRecoveryEmail.Length > MaxRecoveryEmailLength)
                throw new InvalidOperationException($"Maximum \"account recovery email\" Length is {MaxRecoveryEmailLength} characters.");
            if (accountRecoveryPhone is not null && accountRecoveryPhone.Length > MaxRecoveryPhoneLength)
                throw new InvalidOperationException($"Maximum \"account recovery phone\" Length is {MaxRecoveryPhoneLength} characters.");
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (dataProcessingConsentAt is not null && dataProcessingConsentAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(dataProcessingConsentAt), "\"data processing consent at\" cannot be in the future.");
            if (gdprDeletedAt is not null && gdprDeletedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(gdprDeletedAt), "\"gdpr deleted at\" cannot be in the future.");
            if (rowVersion is null)
                throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");

            _account_id = accountId;
            _account_guid = accountGuid;
            _locale = NormalizeNullableText(locale);
            _timezone = timezone;
            _usage_location = NormalizeUsageLocation(usageLocation);
            _consent_status = consentStatus;
            _marketing_opt_in = marketingOptIn;
            _data_processing_consent_at = dataProcessingConsentAt;
            _gdpr_deleted_at = gdprDeletedAt;
            _account_recovery_email = NormalizeNullableText(accountRecoveryEmail);
            _account_recovery_phone = NormalizeNullableText(accountRecoveryPhone);
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = rowVersion;
        }

        private AccountSettings(long accountId, Guid accountGuid, DateTime updateTime)
        {
            _account_id = accountId;
            _account_guid = accountGuid;
            _created_at = updateTime;
            _updated_at = updateTime;
        }

        public static AccountSettings Create(long accountId, Guid accountGuid, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            return new AccountSettings(accountId, accountGuid, updateTime);
        }

        public static AccountSettings ReconstituteFromDB(long accountId, Guid accountGuid, string? locale, short? timezone, string? usageLocation, long consentStatus, bool marketingOptIn, DateTime? dataProcessingConsentAt, DateTime? gdprDeletedAt, string? accountRecoveryEmail, string? accountRecoveryPhone, DateTime createdAt, DateTime updatedAt, byte[] rowVersion)
            => new AccountSettings(accountId, accountGuid, locale, timezone, usageLocation, consentStatus, marketingOptIn, dataProcessingConsentAt, gdprDeletedAt, accountRecoveryEmail, accountRecoveryPhone, createdAt, updatedAt, rowVersion);

        public AccountSettingsSnapshot ToSnapshot() => new AccountSettingsSnapshot(_account_id, _account_guid, _locale, _timezone, _usage_location, _consent_status, _marketing_opt_in, _data_processing_consent_at, _gdpr_deleted_at, _account_recovery_email, _account_recovery_phone, _created_at, _updated_at, _row_version);
        public AccountSettingsComparisonKey ToComparisonKey() => new AccountSettingsComparisonKey(_account_guid);

        public void ChangeLocale(string? locale, DateTime updateTime) { ValidateUtcNow(updateTime); locale = NormalizeNullableText(locale); if (locale is not null && locale.Length > MaxLocaleLength) throw new InvalidOperationException($"Maximum \"locale\" Length is {MaxLocaleLength} characters."); if (_locale == locale) return; _locale = locale; _updated_at = updateTime; }
        public void ChangeTimezone(short? timezone, DateTime updateTime) { ValidateUtcNow(updateTime); if (timezone is not null && timezone < 0) throw new ArgumentOutOfRangeException(nameof(timezone), "\"timezone\" must be non-negative."); if (_timezone == timezone) return; _timezone = timezone; _updated_at = updateTime; }
        public void ChangeUsageLocation(string? usageLocation, DateTime updateTime) { ValidateUtcNow(updateTime); usageLocation = NormalizeUsageLocation(usageLocation); if (usageLocation is not null && usageLocation.Length != 2) throw new ArgumentOutOfRangeException(nameof(usageLocation), "\"usage location\" must contain exactly 2 characters."); if (_usage_location == usageLocation) return; _usage_location = usageLocation; _updated_at = updateTime; }
        public void ChangeConsentStatus(long consentStatus, DateTime updateTime) { ValidateUtcNow(updateTime); if (consentStatus < 1) throw new ArgumentOutOfRangeException(nameof(consentStatus), "\"consent status\" must be positive."); if (_consent_status == consentStatus) return; _consent_status = consentStatus; _updated_at = updateTime; }
        public void ChangeMarketingOptIn(bool marketingOptIn, DateTime updateTime) { ValidateUtcNow(updateTime); if (_marketing_opt_in == marketingOptIn) return; _marketing_opt_in = marketingOptIn; _updated_at = updateTime; }
        public void ChangeDataProcessingConsentAt(DateTime? dataProcessingConsentAt, DateTime updateTime) { ValidateUtcNow(updateTime); if (dataProcessingConsentAt is not null && dataProcessingConsentAt > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(dataProcessingConsentAt), "\"data processing consent at\" cannot be in the future."); if (_data_processing_consent_at == dataProcessingConsentAt) return; _data_processing_consent_at = dataProcessingConsentAt; _updated_at = updateTime; }
        public void ChangeGdprDeletedAt(DateTime? gdprDeletedAt, DateTime updateTime) { ValidateUtcNow(updateTime); if (gdprDeletedAt is not null && gdprDeletedAt > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(gdprDeletedAt), "\"gdpr deleted at\" cannot be in the future."); if (_gdpr_deleted_at == gdprDeletedAt) return; _gdpr_deleted_at = gdprDeletedAt; _updated_at = updateTime; }
        public void ChangeAccountRecoveryEmail(string? email, DateTime updateTime) { ValidateUtcNow(updateTime); email = NormalizeNullableText(email); if (email is not null && email.Length > MaxRecoveryEmailLength) throw new InvalidOperationException($"Maximum \"account recovery email\" Length is {MaxRecoveryEmailLength} characters."); if (_account_recovery_email == email) return; _account_recovery_email = email; _updated_at = updateTime; }
        public void ChangeAccountRecoveryPhone(string? phone, DateTime updateTime) { ValidateUtcNow(updateTime); phone = NormalizeNullableText(phone); if (phone is not null && phone.Length > MaxRecoveryPhoneLength) throw new InvalidOperationException($"Maximum \"account recovery phone\" Length is {MaxRecoveryPhoneLength} characters."); if (_account_recovery_phone == phone) return; _account_recovery_phone = phone; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;

        private static string? NormalizeNullableText(string? value) { if (string.IsNullOrWhiteSpace(value)) return null; return value.Trim(); }
        private static string? NormalizeUsageLocation(string? usageLocation) { usageLocation = NormalizeNullableText(usageLocation); return usageLocation is null ? null : usageLocation.ToUpperInvariant(); }
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is AccountSettings accountSettings && Equals(accountSettings);
        public bool Equals(AccountSettings? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _account_id == other._account_id && _account_guid == other._account_guid && _locale == other._locale && _timezone == other._timezone && _usage_location == other._usage_location && _consent_status == other._consent_status && _marketing_opt_in == other._marketing_opt_in && _data_processing_consent_at == other._data_processing_consent_at && _gdpr_deleted_at == other._gdpr_deleted_at && _account_recovery_email == other._account_recovery_email && _account_recovery_phone == other._account_recovery_phone && _created_at == other._created_at && _updated_at == other._updated_at && SequenceEqual(_row_version, other._row_version); }
        public static bool Equals(AccountSettings? left, AccountSettings? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is AccountSettings accountSettings && ComparisonKeyEquals(accountSettings);
        public bool ComparisonKeyEquals(AccountSettings? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _account_guid == other._account_guid; }
        public static bool ComparisonKeyEquals(AccountSettings? left, AccountSettings? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._account_guid == right._account_guid; }
        public static bool operator ==(AccountSettings? left, AccountSettings? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(AccountSettings? left, AccountSettings? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_account_id); hash.Add(_account_guid); hash.Add(_locale); hash.Add(_timezone); hash.Add(_usage_location); hash.Add(_consent_status); hash.Add(_marketing_opt_in); hash.Add(_data_processing_consent_at); hash.Add(_gdpr_deleted_at); hash.Add(_account_recovery_email); hash.Add(_account_recovery_phone); hash.Add(_created_at); hash.Add(_updated_at); hash.AddBytes(_row_version); return hash.ToHashCode(); }
        public static int GetHashCode(AccountSettings obj) { if (obj is null) return 0; var hash = new HashCode(); hash.Add(obj._account_id); hash.Add(obj._account_guid); hash.Add(obj._locale); hash.Add(obj._timezone); hash.Add(obj._usage_location); hash.Add(obj._consent_status); hash.Add(obj._marketing_opt_in); hash.Add(obj._data_processing_consent_at); hash.Add(obj._gdpr_deleted_at); hash.Add(obj._account_recovery_email); hash.Add(obj._account_recovery_phone); hash.Add(obj._created_at); hash.Add(obj._updated_at); hash.AddBytes(obj._row_version); return hash.ToHashCode(); }
        public int GetHashCodeComparisonKey() => _account_guid.GetHashCode();
        public static int ComparisonKeyGetHashCode(AccountSettings obj) => obj._account_guid.GetHashCode();
        public static bool SequenceEqual(byte[]? x, byte[]? y) { if (ReferenceEquals(x, y)) return true; if (x is null || y is null) return false; return x.AsSpan().SequenceEqual(y); }
        public static readonly IEqualityComparer<AccountSettings> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountSettings> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<AccountSettings> { public bool Equals(AccountSettings? left, AccountSettings? right) => AccountSettings.Equals(left, right); public int GetHashCode(AccountSettings obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountSettings> { public bool Equals(AccountSettings? left, AccountSettings? right) => AccountSettings.ComparisonKeyEquals(left, right); public int GetHashCode(AccountSettings obj) => obj._account_guid.GetHashCode(); }
    }

    #endregion



}
