namespace OVIAXON.Domain.Entities
{
    [Serializable]
    public sealed record AccountRequestIdentityKey
    {

        // =============================== ACCOUNTREQUEST IDENTITY KEY FIELDS ===============================
        private Guid _account_guid;


        // =============================== PROPERTIES ===============================
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }



        // =============================== CONSTRUCTOR ===============================
        public AccountRequestIdentityKey(Guid accountGuid)
        {
            _account_guid = accountGuid;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountRequestIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _account_guid == other._account_guid;
        }

        public static bool Equals(AccountRequestIdentityKey? left, AccountRequestIdentityKey? right)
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

        public static int GetHashCode(AccountRequestIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._account_guid);
        }

    }

    
    public sealed record AccountRequestComparisonKey
    {

        // =============================== ACCOUNTREQUEST COMPARISON KEY FIELDS ===============================
        private Guid _account_guid;
        private long _request_code;
        private long _request_type;


        // =============================== PROPERTIES ===============================
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long RequestCode { get => _request_code; private set => _request_code = value; }
        public long RequestType { get => _request_type; private set => _request_type = value; }



        // =============================== CONSTRUCTOR ===============================
        public AccountRequestComparisonKey(Guid accountGuid, long requestCode, long requestType)
        {
            _account_guid = accountGuid;
            _request_code = requestCode;
            _request_type = requestType;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountRequestComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _account_guid == other._account_guid
                && _request_code == other._request_code
                && _request_type == other._request_type;
        }


        public static bool Equals(AccountRequestComparisonKey? left, AccountRequestComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._account_guid == right._account_guid
                && left._request_code == right._request_code
                && left._request_type == right._request_type;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_account_guid, _request_code, _request_type);
        }

        public static int GetHashCode(AccountRequestComparisonKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._account_guid, obj._request_code, obj._request_type);
        }

    }


    public sealed record AccountRequestSnapshot
    {

        // =============================== ACCOUNTREQUEST SNAPSHOT FIELDS ===============================
        private long _account_id;
        private Guid _account_guid;
        private long _request_code;
        private long _request_type;
        private bool _is_active;
        private DateTime? _valid_till;
        private DateTime _created_at;
        private DateTime _updated_at;
        private byte[] _row_version;


        // =============================== PROPERTIES ===============================
        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long RequestCode { get => _request_code; private set => _request_code = value; }
        public long RequestType { get => _request_type; private set => _request_type = value; }
        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public DateTime? ValidTill { get => _valid_till; private set => _valid_till = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }



        // =============================== CONSTRUCTOR ===============================
        public AccountRequestSnapshot(
            long accountId,
            Guid accountGuid,
            long requestCode,
            long requestType,
            bool isActive,
            DateTime? validTill,
            DateTime createdAt,
            DateTime updatedAt,
            byte[] rowVersion)
        {
            _account_id = accountId;
            _account_guid = accountGuid;
            _request_code = requestCode;
            _request_type = requestType;
            _is_active = isActive;
            _valid_till = validTill;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = rowVersion?.ToArray() ?? [];

        }




        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountRequestSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _account_id == other._account_id
                && _account_guid == other._account_guid
                && _request_code == other._request_code
                && _request_type == other._request_type
                && _is_active == other._is_active
                && _valid_till == other._valid_till
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && SequenceEqual(_row_version, other._row_version);
        }

        public static bool Equals(AccountRequestSnapshot? left, AccountRequestSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._account_id == right._account_id
                && left._account_guid == right._account_guid
                && left._request_code == right._request_code
                && left._request_type == right._request_type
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
            hash.Add(_request_code);
            hash.Add(_request_type);
            hash.Add(_is_active);
            hash.Add(_valid_till);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.AddBytes(_row_version);
            return hash.ToHashCode();
        }

        public static int GetHashCode(AccountRequestSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._account_id);
            hash.Add(obj._account_guid);
            hash.Add(obj._request_code);
            hash.Add(obj._request_type);
            hash.Add(obj._is_active);
            hash.Add(obj._valid_till);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.AddBytes(obj._row_version);
            return hash.ToHashCode();
        }


        // =============================== HELPERS ===============================
        private static bool SequenceEqual(byte[]? left, byte[]? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.AsSpan().SequenceEqual(right);
        }

    }


    public class AccountRequest : IEquatable<AccountRequest>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxValidTillSafety = 1;


        // =============================== ACCOUNTREQUEST FIELDS ===============================
        private long _account_id;
        private Guid _account_guid;
        private long _request_code;
        private long _request_type;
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
        public long RequestCode { get => _request_code; private set => _request_code = value; }
        public long RequestType { get => _request_type; private set => _request_type = value; }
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
        public AccountRequest(AccountRequest other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountRequest\" cannot be null.");

            _account_id = other._account_id;
            _account_guid = other._account_guid;
            _request_code = other._request_code;
            _request_type = other._request_type;
            _is_active = other._is_active;
            _valid_till = other._valid_till;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _row_version = other._row_version?.ToArray() ?? [];
            CopyIDs(other._IDs);
            CopyGUIDs(other._GUIDs);
        }




        // =========== DE/HYDRATION CONSTRUCTOR =================
        private AccountRequest(
            long accountId,
            Guid accountGuid,
            long requestCode,
            long requestType,
            bool isActive,
            DateTime? validTill,
            DateTime createdAt,
            DateTime updatedAt,
            byte[] rowVersion)
        {

            ValidateAccountId(accountId);
            ValidateAccountGuid(accountGuid);
            ValidateRequestCode(requestCode);
            ValidateRequestType(requestType);
            ValidateValidTill(validTill, createdAt);
            ValidateTimestamps(createdAt, updatedAt);
            ValidateRowVersion(rowVersion);

            _account_id = accountId;
            _account_guid = accountGuid;
            _request_code = requestCode;
            _request_type = requestType;
            _is_active = isActive;
            _valid_till = validTill;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = rowVersion?.ToArray() ?? [];

        }



        // =========== CREATION FACTORY CONSTRUCTOR =================
        private AccountRequest(
            long accountId,
            Guid accountGuid,
            long requestCode,
            long requestType,
            bool isActive,
            DateTime? validTill,
            DateTime createdAt,
            DateTime updatedAt)
        {
            _account_id = accountId;
            _account_guid = accountGuid;
            _request_code = requestCode;
            _request_type = requestType;
            _is_active = isActive;
            _valid_till = validTill;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = [];
        }




        // =============================== CREATION FACTORY ===============================
        public static AccountRequest Create(
            long accountId,
            Guid accountGuid,
            long requestCode,
            long requestType,
            DateTime? validTill,
            DateTime updateTime)
        {

            ValidateUtcNow(updateTime);
            ValidateAccountId(accountId);
            ValidateAccountGuid(accountGuid);
            ValidateRequestCode(requestCode);
            ValidateRequestType(requestType);
            ValidateValidTill(validTill, updateTime);

            return new AccountRequest(
                accountId,
                accountGuid,
                requestCode,
                requestType,
                true,
                validTill,
                updateTime,
                updateTime);
        }



        // =============================== FROM DATABASE FACTORY ===============================
        public static AccountRequest ReconstituteFromDB(
            long accountId,
            Guid accountGuid,
            long requestCode,
            long requestType,
            bool isActive,
            DateTime? validTill,
            DateTime createdAt,
            DateTime updatedAt,
            byte[] rowVersion)
        {

            return new AccountRequest(
                accountId,
                accountGuid,
                requestCode,
                requestType,
                isActive,
                validTill,
                createdAt,
                updatedAt,
                rowVersion);

        }




        // =============================== SNAPSHOT ===============================
        public AccountRequestSnapshot ToSnapshot()
        {
            return new AccountRequestSnapshot(
                _account_id,
                _account_guid,
                _request_code,
                _request_type,
                _is_active,
                _valid_till,
                _created_at,
                _updated_at,
                _row_version);

        }



        // =============================== COMPARISON KEY ===============================
        public AccountRequestComparisonKey ToComparisonKey()
        {
            return new AccountRequestComparisonKey(_account_guid, _request_code, _request_type);
        }



        // =============================== IDENTITY KEY ===============================
        public AccountRequestIdentityKey ToIdentityKey()
        {
            return new AccountRequestIdentityKey(_account_guid);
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





        // =============================== ACCOUNT REQUEST BUSINESS ===============================

        // ============ REQUEST CODE BUSSINES ============
        public void ChangeRequestCode(long newRequestCode, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateRequestCode(newRequestCode);
            if (_request_code == newRequestCode)
                return;
            _request_code = newRequestCode;
            _updated_at = updateTime;
        }



        // ============ REQUEST TYPE BUSSINES ============
        public void ChangeRequestType(long newRequestType, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateRequestType(newRequestType);
            if (_request_type == newRequestType)
                return;
            _request_type = newRequestType;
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
        public void ChangeValidTill(DateTime validTill, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateValidTill(validTill, updateTime);

            if (_valid_till == validTill)
                return;

            _valid_till = validTill;
            _updated_at = updateTime;
        }

        public static bool IsValidTill(DateTime? validTill, DateTime time)
        {
            if (validTill is not null)
                return validTill > time;
            return true;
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

        private static void ValidateRequestCode(long requestCode)
        {
            if (requestCode < 1)
                throw new ArgumentOutOfRangeException(nameof(requestCode), "\"RequestCode\" must be positive.");
        }

        private static void ValidateRequestType(long requestType)
        {
            if (requestType < 1)
                throw new ArgumentOutOfRangeException(nameof(requestType), "\"RequestType\" must be positive.");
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
            => obj is AccountRequest other && Equals(other);

        public bool Equals(AccountRequest? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }


        // COMPARISON KEY EQUALITY
        public bool ComparisonKeyEquals(object? obj)
            => obj is AccountRequest other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(AccountRequest? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }


        // IDENTITY EQUALITY
        public bool IdentityKeyEquals(object? obj)
            => obj is AccountRequest other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(AccountRequest? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }



        // ================================= OPERATORS
        public static bool operator ==(AccountRequest? left, AccountRequest? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(AccountRequest? left, AccountRequest? right)
            => !(left == right);




        // ================================= HASH CODE
        public override int GetHashCode()
            => ToSnapshot().GetHashCode();

        public int GetHashCodeComparisonKey()
            => ToComparisonKey().GetHashCode();

        public int GetHashCodeIdentityKey()
            => ToIdentityKey().GetHashCode();



        // ================================ COMPARERS
        public static readonly IEqualityComparer<AccountRequest> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountRequest> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<AccountRequest> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // ================================= COMPARER CLASSES ======================================================
        private sealed class FullEqualityComparer : IEqualityComparer<AccountRequest>
        {
            public bool Equals(AccountRequest? left, AccountRequest? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(AccountRequest obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();
        
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountRequest>
        {
            public bool Equals(AccountRequest? left, AccountRequest? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(AccountRequest obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();
        
        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<AccountRequest>
        {
            public bool Equals(AccountRequest? left, AccountRequest? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(AccountRequest obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();
        
        }


    }


}
