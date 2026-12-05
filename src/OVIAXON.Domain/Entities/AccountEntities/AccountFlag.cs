using System.Text.Json.Serialization;

namespace OVIAXON.Domain.Entities
{
    // THIS IS DONE
    #region ================================ ACCOUNT FLAG =====================================

    public sealed record AccountFlagIdentityKey
    {

        // =============================== ACCOUNT FLAG IDENTITY KEY FIELDS ===============================
        private long _flag_code;


        // =============================== PROPERTIES ===============================
        public long FlagCode { get => _flag_code; private set => _flag_code = value; }



        // =============================== CONSTRUCTOR ===============================
        public AccountFlagIdentityKey(long flagCode)
        {
            _flag_code = flagCode;
        }



        // ====================================== INHERITENCE =========================================
        // ====================================== IEQUATABLE / IEQUALITY COMPARER =========================================

        public bool Equals(AccountFlagIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _flag_code == other._flag_code;
        }

        public static bool Equals(AccountFlagIdentityKey? left, AccountFlagIdentityKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._flag_code == right._flag_code;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_flag_code);
        }

        public static int GetHashCode(AccountFlagIdentityKey obj)
        {
            return obj is null ? 0 : HashCode.Combine(obj._flag_code);
        }

    }

    public sealed record AccountFlagComparisonKey
    {

        // =============================== ACCOUNT FLAG COMPARISON KEY FIELDS ===============================
        private string _flag_name;



        // =============================== PROPERTIES ===============================
        public string FlagName { get => _flag_name; private set => _flag_name = value; }



        // =============================== ACCOUNT FLAG COMPARISON CONSTRUCTORS ===============================
        public AccountFlagComparisonKey(string flagName)
        {
            _flag_name = flagName;
        }



        // ====================================== INHERITENCE =========================================
        // ====================================== IEQUATABLE / IEQUALITY COMPARER =========================================
        public bool Equals(AccountFlagComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return string.Equals(_flag_name, other._flag_name, StringComparison.OrdinalIgnoreCase);
        }

        public static bool Equals(AccountFlagComparisonKey? left, AccountFlagComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return string.Equals(left._flag_name, right._flag_name, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return string.GetHashCode(_flag_name ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

        public static int GetHashCode(AccountFlagComparisonKey obj)
        {
            return obj is null ? 0 : string.GetHashCode(obj._flag_name ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }


    }

    public sealed record AccountFlagSnapshot
    {


        // =============================== ACCOUNT FLAG SNAPSHOT FIELDS ===============================
        private long _flag_code;
        private string _flag_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;



        // =============================== PROPERTIES ===============================

        public long FlagCode { get => _flag_code; private set => _flag_code = value; }
        public string FlagName { get => _flag_name; private set => _flag_name = value; }
        public string Description { get => _description; private set => _description = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }


        // =============================== CONSTRUCTOR ===============================
        public AccountFlagSnapshot(
            long flagCode,
            string flagName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            _flag_code = flagCode;
            _flag_name = flagName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountFlagSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _flag_code == other._flag_code
                && string.Equals(_flag_name, other._flag_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_description, other._description, StringComparison.OrdinalIgnoreCase)
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _updated_by_account_id == other._updated_by_account_id;
        }

        public static bool Equals(AccountFlagSnapshot? left, AccountFlagSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._flag_code == right._flag_code
                && string.Equals(left._flag_name, right._flag_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._description, right._description, StringComparison.OrdinalIgnoreCase)
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._updated_by_account_id == right._updated_by_account_id;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_flag_code);
            hash.Add(_flag_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(_description, StringComparer.OrdinalIgnoreCase);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_updated_by_account_id);
            return hash.ToHashCode();
        }

        public static int GetHashCode(AccountFlagSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._flag_code);
            hash.Add(obj._flag_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._description, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._updated_by_account_id);
            return hash.ToHashCode();
        }

    }

    public class AccountFlag : IEquatable<AccountFlag>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxFlagNameLength = 255;
        private const int MaxDescriptionLength = 512;


        // =============================== ACCOUNT FLAG FIELDS ===============================
        private long _flag_code;
        private string _flag_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;



        // =================================== SPECIAL FIELDS =========================================

        private struct FlagCodes
        {
            public long _previous_FlagCode;
            public long _new_FlagCode;
        }

        private FlagCodes _FlagCodes;



        // =============================== PROPERTIES ===============================

        public long FlagCode { get => _flag_code; private set => _flag_code = value; }

        public string FlagName { get => _flag_name; private set => _flag_name = value; }

        public string Description { get => _description; private set => _description = value; }

        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }

        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }

        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }



        public long PreviousFlagCode { get => _FlagCodes._previous_FlagCode; private set => _FlagCodes._previous_FlagCode = value; }

        public long NewFlagCode { get => _FlagCodes._new_FlagCode; private set => _FlagCodes._new_FlagCode = value; }



        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public AccountFlag(AccountFlag other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountFlag\" cannot be null.");

            _flag_code = other._flag_code;
            _flag_name = other._flag_name;
            _description = other._description;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _updated_by_account_id = other._updated_by_account_id;
            CopyFlagCodes(other._FlagCodes);
        }



        // =========== DE/HYDRATION CONSTRUCTOR =================
        private AccountFlag(
            long flagCode,
            string flagName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            
            _flag_code = flagCode;
            _flag_name = flagName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }




        // =========== CREATION FACTORY CONSTRUCTOR =================
        private AccountFlag(
            long flagCode,
            string flagName,
            string description,
            DateTime createdAt,
            DateTime updatedAt)
        {
            _flag_code = flagCode;
            _flag_name = flagName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
        }



        // =============================== FROM DATABASE FACTORY ===============================
        public static AccountFlag ReconstituteFromDB(
            long flagCode,
            string flagName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {

            ValidateFlagCode(flagCode);
            ValidateFlagName(flagName);
            ValidateDescription(description);
            ValidateTimestamps(createdAt, updatedAt);
            ValidateUpdatedByAccountId(updatedByAccountId);

            return new AccountFlag(
                flagCode,
                TrimText(flagName),
                TrimText(description),
                createdAt,
                updatedAt,
                updatedByAccountId);
        }




        // =============================== CREATION FACTORY ===============================
        public static AccountFlag Create(
            long flagCode,
            string flagName,
            string description,
            DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateFlagCode(flagCode);
            ValidateFlagName(flagName);
            ValidateDescription(description);

            return new AccountFlag(
                flagCode,
                TrimText(flagName)!,
                TrimText(description)!,
                updateTime,
                updateTime);
        }


        

        // =============================== SNAPSHOT ===============================
        public AccountFlagSnapshot ToSnapshot()
            => new AccountFlagSnapshot(_flag_code, _flag_name, _description, _created_at, _updated_at, _updated_by_account_id);


        // =============================== COMPARISON KEY ===============================
        public AccountFlagComparisonKey ToComparisonKey()
            => new AccountFlagComparisonKey(_flag_name);


        // =============================== IDENTITY KEY ===============================
        public AccountFlagIdentityKey ToIdentityKey()
            => new AccountFlagIdentityKey(_flag_code);



        // =============================== FLAG CODE MIGRATION SUPPORT ===============================

        public void GiveAlternativeFlagCode_DbImigrationCaseOnly(long flagCode)
        {
            ValidateFlagCode(flagCode);

            _FlagCodes._previous_FlagCode = _flag_code;
            _FlagCodes._new_FlagCode = flagCode;

        }

        public bool ApplyNewFlagCode()
        {
            if (_FlagCodes._new_FlagCode > 0)
            {
                _flag_code = _FlagCodes._new_FlagCode;
                return true;
            }

            return false;
        }

        public bool ReturnOldFlagCode()
        {
            if (_FlagCodes._previous_FlagCode > 0)
            {
                _flag_code = _FlagCodes._previous_FlagCode;
                return true;
            }

            return false;
        }



        // =============================== ACCOUNT TYPE BUSINESS ===============================

        // ============ FLAG NAME BUSSINES ============
        public void ChangeFlagName(string flagName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateFlagName(flagName);

            var normalized = TrimText(flagName)!;
            if (string.Equals(_flag_name, normalized, StringComparison.Ordinal))
                return;

            _flag_name = normalized;
            _updated_at = updateTime;
        }


        // ============ DESCRIPTION BUSSINES ============
        public void ChangeDescription(string description, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateDescription(description);

            var normalized = TrimText(description)!;
            if (string.Equals(_description, normalized, StringComparison.Ordinal))
                return;

            _description = normalized;
            _updated_at = updateTime;
        }


        // ============ UPDATED_BY_ACCOUNT_ID BUSSINES ============

        public void SetUpdatedByAccountId(long? accountId, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateUpdatedByAccountId(accountId);

            if (_updated_by_account_id == accountId)
                return;

            _updated_by_account_id = accountId;
            _updated_at = updateTime;
        }


        // ============ UPDATED AT BUSSINES ============
        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }





        // =============================== HELPERS ===============================

        // ================ VALIDATIONS ================
        private static void ValidateFlagCode(long flagCode)
        {
            if (flagCode < 1)
                throw new ArgumentOutOfRangeException(nameof(flagCode), "\"flagCode\" must be positive.");
        }

        private static void ValidateFlagName(string flagName)
        {
            if (string.IsNullOrWhiteSpace(flagName))
                throw new ArgumentException("\"flagName\" cannot be null or empty.", nameof(flagName));

            if (flagName.Trim().Length > MaxFlagNameLength)
                throw new ArgumentException($"\"flagName\" length must be at most {MaxFlagNameLength}.", nameof(flagName));
        }

        private static void ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("\"description\" cannot be null or empty.", nameof(description));

            if (description.Trim().Length > MaxDescriptionLength)
                throw new ArgumentException($"\"description\" length must be at most {MaxDescriptionLength}.", nameof(description));
        }

        private static void ValidateUpdatedByAccountId(long? accountId)
        {
            if (accountId is not null && accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"updatedByAccountId\" must be positive when specified.");
        }

        private static void ValidateTimestamps(DateTime createdAt, DateTime updatedAt)
        {
            var now = DateTime.UtcNow;
            if (createdAt > now)
                throw new ArgumentOutOfRangeException(nameof(createdAt));
            if (updatedAt > now)
                throw new ArgumentOutOfRangeException(nameof(updatedAt));
            if (updatedAt < createdAt)
                throw new ArgumentException("\"updatedAt\" cannot be earlier than \"createdAt\".", nameof(updatedAt));
        }

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }

        private void CopyFlagCodes(FlagCodes flagCodes)
        {

            if (flagCodes._previous_FlagCode != _FlagCodes._previous_FlagCode)
                _FlagCodes._previous_FlagCode = flagCodes._previous_FlagCode;
            if (flagCodes._new_FlagCode != _FlagCodes._new_FlagCode)
                _FlagCodes._new_FlagCode = flagCodes._new_FlagCode;
            
        }


        // =================== TRIMMING | NORMALIZATION 
        private static string TrimText(string text)
            => text.Trim();

        private static string NormalizeText(string text)
        {
            return text.ToLowerInvariant();
        }

        private static string? TrimNullableText(string? text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private static string? NormalizeNullableText(string? text)
            => string.IsNullOrWhiteSpace(text) ? null : text.ToLowerInvariant();


        // =============================== INHERITENCE =========================================

        // FULL EQUALITY (ALL FIELDS)
        public override bool Equals(object? obj)
            => obj is AccountFlag other && Equals(other);

        public bool Equals(AccountFlag? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }



        // COMPARISON KEY EQUALITY
        public bool ComparisonKeyEquals(object? obj)
            => obj is AccountFlag other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(AccountFlag? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }



        // IDENTITY EQUALITY
        public bool IdentityKeyEquals(object? obj)
            => obj is AccountFlag other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(AccountFlag? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }



        // ================================= OPERATORS
        public static bool operator ==(AccountFlag? left, AccountFlag? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(AccountFlag? left, AccountFlag? right) => !(left == right);


        // ================================= HASH CODE 
        public override int GetHashCode() => ToSnapshot().GetHashCode();
        public int GetHashCodeComparisonKey() => ToComparisonKey().GetHashCode();
        public int GetHashCodeIdentityKey() => ToIdentityKey().GetHashCode();



        // ================================ COMPARERS 
        public static readonly IEqualityComparer<AccountFlag> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountFlag> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<AccountFlag> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // ================================= COMPARER CLASSES ======================================================
        private sealed class FullEqualityComparer : IEqualityComparer<AccountFlag>
        {
            public bool Equals(AccountFlag? left, AccountFlag? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(AccountFlag obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();

        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountFlag>
        {
            public bool Equals(AccountFlag? left, AccountFlag? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(AccountFlag obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();

        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<AccountFlag>
        {
            public bool Equals(AccountFlag? left, AccountFlag? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(AccountFlag obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();

        }

    }

    #endregion

}
