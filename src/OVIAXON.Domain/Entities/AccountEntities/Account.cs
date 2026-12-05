namespace OVIAXON.Domain.Entities
{
    // THIS IS DONE
    #region ================================ ACCOUNT STATUS =====================================

    [Flags]
    public enum AccountStatus : long
    {
        None = 0,
        Active = 1L << 0,      // 1
        Deleted = 1L << 1,     // 2
        Suspended = 1L << 2,   // 4
        Verified = 1L << 3,    // 8
        Requested = 1L << 4,   // 16
        Reversed = 1L << 5,    // 32
        Temporary = 1L << 6,   // 64
        Planet = 1L << 7,      // 128
        HasEntity = 1L << 8    // 256
    }

    public sealed record AccountIdentityKey
    {

        // =============================== ACCOUNT IDENTITY KEY FIELDS ===============================
        private Guid _GUID;


        // =============================== PROPERTIES ===============================
        public Guid GUID { get => _GUID; private set => _GUID = value; }



        // =============================== ACCOUNT IDENTITY KEY CONSTRUCTORS ===============================

        public AccountIdentityKey(Guid GUID)
        {
            _GUID = GUID;
        }


        // ====================================== INHERITENCE =========================================
        // ====================================== IEQUATABLE / IEQUALITY COMPARER =========================================

        public bool Equals(AccountIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _GUID == other._GUID;
        }

        public static bool Equals(AccountIdentityKey? left, AccountIdentityKey? right)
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

        public static int GetHashCode(AccountIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._GUID);

        }

    }

    public sealed record AccountComparisonKey
    {

        // =============================== ACCOUNT COMPARISON KEY FIELDS ===============================
        private string _normalized_username;


        // =============================== PROPERTIES ===============================
        public string NormalizedUsername { get => _normalized_username; private set => _normalized_username = value; }


        // =============================== ACCOUNT COMPARISON KEY CONSTRUCTORS ===============================
        public AccountComparisonKey(string normalizedUsername)
        {
            _normalized_username = normalizedUsername;
        }



        // ====================================== INHERITENCE =========================================

        public bool Equals(AccountComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return string.Equals(_normalized_username, other._normalized_username, StringComparison.Ordinal);
        }

        public static bool Equals(AccountComparisonKey? left, AccountComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return string.Equals(left._normalized_username, right._normalized_username, StringComparison.Ordinal);
        }

        public override int GetHashCode()
        {
            return string.GetHashCode(_normalized_username ?? string.Empty, StringComparison.Ordinal);
        }

        public static int GetHashCode(AccountComparisonKey obj)
        {
            if (obj is null)
                return 0;
            return string.GetHashCode(obj._normalized_username ?? string.Empty, StringComparison.Ordinal);
        }

    }

    public sealed record AccountSnapshot
    {

        // =============================== ACCOUNT SNAPSHOT FIELDS ===============================

        private long _ID;
        private Guid _GUID;
        private long _account_type;
        private string _username;
        private string _normalized_username;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private AccountStatus _status;
        private long? _updated_by_account_id;
        private byte[] _row_version;

        // =============================== PROPERTIES ===============================
        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }
        public long AccountType { get => _account_type; private set => _account_type = value; }
        public string Username { get => _username; private set => _username = value; }
        public string NormalizedUsername { get => _normalized_username; private set => _normalized_username = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public AccountStatus Status { get => _status; private set => _status = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }


        // =============================== ACCOUNT SNAPSHOT CONSTRUCTORS ===============================
        public AccountSnapshot(
            long id,
            Guid guid,
            long accountType,
            string username,
            string normalizedUsername,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            AccountStatus status,
            long? updatedByAccountId,
            byte[] rowVersion)
        {
            _ID = id;
            _GUID = guid;
            _account_type = accountType;
            _username = username;
            _normalized_username = normalizedUsername;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;
            _updated_by_account_id = updatedByAccountId;
            _row_version = rowVersion?.ToArray() ?? Array.Empty<byte>();
        }


        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _ID == other._ID
                && _GUID == other._GUID
                && _account_type == other._account_type
                && string.Equals(_username, other._username, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_normalized_username, other._normalized_username, StringComparison.Ordinal)
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _deleted_at == other._deleted_at
                && _status == other._status
                && _updated_by_account_id == other._updated_by_account_id
                && SequenceEqual(_row_version, other._row_version);
        }

        public static bool Equals(AccountSnapshot? left, AccountSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._ID == right._ID
                && left._GUID == right._GUID
                && left._account_type == right._account_type
                && string.Equals(left._username, right._username, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._normalized_username, right._normalized_username, StringComparison.Ordinal)
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._deleted_at == right._deleted_at
                && left._status == right._status
                && left._updated_by_account_id == right._updated_by_account_id
                && SequenceEqual(left._row_version, right._row_version);

        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_ID);
            hash.Add(_GUID);
            hash.Add(_account_type);
            hash.Add(_username, StringComparer.OrdinalIgnoreCase);
            hash.Add(_normalized_username, StringComparer.Ordinal);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_deleted_at);
            hash.Add((long)_status);
            hash.Add(_updated_by_account_id);
            hash.AddBytes(_row_version);
            return hash.ToHashCode();
        }

        public static int GetHashCode(AccountSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._ID);
            hash.Add(obj._GUID);
            hash.Add(obj._account_type);
            hash.Add(obj._username, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._normalized_username, StringComparer.Ordinal);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._deleted_at);
            hash.Add((long)obj._status);
            hash.Add(obj._updated_by_account_id);
            hash.AddBytes(obj._row_version);
            return hash.ToHashCode();
        }


        // ====================================== HELPERS =========================================
        private static bool SequenceEqual(byte[]? left, byte[]? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.AsSpan().SequenceEqual(right);
        }

    }

    public class Account : IEquatable<Account>
    {


        // =============================== CONSTS | LIMITS ===============================
        private const int MaxUsernameLength = 255;
        private const int MaxNormalizedUsernameLength = 255;


        // =============================== ACCOUNT FIELDS ===============================
        private long _ID;
        private Guid _GUID;
        private long _account_type;
        private string _username;
        private string _normalized_username;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private AccountStatus _status;
        private long? _updated_by_account_id;
        private byte[] _row_version;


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
        public long AccountType { get => _account_type; private set => _account_type = value; }
        public string Username { get => _username; private set => _username = value; }
        public string NormalizedUsername { get => _normalized_username; private set => _normalized_username = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public AccountStatus Status { get => _status; private set => _status = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }


        public long PreviousID { get => _IDs._previous_ID; private set => _IDs._previous_ID = value; }
        public long NewID { get => _IDs._new_ID; private set => _IDs._new_ID = value; }
        public Guid PreviousGUID { get => _GUIDs._previous_GUID; private set => _GUIDs._previous_GUID = value; }
        public Guid NewGUID { get => _GUIDs._new_GUID; private set => _GUIDs._new_GUID = value; }


        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================

        public Account(Account newAccount)
        {
            if (newAccount is null)
                throw new ArgumentNullException(nameof(newAccount), "\"AccountAggregation\" cannot be null.");

            _ID = newAccount._ID;
            _GUID = newAccount._GUID;
            _account_type = newAccount._account_type;
            _username = newAccount._username;
            _normalized_username = newAccount._normalized_username;
            _created_at = newAccount._created_at;
            _updated_at = newAccount._updated_at;
            _deleted_at = newAccount._deleted_at;
            _status = newAccount._status;
            _updated_by_account_id = newAccount._updated_by_account_id;
            _row_version = newAccount._row_version.ToArray() ?? [];
            CopyIDs(newAccount._IDs);
            CopyGUIDs(newAccount._GUIDs);

        }



        // =========== DE/HYDRATION CONSTRUCTOR =================
        private Account(
            long id,
            Guid guid,
            long accountType,
            string username,
            string normalizedUsername,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            AccountStatus status,
            long? updatedByAccountId,
            byte[] rowVersion)
        {

            _ID = id;
            _GUID = guid;
            _account_type = accountType;
            _username = username;
            _normalized_username = normalizedUsername;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;
            _updated_by_account_id = updatedByAccountId;
            _row_version = [.. rowVersion];
        }



        // =============================== CREATION FACTORY CONSTRUCTOR ===============================
        private Account(
            Guid guid,
            long accountType,
            string username,
            string normalizedUsername,
            DateTime createdAt,
            DateTime updatedAt,
            AccountStatus status)
        {
            _GUID = guid;
            _account_type = accountType;
            _username = username;
            _normalized_username = normalizedUsername;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _status = status;
            _row_version = [];
        }



        // =============================== FROM DATABASE FACTORY ===============================
        public static Account ReconstituteFromDB(
            long id,
            Guid guid,
            long accountType,
            string username,
            string normalizedUsername,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status,
            long? updatedByAccountId,
            byte[] rowVersion)
        {

            ValidateId(id);
            ValidateGuid(guid);
            ValidateAccountType(accountType);
            ValidateUsername(username);
            ValidateNormalizedUsername(normalizedUsername);
            ValidateTimestamps(createdAt, updatedAt, deletedAt);
            ValidateUpdatedByAccountId(updatedByAccountId);
            ValidateRowVersion(rowVersion);

            username = TrimText(username);
            normalizedUsername = TrimText(normalizedUsername);

            return new Account(
                id,
                guid,
                accountType,
                username,
                normalizedUsername,
                createdAt,
                updatedAt,
                deletedAt,
                (AccountStatus)status,
                updatedByAccountId,
                rowVersion);

        }


        // =============================== CREATION FACTORY ===============================
        public static Account Create(long accountType, string username,DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateAccountType(accountType);
            ValidateUsername(username);

            username = TrimText(username);
            var normalizedUsername = NormalizeText(username);
            var status = AccountStatus.Active;

            return new Account(
                Guid.NewGuid(),
                accountType,
                username,
                normalizedUsername,
                updateTime,
                updateTime,
                status);

        }





        // =============================== SNAPSHOT ===============================
        public AccountSnapshot ToSnapshot()
        {
            return new AccountSnapshot(_ID, _GUID, _account_type, _username,
                _normalized_username, _created_at, _updated_at, _deleted_at,
                _status, _updated_by_account_id, _row_version);
        }



        // =============================== COMPARISON KEY ===============================
        public AccountComparisonKey ToComparisonKey()
        {
            return new AccountComparisonKey(_normalized_username);
        }



        // =============================== IDENTITY KEY ===============================
        public AccountIdentityKey ToIdentityKey()
        {
            return new AccountIdentityKey(_GUID);
        }




        // =============================== ID | GUID MIGRATION SUPPORT ===============================

        // IDs

        public void GiveAlternativeID_DbImigrationCaseOnly(long id)
        {
            ValidateId(id);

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
        public void GiveAlternativeGUID_DbImigrationCaseOnly(Guid guid)
        {
            ValidateGuid(guid);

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



        // =============================== ACCOUNT BUSINESS ===============================

        // ============ ACCOUNT_TYPE BUSSINES ============
        public void ChangeAccountType(long accountType, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateAccountType(accountType);

            if (_account_type == accountType)
                return;

            _account_type = accountType;
            _updated_at = updateTime;
        }


        // ============ USERNAME BUSSINES ============
        public void ChangeUsername(string username, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);
            ValidateUsername(username);

            username = TrimText(username);
            if (string.Equals(_username, username, StringComparison.OrdinalIgnoreCase))
                return;
            _username = username;
            _updated_at = updateTime;

            var normalizedUsername = NormalizeText(username);
            if (string.Equals(_normalized_username, normalizedUsername, StringComparison.Ordinal))
                return;
            _normalized_username = normalizedUsername;
        }


        // ============ UPDATED_BY_ACCOUNT_ID BUSSINES ============
        public void SetUpdatedByAccountId(long? updateByAccountId, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateUpdatedByAccountId(updateByAccountId);

            if (_updated_by_account_id == updateByAccountId)
                return;

            _updated_by_account_id = updateByAccountId;
            _updated_at = updateTime;
        }


        // ============ UPDATED_AT BUSSINES ============
        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }



        // ================================ STATUS BUSSINES ===============================


        // ========== BITKEYS OPERATIONS 
        public bool IsStatusBitkeyApplied(AccountStatus bitkey)
            => (_status & bitkey) == bitkey;


        // ============= ACTIVATION OPERATIONS
        public void Activate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (IsStatusBitkeyApplied(AccountStatus.Active) && _deleted_at is null)
                return;

            _status &= ~AccountStatus.Deleted;
            _deleted_at = null;
            _status |= AccountStatus.Active;
            _updated_at = updateTime;
        }

        public void Deactivate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!IsStatusBitkeyApplied(AccountStatus.Active))
                return;

            _status &= ~AccountStatus.Active;
            _updated_at = updateTime;
        }

        public bool IsActive_()
        {
            return IsStatusBitkeyApplied(AccountStatus.Active) && _deleted_at is null;
        }


        // ========== DELETION OPERATIONS
        public void Delete(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at is not null)
                return;

            _status &= ~AccountStatus.Active;
            _status |= AccountStatus.Deleted;
            _deleted_at = updateTime;
            _updated_at = updateTime;
        }

        public void Restore(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at is null)
                return;

            _status &= ~AccountStatus.Deleted;
            _status |= AccountStatus.Active;
            _deleted_at = null;
            _updated_at = updateTime;
        }

        public bool IsDeleted()
        {
            return _deleted_at is not null;
        }

        // ========== VERIFICATION OPERATIONS
        public void Verify(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (IsStatusBitkeyApplied(AccountStatus.Verified))
                return;

            _status |= AccountStatus.Verified;
            _updated_at = updateTime;
        }

        public void Unverify(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!IsStatusBitkeyApplied(AccountStatus.Verified))
                return;

            _status &= ~AccountStatus.Verified;
            _updated_at = updateTime;
        }

        public bool IsVerified_()
        {
            return IsStatusBitkeyApplied(AccountStatus.Verified);
        }


        // ========== SUSPEND OPERATIONS
        public void Suspend(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (IsStatusBitkeyApplied(AccountStatus.Suspended))
                return;

            _status |= AccountStatus.Suspended;
            _updated_at = updateTime;
        }

        public void Unsuspend(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!IsStatusBitkeyApplied(AccountStatus.Suspended))
                return;

            _status &= ~AccountStatus.Suspended;
            _updated_at = updateTime;
        }

        public bool IsSuspended()
        {
            return IsStatusBitkeyApplied(AccountStatus.Suspended);
        }




        // ========== REQUEST OPERATIONS
        public void Request(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (IsStatusBitkeyApplied(AccountStatus.Requested))
                return;

            _status |= AccountStatus.Requested;
            _updated_at = updateTime;
        }

        public void Unrequest(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!IsStatusBitkeyApplied(AccountStatus.Requested))
                return;

            _status &= ~AccountStatus.Requested;
            _updated_at = updateTime;
        }

        public bool IsRequested()
        {
            return IsStatusBitkeyApplied(AccountStatus.Requested);
        }



        // ========== REVERSE OPERATIONS
        public void Reverse(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (IsStatusBitkeyApplied(AccountStatus.Reversed))
                return;

            _status |= AccountStatus.Reversed;
            _updated_at = updateTime;
        }

        public void Unreverse(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!IsStatusBitkeyApplied(AccountStatus.Reversed))
                return;

            _status &= ~AccountStatus.Reversed;
            _updated_at = updateTime;
        }

        public bool IsReversed_()
        {
            return IsStatusBitkeyApplied(AccountStatus.Reversed);
        }



        // ========== MAKE TEMPORRY OPERATIONS
        public void MakeTemporary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (IsStatusBitkeyApplied(AccountStatus.Temporary))
                return;

            _status |= AccountStatus.Temporary;
            _updated_at = updateTime;
        }

        public void RemoveTemporary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!IsStatusBitkeyApplied(AccountStatus.Temporary))
                return;

            _status &= ~AccountStatus.Temporary;
            _updated_at = updateTime;
        }

        public bool IsTemporaryStatus()
        {
            return IsStatusBitkeyApplied(AccountStatus.Temporary);
        }



        // ========== MARK ENTITY OPERATIONS
        public void MarkHasEntity(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (IsStatusBitkeyApplied(AccountStatus.HasEntity))
                return;

            _status |= AccountStatus.HasEntity;
            _updated_at = updateTime;
        }

        public void UnmarkHasEntity(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!IsStatusBitkeyApplied(AccountStatus.HasEntity))
                return;

            _status &= ~AccountStatus.HasEntity;
            _updated_at = updateTime;
        }

        public bool HasEntity()
        {
            return IsStatusBitkeyApplied(AccountStatus.HasEntity);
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

        private static void ValidateAccountType(long accountType)
        {
            if (accountType < 1)
                throw new ArgumentOutOfRangeException(nameof(accountType), "\"accountType\" must be positive.");
        }

        private static void ValidateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("\"username\" cannot be null or empty.", nameof(username));

            if (username.Trim().Length > MaxUsernameLength)
                throw new ArgumentException($"\"username\" length must be at most {MaxUsernameLength}.", nameof(username));
        }

        private static void ValidateNormalizedUsername(string normalizedUsername)
        {
            if (string.IsNullOrWhiteSpace(normalizedUsername))
                throw new ArgumentException("\"normalizedUsername\" cannot be null or empty.", nameof(normalizedUsername));

            if (normalizedUsername.Trim().Length > MaxNormalizedUsernameLength)
                throw new ArgumentException($"\"normalizedUsername\" length must be at most {MaxNormalizedUsernameLength}.", nameof(normalizedUsername));
        }

        private static void ValidateUpdatedByAccountId(long? accountId)
        {
            if (accountId is not null && accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"updatedByAccountId\" must be positive when specified.");
        }

        private static void ValidateTimestamps(DateTime createdAt, DateTime updatedAt, DateTime? deletedAt)
        {
            var now = DateTime.UtcNow;
            if (createdAt > now)
                throw new ArgumentOutOfRangeException(nameof(createdAt));
            if (updatedAt > now)
                throw new ArgumentOutOfRangeException(nameof(updatedAt));
            if (deletedAt is not null && deletedAt > now)
                throw new ArgumentOutOfRangeException(nameof(deletedAt));
            if (updatedAt < createdAt)
                throw new ArgumentException("\"updatedAt\" cannot be earlier than \"createdAt\".", nameof(updatedAt));
            if (deletedAt is not null && deletedAt < createdAt)
                throw new ArgumentException("\"deletedAt\" cannot be earlier than \"createdAt\".", nameof(deletedAt));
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

        // FULL EQUALITY (ALL FIELDS)
        public override bool Equals(object? obj)
            => obj is Account other && Equals(other);
        public bool Equals(Account? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }


        // COMPARISON KEY EQUALITY 
        public bool ComparisonKeyEquals(object? obj)
            => obj is Account other && ComparisonKeyEquals(other);
        public bool ComparisonKeyEquals(Account? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }


        // IDENTITY EQUALITY (GUID ONLY)
        public bool IdentityKeyEquals(object? obj)
            => obj is Account other && IdentityKeyEquals(other);
        public bool IdentityKeyEquals(Account? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }



        // ================================= OPERATORS
        public static bool operator ==(Account? left, Account? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(Account? left, Account? right) 
            => !(left == right);



        // ================================= HASH CODE 
        public override int GetHashCode()
        {
            return ToSnapshot().GetHashCode();
        }

        public int GetHashCodeComparisonKey()
        {
            return ToComparisonKey().GetHashCode();
        }

        public int GetHashCodeIdentityKey()
        {
            return ToIdentityKey().GetHashCode();
        }



        // ================================ COMPARERS
        public static readonly IEqualityComparer<Account> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<Account> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<Account> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // ================================= COMPARER CLASSES ======================================================
        private sealed class FullEqualityComparer : IEqualityComparer<Account>
        {
            public bool Equals(Account? left, Account? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(Account obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Account>
        {
            public bool Equals(Account? left, Account? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(Account obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();
        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<Account>
        {
            public bool Equals(Account? left, Account? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(Account obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();
        }

    }

    #endregion

}
