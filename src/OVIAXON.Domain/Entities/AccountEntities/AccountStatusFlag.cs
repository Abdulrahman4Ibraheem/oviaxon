namespace OVIAXON.Domain.Entities
{

    #region ================================== ACCOUNT STATUS FLAG =====================================

    public sealed record AccountStatusFlagIdentityKey
    {

        // =============================== ACCOUNT STATUS FLAG IDENTITY KEY FIELDS ===============================
        private Guid _GUID;


        // =============================== PROPERTIES ===============================
        public Guid GUID { get => _GUID; private set => _GUID = value; }



        // =============================== ACCOUNT STATUS FLAG IDENTITY KEY CONSTRUCTORS ===============================

        public AccountStatusFlagIdentityKey(Guid GUID)
        {
            _GUID = GUID;
        }


        // ====================================== INHERITENCE =========================================
        // ====================================== IEQUATABLE / IEQUALITY COMPARER =========================================

        public bool Equals(AccountStatusFlagIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _GUID == other._GUID;
        }

        public static bool Equals(AccountStatusFlagIdentityKey? left, AccountStatusFlagIdentityKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._GUID == right._GUID;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_GUID);
        }

        public static int GetHashCode(AccountStatusFlagIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._GUID);

        }



    }


    public sealed record AccountStatusFlagComparisonKey
    {

        // =============================== ACCOUNT STATUS FLAG COMPARISON KEY FIELDS ===============================
        private Guid _account_guid;
        private long _flag_code;


        // =============================== PROPERTIES ===============================
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long FlagCode { get => _flag_code; private set => _flag_code = value; }


        // =============================== ACCOUNT STATUS FLAG COMPARISON KEY CONSTRUCTORS ===============================
        public AccountStatusFlagComparisonKey(Guid accountGuid, long flagCode)
        {
            _account_guid = accountGuid;
            _flag_code = flagCode;
        }


        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountStatusFlagComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _account_guid == other._account_guid
                && _flag_code == other._flag_code;
        }

        public static bool Equals(AccountStatusFlagComparisonKey? left, AccountStatusFlagComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._account_guid == right._account_guid
                && left._flag_code == right._flag_code;
        }

        public override int GetHashCode()
            => HashCode.Combine(_account_guid, _flag_code);

        public static int GetHashCode(AccountStatusFlagComparisonKey obj)
            => obj is null ? 0 : HashCode.Combine(obj._account_guid, obj._flag_code);

    }


    public sealed record AccountStatusFlagSnapshot
    {

        // =============================== ACCOUNT STATUS FLAG SNAPSHOT FIELDS ===============================
        private long _ID;
        private Guid _GUID;
        private long _account_id;
        private Guid _account_guid;
        private long _flag_code;
        private DateTime _created_at;


        // =============================== PROPERTIES ===============================
        public long ID { get => _ID; private set => _ID = value; }

        public Guid GUID { get => _GUID; private set => _GUID = value; }

        public long AccountId { get => _account_id; private set => _account_id = value; }

        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }

        public long FlagCode { get => _flag_code; private set => _flag_code = value; }

        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }


        // =============================== ACCOUNT STATUS FLAG SNAPSHOT CONSTRUCTORS ===============================
        public AccountStatusFlagSnapshot(long id, Guid guid, long accountId, Guid accountGuid, long flagCode, DateTime createdAt)
        {
            _ID = id;
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _flag_code = flagCode;
            _created_at = createdAt;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountStatusFlagSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _ID == other._ID
                && _GUID == other._GUID
                && _account_id == other._account_id
                && _account_guid == other._account_guid
                && _flag_code == other._flag_code
                && _created_at == other._created_at;
        }

        public static bool Equals(AccountStatusFlagSnapshot? left, AccountStatusFlagSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._ID == right._ID
                && left._GUID == right._GUID
                && left._account_id == right._account_id
                && left._account_guid == right._account_guid
                && left._flag_code == right._flag_code
                && left._created_at == right._created_at;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_ID);
            hash.Add(_GUID);
            hash.Add(_account_id);
            hash.Add(_account_guid);
            hash.Add(_flag_code);
            hash.Add(_created_at);
            return hash.ToHashCode();
        }

        public static int GetHashCode(AccountStatusFlagSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._ID);
            hash.Add(obj._GUID);
            hash.Add(obj._account_id);
            hash.Add(obj._account_guid);
            hash.Add(obj._flag_code);
            hash.Add(obj._created_at);
            return hash.ToHashCode();
        }

    }


    public class AccountStatusFlag : IEquatable<AccountStatusFlag>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxLookupSafety = 1;


        // =============================== ACCOUNT STATUS FLAG FIELDS ===============================
        private long _ID;
        private Guid _GUID;
        private long _account_id;
        private Guid _account_guid;
        private long _flag_code;
        private DateTime _created_at;

        // =============================== SPECIAL FIELDS ===============================
        private struct IDs
        {
            public long _previous_ID;
            public long _new_ID;
        }

        private struct GUIDs
        {
            public Guid _previous_GUID;
            public Guid _new_GUID;
        }

        private IDs _IDs;
        private GUIDs _GUIDs;


        // =============================== PROPERTIES ===============================
        public long ID { get => _ID; private set => _ID = value; }

        public Guid GUID { get => _GUID; private set => _GUID = value; }

        public long AccountId { get => _account_id; private set => _account_id = value; }

        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }

        public long FlagCode { get => _flag_code; private set => _flag_code = value; }

        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }




        public long PreviousID { get => _IDs._previous_ID; private set => _IDs._previous_ID = value; }

        public long NewID { get => _IDs._new_ID; private set => _IDs._new_ID = value; }

        public Guid PreviousGUID { get => _GUIDs._previous_GUID; private set => _GUIDs._previous_GUID = value; }

        public Guid NewGUID { get => _GUIDs._new_GUID; private set => _GUIDs._new_GUID = value; }



        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================

        public AccountStatusFlag(AccountStatusFlag other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountStatusFlag\" cannot be null.");

            _ID = other._ID;
            _GUID = other._GUID;
            _account_id = other._account_id;
            _account_guid = other._account_guid;
            _flag_code = other._flag_code;
            _created_at = other._created_at;
            CopyIDs(other._IDs);
            CopyGUIDs(other._GUIDs);
        }



        // =========== DE/HYDRATION CONSTRUCTOR =================
        private AccountStatusFlag(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long flagCode,
            DateTime createdAt)
        {
            ValidateId(id);
            ValidateGuid(guid);
            ValidateAccountId(accountId);
            ValidateAccountGuid(accountGuid);
            ValidateFlagCode(flagCode);
            ValidateCreatedAt(createdAt);

            _ID = id;
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _flag_code = flagCode;
            _created_at = createdAt;
        }



        // =========== CREATION FACTORY CONSTRUCTOR =================
        private AccountStatusFlag(
            Guid guid,
            long accountId,
            Guid accountGuid,
            long flagCode,
            DateTime createdAt)
        {
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _flag_code = flagCode;
            _created_at = createdAt;
        }




        // =============================== CREATION FACTORY ===============================
        public static AccountStatusFlag Create(
            long accountId,
            Guid accountGuid,
            long flagCode,
            DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateAccountId(accountId);
            ValidateAccountGuid(accountGuid);
            ValidateFlagCode(flagCode);

            return new AccountStatusFlag(
                Guid.NewGuid(),
                accountId,
                accountGuid,
                flagCode,
                updateTime);
        }




        // =============================== FROM DATABASE FACTORY ===============================

        public static AccountStatusFlag ReconstituteFromDB(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long flagCode,
            DateTime createdAt)
        {
            return new AccountStatusFlag(id, guid, accountId, accountGuid, flagCode, createdAt);
        }




        // =============================== SNAPSHOT ===============================
        public AccountStatusFlagSnapshot ToSnapshot()
            => new AccountStatusFlagSnapshot(_ID, _GUID, _account_id, _account_guid, _flag_code, _created_at);



        // =============================== COMPARISON KEY ===============================
        public AccountStatusFlagComparisonKey ToComparisonKey()
            => new AccountStatusFlagComparisonKey(_account_guid, _flag_code);



        // =============================== IDENTITY KEY ===============================
        public AccountStatusFlagIdentityKey ToIdentityKey()
            => new AccountStatusFlagIdentityKey(_GUID);




        // =============================== ID | GUID MIGRATION SUPPORT ===============================

        // IDs

        public void GiveAlternativeID_DbMigrationCaseOnly(long id)
        {
            ValidateAccountId(id);

            _IDs._previous_ID = _ID;
            _IDs._new_ID = id;
        }

        public bool ApplyNewID()
        {
            if (_IDs._new_ID > 0)
            {
                _ID = _IDs._new_ID;
                return true;
            }
            return false;
        }

        public bool ReturnOldID()
        {
            if (_IDs._previous_ID > 0)
            {
                _ID = _IDs._previous_ID;
                return true;
            }
            return false;
        }


        // GUIDs
        public void GiveAlternativeGUID_DbMigrationCaseOnly(Guid guid)
        {
            ValidateAccountGuid(guid);

            _GUIDs._previous_GUID = _GUID;
            _GUIDs._new_GUID = guid;
        }

        public bool ApplyNewGUID()
        {
            if (_GUIDs._new_GUID != Guid.Empty)
            {
                _GUID = _GUIDs._new_GUID;
                return true;
            }
            return false;
        }

        public bool ReturnOldGUID()
        {
            if (_GUIDs._previous_GUID != Guid.Empty)
            {
                _GUID = _GUIDs._previous_GUID;
                return true;
            }
            return false;
        }





        // ====================================== HELPERS =========================================


        // ================ VALIDATIONS ================

        private static void ValidateId(long id)
        {
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");
        }

        private static void ValidateGuid(Guid guid)
        {
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));
        }

        private static void ValidateAccountId(long accountId)
        {
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"accountId\" must be positive.");
        }

        private static void ValidateAccountGuid(Guid accountGuid)
        {
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"accountGuid\" cannot be empty.", nameof(accountGuid));
        }

        private static void ValidateFlagCode(long flagCode)
        {
            if (flagCode < 1)
                throw new ArgumentOutOfRangeException(nameof(flagCode), "\"flagCode\" must be positive.");
        }

        private static void ValidateCreatedAt(DateTime createdAt)
        {
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt));
        }

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }

        private void CopyIDs(IDs ids)
        {
            if (ids._previous_ID != _IDs._previous_ID)
                _IDs._previous_ID = ids._previous_ID;
            if (ids._new_ID != _IDs._new_ID)
                _IDs._new_ID = ids._new_ID;
        }

        private void CopyGUIDs(GUIDs guids)
        {
            if (guids._new_GUID != _GUIDs._new_GUID)
                _GUIDs._new_GUID = guids._new_GUID;

            if (guids._previous_GUID != _GUIDs._previous_GUID)
                _GUIDs._previous_GUID = guids._previous_GUID;
        }





        //=============================== INHERITENCE ==============================\\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>

        // FULL EQUALITY (ALL FIELDS)

        public override bool Equals(object? obj)
            => obj is AccountStatusFlag other && Equals(other);

        public bool Equals(AccountStatusFlag? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }


        // COMPARISON KEY EQUALITY
        public bool ComparisonKeyEquals(object? obj)
            => obj is AccountStatusFlag other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(AccountStatusFlag? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }


        // IDENTITY EQUALITY
        public bool IdentityKeyEquals(object? obj)
            => obj is AccountStatusFlag other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(AccountStatusFlag? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }



        // ================================= OPERATORS
        public static bool operator ==(AccountStatusFlag? left, AccountStatusFlag? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(AccountStatusFlag? left, AccountStatusFlag? right) => !(left == right);



        // ================================= HASH CODE
        public override int GetHashCode()
            => ToSnapshot().GetHashCode();

        public int GetHashCodeComparisonKey()
            => ToComparisonKey().GetHashCode();

        public int GetHashCodeIdentityKey()
            => ToIdentityKey().GetHashCode();



        // ================================ COMPARERS
        public static readonly IEqualityComparer<AccountStatusFlag> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountStatusFlag> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<AccountStatusFlag> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // ================================= COMPARER CLASSES ======================================================

        private sealed class FullEqualityComparer : IEqualityComparer<AccountStatusFlag>
        {
            public bool Equals(AccountStatusFlag? left, AccountStatusFlag? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(AccountStatusFlag obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountStatusFlag>
        {
            public bool Equals(AccountStatusFlag? left, AccountStatusFlag? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(AccountStatusFlag obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();
        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<AccountStatusFlag>
        {
            public bool Equals(AccountStatusFlag? left, AccountStatusFlag? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(AccountStatusFlag obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();
        }

    }

    #endregion

}
