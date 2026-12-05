using System.Text.Json.Serialization;

namespace OVIAXON.Domain.Entities
{
    // THIS IS DONE 
    public sealed record AccountEntityIdentityKey
    {

        // =============================== ACCOUNTENTITY IDENTITY KEY FIELDS ===============================
        private Guid _account_guid;


        // =============================== PROPERTIES ===============================
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }



        // =============================== CONSTRUCTOR ===============================
        public AccountEntityIdentityKey(Guid accountGuid)
        {
            _account_guid = accountGuid;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountEntityIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _account_guid == other._account_guid;
        }

        public static bool Equals(AccountEntityIdentityKey? left, AccountEntityIdentityKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._account_guid == right._account_guid;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_account_guid);
        }

        public static int GetHashCode(AccountEntityIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._account_guid);
        }
    }

    public sealed record AccountEntityComparisonKey
    {

        // =============================== ACCOUNTENTITY COMPARISON KEY FIELDS ===============================
        private Guid _account_guid;
        private long _entity_code;
        private long _entity_type;


        // =============================== PROPERTIES ===============================
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long EntityCode { get => _entity_code; private set => _entity_code = value; }
        public long EntityType { get => _entity_type; private set => _entity_type = value; }



        // =============================== CONSTRUCTOR ===============================
        public AccountEntityComparisonKey(Guid accountGuid, long entityCode, long entityType)
        {
            _account_guid = accountGuid;
            _entity_code = entityCode;
            _entity_type = entityType;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountEntityComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _account_guid == other._account_guid
                && _entity_code == other._entity_code
                && _entity_type == other._entity_type;
        }

        public static bool Equals(AccountEntityComparisonKey? left, AccountEntityComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._account_guid == right._account_guid
                && left._entity_code == right._entity_code
                && left._entity_type == right._entity_type;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_account_guid, _entity_code, _entity_type);
        }

        public static int GetHashCode(AccountEntityComparisonKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._account_guid, obj._entity_code, obj._entity_type);
        }

    }

    public sealed record AccountEntitySnapshot
    {

        // =============================== ACCOUNT ENTITY SNAPSHOT FIELDS ===============================
        private long _account_id;
        private Guid _account_guid;
        private long _entity_code;
        private long _entity_type;
        private bool _is_active;
        private DateTime? _valid_till;
        private DateTime _created_at;
        private DateTime _updated_at;
        private byte[] _row_version;



        // =============================== PROPERTIES ===============================
        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long EntityCode { get => _entity_code; private set => _entity_code = value; }
        public long EntityType { get => _entity_type; private set => _entity_type = value; }
        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public DateTime? ValidTill { get => _valid_till; private set => _valid_till = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }




        // =============================== CONSTRUCTOR ===============================
        public AccountEntitySnapshot(
            long accountId,
            Guid accountGuid,
            long entityCode,
            long entityType,
            bool isActive,
            DateTime? validTill,
            DateTime createdAt,
            DateTime updatedAt,
            byte[] rowVersion)
        {
            _account_id = accountId;
            _account_guid = accountGuid;
            _entity_code = entityCode;
            _entity_type = entityType;
            _is_active = isActive;
            _valid_till = validTill;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = rowVersion?.ToArray() ?? [];
        }




        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountEntitySnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _account_id == other._account_id
                && _account_guid == other._account_guid
                && _entity_code == other._entity_code
                && _entity_type == other._entity_type
                && _is_active == other._is_active
                && _valid_till == other._valid_till
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && SequenceEqual(_row_version, other._row_version);
        }

        public static bool Equals(AccountEntitySnapshot? left, AccountEntitySnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._account_id == right._account_id
                && left._account_guid == right._account_guid
                && left._entity_code == right._entity_code
                && left._entity_type == right._entity_type
                && left._is_active == right._is_active
                && left._valid_till == right._valid_till
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && SequenceEqual(left._row_version, right._row_version);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_account_id);
            hash.Add(_account_guid);
            hash.Add(_entity_code);
            hash.Add(_entity_type);
            hash.Add(_is_active);
            hash.Add(_valid_till);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.AddBytes(_row_version);
            return hash.ToHashCode();
        }

        public static int GetHashCode(AccountEntitySnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._account_id);
            hash.Add(obj._account_guid);
            hash.Add(obj._entity_code);
            hash.Add(obj._entity_type);
            hash.Add(obj._is_active);
            hash.Add(obj._valid_till);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.AddBytes(obj._row_version);
            return hash.ToHashCode();
        }

        private static bool SequenceEqual(byte[]? left, byte[]? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.AsSpan().SequenceEqual(right);
        }
    }

    public class AccountEntity : IEquatable<AccountEntity>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxValidTillSafety = 1;


        // =============================== ACCOUNTENTITY FIELDS ===============================
        private long _account_id;
        private Guid _account_guid;
        private long _entity_code;
        private long _entity_type;
        private bool _is_active;
        private DateTime? _valid_till;
        private DateTime _created_at;
        private DateTime _updated_at;
        private byte[] _row_version;



        // =================================== SPECIAL FIELDS =========================================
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
        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long EntityCode { get => _entity_code; private set => _entity_code = value; }
        public long EntityType { get => _entity_type; private set => _entity_type = value; }
        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public DateTime? ValidTill { get => _valid_till; private set => _valid_till = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }



        public long PreviousID { get => _IDs._previous_ID; private set => _IDs._previous_ID = value; }
        public long NewID { get => _IDs._new_ID; private set => _IDs._new_ID = value; }
        public Guid PreviousGUID { get => _GUIDs._previous_GUID; private set => _GUIDs._previous_GUID = value; }
        public Guid NewGUID { get => _GUIDs._new_GUID; private set => _GUIDs._new_GUID = value; }





        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public AccountEntity(AccountEntity other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountEntity\" cannot be null.");

            _account_id = other._account_id;
            _account_guid = other._account_guid;
            _entity_code = other._entity_code;
            _entity_type = other._entity_type;
            _is_active = other._is_active;
            _valid_till = other._valid_till;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _row_version = [.. other._row_version ?? []];
            CopyIDs(other._IDs);
            CopyGUIDs(other._GUIDs);

        }




        // =========== DE/HYDRATION CONSTRUCTOR =================
        private AccountEntity(
            long accountId,
            Guid accountGuid,
            long entityCode,
            long entityType,
            bool isActive,
            DateTime? validTill,
            DateTime createdAt,
            DateTime updatedAt,
            byte[] rowVersion)
        {

            _account_id = accountId;
            _account_guid = accountGuid;
            _entity_code = entityCode;
            _entity_type = entityType;
            _is_active = isActive;
            _valid_till = validTill;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = [.. rowVersion ?? []];

        }



        // =========== CREATION FACTORY CONSTRUCTOR =================
        private AccountEntity(
            Guid accountGuid,
            long entityCode,
            long entityType,
            bool isActive,
            DateTime? validTill,
            DateTime createdAt,
            DateTime updatedAt)
        {

            _account_guid = accountGuid;
            _entity_code = entityCode;
            _entity_type = entityType;
            _is_active = isActive;
            _valid_till = validTill;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = [];
        }




        // =============================== FROM DATABASE FACTORY ===============================
        public static AccountEntity ReconstituteFromDB(
            long accountId,
            Guid accountGuid,
            long entityCode,
            long entityType,
            bool isActive,
            DateTime? validTill,
            DateTime createdAt,
            DateTime updatedAt,
            byte[] rowVersion)
        {

            ValidateAccountId(accountId);
            ValidateAccountGuid(accountGuid);
            ValidateEntityCode(entityCode);
            ValidateEntityType(entityType);
            ValidateValidTill(validTill, createdAt);
            ValidateTimestamps(createdAt, updatedAt);
            ValidateRowVersion(rowVersion);

            return new AccountEntity(
                accountId,
                accountGuid,
                entityCode,
                entityType,
                isActive,
                validTill,
                createdAt,
                updatedAt,
                rowVersion);
        }




        // =============================== CREATION FACTORY ===============================
        public static AccountEntity Create(
            long entityCode,
            long entityType,
            DateTime? validTill,
            DateTime updateTime)
        {

            ValidateUtcNow(updateTime);
            ValidateEntityCode(entityCode);
            ValidateEntityType(entityType);
            ValidateValidTill(validTill, updateTime);



            return new AccountEntity(
                Guid.NewGuid(),
                entityCode,
                entityType,
                true,
                validTill,
                updateTime,
                updateTime);
        }





        // =============================== SNAPSHOT ===============================
        public AccountEntitySnapshot ToSnapshot()
        {
            return new AccountEntitySnapshot(
                _account_id,
                _account_guid,
                _entity_code,
                _entity_type,
                _is_active,
                _valid_till,
                _created_at,
                _updated_at,
                _row_version);
        }



        // =============================== COMPARISON KEY ===============================
        public AccountEntityComparisonKey ToComparisonKey()
        {
            return new AccountEntityComparisonKey(_account_guid, _entity_code, _entity_type);
        }



        // =============================== IDENTITY KEY ===============================
        public AccountEntityIdentityKey ToIdentityKey()
        {
            return new AccountEntityIdentityKey(_account_guid);
        }





        // =============================== ID | GUID MIGRATION SUPPORT ===============================

        // IDs
        public void GiveAlternativeID_DbMigrationCaseOnly(long id)
        {
            ValidateAccountId(id);
            _IDs._previous_ID = _account_id;
            _IDs._new_ID = id;
        }

        public bool ApplyNewID()
        {
            if (_IDs._new_ID > 0)
            {
                _account_id = _IDs._new_ID;
                return true;
            }

            return false;
        }

        public bool ReturnOldID()
        {
            if (_IDs._previous_ID > 0)
            {
                _account_id = _IDs._previous_ID;
                return true;
            }

            return false;
        }



        // GUIDs
        public void GiveAlternativeGUID_DbMigrationCaseOnly(Guid guid)
        {
            ValidateAccountGuid(guid);
            _GUIDs._previous_GUID = _account_guid;
            _GUIDs._new_GUID = guid;
        }

        public bool ApplyNewGUID()
        {
            if (_GUIDs._new_GUID != Guid.Empty)
            {
                _account_guid = _GUIDs._new_GUID;
                return true;
            }

            return false;
        }

        public bool ReturnOldGUID()
        {
            if (_GUIDs._previous_GUID != Guid.Empty)
            {
                _account_guid = _GUIDs._previous_GUID;
                return true;
            }

            return false;
        }





        // =============================== ACCOUNT ENTITY BUSINESS ===============================

        // ============ ENTITY CODE BUSSINES ============
        public void ChangeEntityCode(long newEntityCode, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateEntityCode(newEntityCode);

            if (_entity_code == newEntityCode)
                return;
            _entity_code = newEntityCode;
            _updated_at = updateTime;
        }



        // ============ ENTITY TYPE BUSSINES ============
        public void ChangeEntityType(long newEntityType, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateEntityType(newEntityType);

            if (_entity_type == newEntityType)
                return;
            _entity_type = newEntityType;
            _updated_at = updateTime;
        }



        // ============ IS_ACTIVE BUSSINES ============
        public void Activate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_is_active)
                return;

            _is_active = true;
            _updated_at = updateTime;
        }

        public void Deactivate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_active)
                return;

            _is_active = false;
            _updated_at = updateTime;
        }

        public bool IsActiveNow()
        {
            return _is_active;
        }



        // ============ VALID_TILL BUSSINES ============
        public void SetValidTill(DateTime validTill, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateValidTill(validTill, updateTime);
            
            _valid_till = validTill;
            _updated_at = updateTime;

        }

        public void UnsetValid(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_valid_till is null)
                return;

            _valid_till = null;
            _updated_at = updateTime;
        }

        public bool IsValid()
        {
            return _valid_till is not null;
        }


        // ============ UPDATED_AT BUSSINES ============
        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }





        // =============================== HELPERS ===============================

        // ================ VALIDATIONS ================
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

        private static void ValidateEntityCode(long entityCode)
        {
            if (entityCode < 1)
                throw new ArgumentOutOfRangeException(nameof(entityCode), "\"EntityCode\" must be positive.");
        }

        private static void ValidateEntityType(long entityType)
        {
            if (entityType < 1)
                throw new ArgumentOutOfRangeException(nameof(entityType), "\"EntityType\" must be positive.");
        }

        private static void ValidateValidTill(DateTime? validTill, DateTime creationTime)
        {
            if (validTill is not null && validTill < creationTime)
                throw new ArgumentException("\"validTill\" cannot be earlier than the creation time.", nameof(validTill));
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

        private static void ValidateRowVersion(byte[] rowVersion)
        {
            if (rowVersion is null)
                throw new ArgumentNullException(nameof(rowVersion));

            if (rowVersion.Length != 8)
                throw new ArgumentException("\"RowVersion\" must be exactly 8 bytes.", nameof(rowVersion));
        }

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }

        private void CopyIDs(IDs values)
        {
            if (values._previous_ID != _IDs._previous_ID)
                _IDs._previous_ID = values._previous_ID;
            if (values._new_ID != _IDs._new_ID)
                _IDs._new_ID = values._new_ID;
        }

        private void CopyGUIDs(GUIDs values)
        {
            if (values._previous_GUID != _GUIDs._previous_GUID)
                _GUIDs._previous_GUID = values._previous_GUID;
            if (values._new_GUID != _GUIDs._new_GUID)
                _GUIDs._new_GUID = values._new_GUID;
        }


        // ============= SEQUENCE EQUAL ==============
        public static bool SequenceEqual(byte[]? left, byte[]? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.AsSpan().SequenceEqual(right);
        }





        //=============================== INHERITENCE ==============================\\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>

        /// FULL EQUALITY (ALL FIELDS)

        public override bool Equals(object? obj)
            => obj is AccountEntity other && Equals(other);

        public bool Equals(AccountEntity? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }


        // COMPARISON KEY EQUALITY
        public bool ComparisonKeyEquals(object? obj)
            => obj is AccountEntity other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(AccountEntity? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }


        // IDENTITY EQUALITY
        public bool IdentityKeyEquals(object? obj)
            => obj is AccountEntity other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(AccountEntity? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }



        // ================================= OPERATORS
        public static bool operator ==(AccountEntity? left, AccountEntity? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(AccountEntity? left, AccountEntity? right)
            => !(left == right);




        // ================================= HASH CODE
        public override int GetHashCode()
            => ToSnapshot().GetHashCode();

        public int GetHashCodeComparisonKey()
            => ToComparisonKey().GetHashCode();

        public int GetHashCodeIdentityKey()
            => ToIdentityKey().GetHashCode();



        // ================================ COMPARERS
        public static readonly IEqualityComparer<AccountEntity> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountEntity> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<AccountEntity> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // ================================= COMPARER CLASSES ======================================================
        private sealed class FullEqualityComparer : IEqualityComparer<AccountEntity>
        {
            public bool Equals(AccountEntity? left, AccountEntity? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(AccountEntity obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();

        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountEntity>
        {
            public bool Equals(AccountEntity? left, AccountEntity? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(AccountEntity obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();

        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<AccountEntity>
        {
            public bool Equals(AccountEntity? left, AccountEntity? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(AccountEntity obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();

        }


    }

}
