namespace OVIAXON.Domain.Entities
{


    #region =============================== PASSWORDS ==================================

    public sealed record PasswordComparisonKey(
        string PasswordHashPhc,
        string PasswordAlgorithm,
        byte PasswordVersion);

    public sealed record PasswordSnapshot(
        long ID,
        Guid GUID,
        long AccountId,
        Guid AccountGuid,
        string PasswordHashPhc,
        string PasswordAlgorithm,
        byte PasswordVersion,
        int MemoryKb,
        int Iterations,
        int Parallelism,
        byte[] PasswordSalt,
        byte[] PasswordHash,
        byte[]? KeyId,
        byte[]? Data,
        string? ChangedReason,
        DateTime? ChangedAt,
        bool IsActive,
        bool IsCurrentPassword,
        bool MustChangeOnNextLogin,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        DateTime? DeletedAt,
        long Status,
        byte[] RowVersion
    )
    {

    };

    public class Password
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxPasswordHashPhcLength = 512;
        private const int MaxPasswordAlgorithLength = 50;
        private const int MaxChangedReasonLength = 512;



        // =============================== STATUS FLAGS ===============================
        // These mirror the intent of dbo.AccountFlags as bitkeys.

        public static long Active = 1;
        public static long CurrentPassword = 2;
        public static long Deleted = 4;
        public static long MustChange = 8;
        public static long Suspended = 16;
        public static long Verified = 32;
        public static long Requested = 64;
        public static long Reversed = 128;
        public static long Temporary = 256;
        public static long Planet = 512;
        public static long HasEntity = 1024;




        // =============================== PASSWORD FIELDS ===============================

        private long _ID;
        private Guid _GUID;

        private long _account_id;
        private Guid _account_guid;

        private string _password_hash_phc;
        private string _password_algorithm;
        private byte _password_version;

        // ==== ARGON2ID PARAMETERS ==== //
        private int _memory_kb;
        private int _iterations;
        private int _parallelism;
        private byte[] _password_salt;
        private byte[] _password_hash;

        private byte[]? _key_id;
        private byte[]? _data;

        // ==== ARGON2ID PARAMETERS ==== //

        private string? _changed_reason;
        private DateTime? _changed_at;
        private bool _is_active;
        private bool _is_current_password;
        private bool _must_change_on_next_login;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private long _status;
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



        // =============================== PROPERTIES ======================================

        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }

        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }

        public string PasswordHashPhc { get => _password_hash_phc; private set => _password_hash_phc = value; }
        public string PasswordAlgorithm { get => _password_algorithm; private set => _password_algorithm = value; }
        public byte PasswordVersion { get => _password_version; private set => _password_version = value; }


        public int MemoryKb { get => _memory_kb; private set => _memory_kb = value; }
        public int Iterations { get => _iterations; private set => _iterations = value; }
        public int Parallelism { get => _parallelism; private set => _parallelism = value; }
        public byte[] PasswordSalt { get => _password_salt; private set => _password_salt = value; }
        public byte[] PasswordHash { get => _password_hash; private set => _password_hash = value; }

        public byte[]? KeyId { get => _key_id; private set => _key_id = value; }
        public byte[]? Data { get => _data; private set => _data = value; }


        public string? ChangedReason { get => _changed_reason; private set => _changed_reason = value; }
        public DateTime? ChangedAt { get => _changed_at; private set => _changed_at = value; }

        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public bool IsCurrentPassword { get => _is_current_password; private set => _is_current_password = value; }
        public bool MustChangeOnNextLogin { get => _must_change_on_next_login; private set => _must_change_on_next_login = value; }


        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public long Status { get => _status; private set => _status = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }



        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public Password(Password newPassword)
        {

            if (newPassword is null)
                throw new ArgumentNullException(nameof(newPassword), "\"PasswordSecretReference\" cannot be null.");

            _ID = newPassword._ID;
            _GUID = newPassword._GUID;

            _account_id = newPassword._account_id;
            _account_guid = newPassword._account_guid;

            _password_hash_phc = newPassword._password_hash_phc;
            _password_algorithm = newPassword._password_algorithm;
            _password_version = newPassword._password_version;

            _memory_kb = newPassword._memory_kb;
            _iterations = newPassword._iterations;
            _parallelism = newPassword._parallelism;
            _password_salt = newPassword._password_salt;
            _password_hash = newPassword._password_hash;

            _changed_reason = newPassword._changed_reason;
            _changed_at = newPassword._changed_at;

            _is_active = newPassword._is_active;
            _is_current_password = newPassword._is_current_password;
            _must_change_on_next_login = newPassword._must_change_on_next_login;

            _created_at = newPassword._created_at;
            _updated_at = newPassword._updated_at;
            _deleted_at = newPassword._deleted_at;

            _status = newPassword._status;
            _row_version = newPassword._row_version;

        }

        // =========== DE/HYDRATION CONSTRUCTOR =================
        private Password(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            string passwordHashPhc,
            string passwordAlgorithm,
            byte passwordVersion,
            string? changedReason,
            DateTime? changedAt,
            bool isActive,
            bool isCurrentPassword,
            bool mustChangeOnNextLogin,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status,
            byte[] rowVersion)
        {

            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");

            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));

            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");

            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));

            passwordHashPhc = passwordHashPhc.Trim();

            if (string.IsNullOrWhiteSpace(passwordHashPhc))
                throw new ArgumentException("\"password hash phc\" is required.", nameof(passwordHashPhc));

            if (passwordHashPhc.Length > MaxPasswordHashPhcLength)
                throw new InvalidOperationException($"Maximum \"password hash phc\" Length is {MaxPasswordHashPhcLength} characters.");

            if (string.IsNullOrWhiteSpace(passwordAlgorithm))
                throw new ArgumentException("\"password algorithm\" is required.", nameof(passwordAlgorithm));

            if (passwordAlgorithm.Length > MaxPasswordAlgorithLength)
                throw new InvalidOperationException($"Maximum \"password algorithm\" Length is {MaxPasswordAlgorithLength} characters.");

            if (!System.Enum.IsDefined(typeof(Argon2Enums.Argon2idVersions), passwordVersion))
                throw new ArgumentOutOfRangeException(nameof(passwordVersion), "\"password version\" is not valid.");

            if (changedReason is not null && changedReason.Length > MaxChangedReasonLength)
                throw new InvalidOperationException($"Maximum \"changed reason\" Length is {MaxChangedReasonLength} characters.");

            if (changedAt is not null && changedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(changedAt), "\"changed at\" cannot be in the future.");

            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");

            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            if (deletedAt is not null && deletedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(deletedAt), "\"deleted at\" cannot be in the future.");


            if (!PHC_Factory.PhcArgon2Parser.TryParse(passwordHashPhc, out PHC_Factory.PhcArgon2Record? parsedPhcRecord))
                throw new InvalidOperationException("\"password hash phc\" cannot be parsed , it is invalid");

            if (parsedPhcRecord is null)
                throw new ArgumentNullException(nameof(passwordHashPhc), "parsed \"password hash phc\" is null or invalid.");


            _ID = id;
            _GUID = guid;

            _account_id = accountId;
            _account_guid = accountGuid;

            _password_hash_phc = passwordHashPhc;
            _password_algorithm = passwordAlgorithm.Trim();
            _password_version = passwordVersion;

            _memory_kb = parsedPhcRecord.MemoryKiB;
            _iterations = parsedPhcRecord.Iterations;
            _parallelism = parsedPhcRecord.Parallelism;
            _password_salt = parsedPhcRecord.Salt.ToArray();
            _password_hash = parsedPhcRecord.Hash.ToArray();

            if (parsedPhcRecord.KeyId.HasValue)
                _key_id = parsedPhcRecord.KeyId.Value.ToArray();
            if (parsedPhcRecord.Data.HasValue)
                _data = parsedPhcRecord.Data.Value.ToArray();


            _changed_reason = NormalizeNullableText(changedReason);
            _changed_at = changedAt;

            _is_active = isActive;
            _is_current_password = isCurrentPassword;
            _must_change_on_next_login = mustChangeOnNextLogin;

            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;

            _status = status;
            _row_version = rowVersion;

        }



        // =========== CREATION FACTORY CONSTRUCTOR =================
        private Password(
            long accountId,
            Guid accountGuid,
            string passwordHashPhc,
            string passwordAlgorithm,
            byte passwordVersion,
            string? changedReason,
            DateTime? changedAt,
            bool isActive,
            bool isCurrentPassword,
            bool mustChangeOnNextLogin,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status)
        {

            passwordHashPhc = passwordHashPhc.Trim();

            if (!PHC_Factory.PhcArgon2Parser.TryParse(passwordHashPhc, out PHC_Factory.PhcArgon2Record? parsedPhcRecord))
                throw new InvalidOperationException("\"password hash phc\" cannot be parsed , it is invalid");

            if (parsedPhcRecord is null)
                throw new ArgumentNullException(nameof(passwordHashPhc), "parsed \"password hash phc\" is null or invalid.");


            _account_id = accountId;
            _account_guid = accountGuid;

            _password_hash_phc = passwordHashPhc;
            _password_algorithm = passwordAlgorithm.Trim();
            _password_version = passwordVersion;

            _memory_kb = parsedPhcRecord.MemoryKiB;
            _iterations = parsedPhcRecord.Iterations;
            _parallelism = parsedPhcRecord.Parallelism;
            _password_salt = parsedPhcRecord.Salt.ToArray();
            _password_hash = parsedPhcRecord.Hash.ToArray();

            if (parsedPhcRecord.KeyId.HasValue)
                _key_id = parsedPhcRecord.KeyId.Value.ToArray();
            if (parsedPhcRecord.Data.HasValue)
                _data = parsedPhcRecord.Data.Value.ToArray();

            _changed_reason = changedReason;
            _changed_at = changedAt;

            _is_active = isActive;
            _is_current_password = isCurrentPassword;
            _must_change_on_next_login = mustChangeOnNextLogin;

            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;
        }



        // =============================== CREATION FACTORY ===============================

        public static Password Create(
             long accountId,
             Guid accountGuid,
             string passwordHashPhc,
             string passwordAlgorithm,
             byte passwordVersion,
             DateTime updateTime,
             bool isActive = true,
             bool isCurrentPassword = true)
        {

            ValidateUtcNow(updateTime);


            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");

            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));

            if (string.IsNullOrWhiteSpace(passwordHashPhc))
                throw new ArgumentException("\"password hash phc\" is required.", nameof(passwordHashPhc));

            if (passwordHashPhc.Length > MaxPasswordHashPhcLength)
                throw new InvalidOperationException($"Maximum \"password hash phc\" Length is {MaxPasswordHashPhcLength} characters.");

            if (string.IsNullOrWhiteSpace(passwordAlgorithm))
                throw new ArgumentException("\"password algorithm\" is required.", nameof(passwordAlgorithm));

            if (passwordAlgorithm.Length > MaxPasswordAlgorithLength)
                throw new InvalidOperationException($"Maximum \"password algorithm\" Length is {MaxPasswordAlgorithLength} characters.");

            if (!System.Enum.IsDefined(typeof(Argon2Enums.Argon2idVersions), passwordVersion))
                throw new ArgumentOutOfRangeException(nameof(passwordVersion), "\"password version\" is not valid.");


            return new Password(
                accountId: accountId,
                accountGuid: accountGuid,
                passwordHashPhc: passwordHashPhc,
                passwordAlgorithm: passwordAlgorithm,
                passwordVersion: passwordVersion,
                changedReason: null,
                changedAt: null,
                isActive: isActive,
                isCurrentPassword: isCurrentPassword,
                mustChangeOnNextLogin: false,
                createdAt: updateTime,
                updatedAt: updateTime,
                deletedAt: null,
                status: isActive ? (Active | (isCurrentPassword ? CurrentPassword : 0)) : 0);
        }





        // =============================== FROM DATABASE FACTORY ===============================

        public static Password ReconstituteFromDB(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            string passwordHashPhc,
            string passwordAlgorithm,
            byte passwordVersion,
            string? changedReason,
            DateTime? changedAt,
            bool isActive,
            bool isCurrentPassword,
            bool mustChangeOnNextLogin,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status,
            byte[] rowVersion)
        {

            return new Password(
                id,
                guid,
                accountId,
                accountGuid,
                passwordHashPhc,
                passwordAlgorithm,
                passwordVersion,
                changedReason,
                changedAt,
                isActive,
                isCurrentPassword,
                mustChangeOnNextLogin,
                createdAt,
                updatedAt,
                deletedAt,
                status,
                rowVersion);
        }




        // =============================== SNAPSHOT ===============================

        public PasswordSnapshot ToSnapshot()
        {
            return new PasswordSnapshot(
                _ID, _GUID, _account_id, _account_guid, _password_hash_phc, _password_algorithm,
                _password_version, _memory_kb, _iterations, _parallelism, _password_salt, _password_hash,
                _key_id, _data, _changed_reason, _changed_at, _is_active, _is_current_password,
                _must_change_on_next_login, _created_at, _updated_at, _deleted_at, _status, _row_version);
        }



        // =============================== COMPARISON KEY ===============================

        public PasswordComparisonKey ToComparisonKey()
        {
            return new PasswordComparisonKey(
                _password_hash_phc, _password_algorithm, _password_version);
        }




        // =============================== ID | GUID MIGRATION SUPPORT ===============================

        public void GiveAlternativeID_DbImigrationCaseOnly(long id)
        {
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");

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

        public void GiveAlternativeGUID_DbImigrationCaseOnly(Guid guid)
        {
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));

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




        // =============================== PASSWORD BUSINESS ===============================


        public void ChangePasswordHashPhc(string passwordHashPhc, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(passwordHashPhc))
                throw new ArgumentException("\"password hash phc\" is required.", nameof(passwordHashPhc));
            if (passwordHashPhc.Length > MaxPasswordHashPhcLength)
                throw new InvalidOperationException($"Maximum \"password hash phc\" Length is {MaxPasswordHashPhcLength} characters.");

            passwordHashPhc = passwordHashPhc.Trim();
            if (_password_hash_phc == passwordHashPhc)
                return;

            _password_hash_phc = passwordHashPhc;
            _updated_at = updateTime;
        }

        public void ChangePasswordAlgorithm(string passwordAlgorithm, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(passwordAlgorithm))
                throw new ArgumentException("\"password algorithm\" is required.", nameof(passwordAlgorithm));

            if (passwordAlgorithm.Length > MaxPasswordAlgorithLength)
                throw new InvalidOperationException($"Maximum \"password algorithm\" Length is {MaxPasswordAlgorithLength} characters.");

            passwordAlgorithm = passwordAlgorithm.Trim();
            if (_password_algorithm == passwordAlgorithm)
                return;

            _password_algorithm = passwordAlgorithm;
            _updated_at = updateTime;
        }

        public void ChangePasswordVersion(byte passwordVersion, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!System.Enum.IsDefined(typeof(Argon2Enums.Argon2idVersions), passwordVersion))
                throw new ArgumentOutOfRangeException(nameof(passwordVersion), "\"password version\" is invalid.");

            if (_password_version == passwordVersion)
                return;

            _password_version = passwordVersion;
            _updated_at = updateTime;
        }

        public void ChangeChangedReason(string? changedReason, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (changedReason is not null && changedReason.Length > MaxChangedReasonLength)
                throw new InvalidOperationException($"Maximum \"changed reason\" Length is {MaxChangedReasonLength} characters.");

            changedReason = NormalizeNullableText(changedReason);
            if (_changed_reason == changedReason)
                return;

            _changed_reason = changedReason;
            _updated_at = updateTime;
        }

        public void ChangeChangedAt(DateTime? changedAt, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (changedAt is not null && changedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(changedAt), "\"changed at\" cannot be in the future.");

            if (_changed_at == changedAt)
                return;

            _changed_at = changedAt;
            _updated_at = updateTime;
        }



        // ================================ UPDATED_AT BUSSINES ===============================

        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }

        public void UpdateTimestampUTC()
        {
            _updated_at = DateTime.UtcNow;
        }



        // ================================ STATUS BUSSINES ===============================

        public void ChangeStatus(long status, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_status == status)
                return;

            _status = status;
            _updated_at = updateTime;
        }


        // ========== BITKEYS OPERATIONS 
        public void AddStatusBitkey(long bitkey, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if ((_status & bitkey) == bitkey)
                return;

            _status |= bitkey;
            _updated_at = updateTime;
        }

        public void RemoveStatusBitkey(long bitkey, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & bitkey) == 0)
                return;

            _status &= ~bitkey;
            _updated_at = updateTime;
        }

        public bool IsStatusBitkeyApplied(long bitkey)
        {
            return (_status & bitkey) == bitkey;
        }



        // ============= ACTIVATION OPERATIONS
        public void Activate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_is_active && (_status & Active) == Active)
                return;

            _is_active = true;
            _status |= Active;
            _updated_at = updateTime;
        }

        public void Deactivate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_active && (_status & Active) == 0)
                return;

            _is_current_password = false;
            _status &= ~CurrentPassword;

            _is_active = false;
            _status &= ~Active;
            _updated_at = updateTime;
        }

        public bool IsActive_()
        {
            return _is_active && (_status & Active) == Active;
        }


        // ========== CURRENT OPERATIONS

        public void MarkAsCurrentPassword(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_is_current_password && (_status & CurrentPassword) == CurrentPassword)
                return;

            _is_active = true;
            _status |= Active;

            _deleted_at = null;
            _status &= ~Deleted;

            _is_current_password = true;
            _status |= CurrentPassword;
            _updated_at = updateTime;
        }

        public void UnmarkCurrentPassword(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_current_password && (_status & CurrentPassword) == 0)
                return;

            _is_current_password = false;
            _status &= ~CurrentPassword;
            _updated_at = updateTime;
        }

        public bool IsCurrentPassword_()
        {
            return _is_current_password && (_status & CurrentPassword) == CurrentPassword;
        }


        // ========== MUST CHANGE NEXT TIME OPERATIONS

        public void RequireChangeOnNextLogin(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_must_change_on_next_login)
                return;

            _must_change_on_next_login = true;
            _status |= MustChange;
            _updated_at = updateTime;
        }

        public void CancelRequireChangeOnNextLogin(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_must_change_on_next_login)
                return;

            _must_change_on_next_login = false;
            _status &= ~MustChange;
            _updated_at = updateTime;
        }

        public bool IsRequireChangeOnNextLogin()
        {
            return _must_change_on_next_login && (_status & MustChange) == MustChange;
        }

        // ========== DELETION OPERATIONS
        public void Delete(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at is not null && (_status & Deleted) == Deleted)
                return;

            _is_current_password = false;
            _status &= ~CurrentPassword;

            _is_active = false;
            _status &= ~Active;

            _deleted_at = updateTime;
            _status |= Deleted;
            _updated_at = updateTime;
        }

        public void Restore(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at is null && (_status & Deleted) == 0)
                return;

            _is_active = true;
            _status |= Active;

            _deleted_at = null;
            _status &= ~Deleted;
            _updated_at = updateTime;
        }

        public bool IsDeleted()
        {
            return _deleted_at is not null && (_status & Deleted) == Deleted;
        }



        // ========== SUSPEND OPERATIONS
        public void Suspend(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Suspended) == Suspended)
                return;

            _status |= Suspended;
            _updated_at = updateTime;
        }

        public void Unsuspend(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Suspended) == 0)
                return;

            _status &= ~Suspended;
            _updated_at = updateTime;
        }

        public bool IsSuspended()
        {
            return (_status & Suspended) == Suspended;
        }


        // ========== REQUEST OPERATIONS
        public void Request(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Requested) == Requested)
                return;

            _status |= Requested;
            _updated_at = updateTime;
        }

        public void Unrequest(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Requested) == 0)
                return;

            _status &= ~Requested;
            _updated_at = updateTime;
        }

        public bool IsRequested()
        {
            return (_status & Requested) == Requested;
        }


        // ========== REVERSE OPERATIONS
        public void Reverse(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Reversed) == Reversed)
                return;

            _status |= Reversed;
            _updated_at = updateTime;
        }

        public void Unreverse(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Reversed) == 0)
                return;

            _status &= ~Reversed;
            _updated_at = updateTime;
        }

        public bool IsReversed()
        {
            return (_status & Reversed) == Reversed;
        }


        // ========== MAKE TEMPORRY OPERATIONS
        public void MakeTemporary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Temporary) == Temporary)
                return;

            _status |= Temporary;
            _updated_at = updateTime;
        }

        public void RemoveTemporary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Temporary) == 0)
                return;

            _status &= ~Temporary;
            _updated_at = updateTime;
        }

        public bool IsTemporaryStatus()
        {
            return (_status & Temporary) == Temporary;
        }



        // ====================================== HELPERS =========================================

        private void RebuildFlagsFromStatus()
        {
            _is_active = (_status & Active) == Active;
            _is_current_password = (_status & CurrentPassword) == CurrentPassword;
        }

        private void RebuildStatusFromFlags()
        {
            _status = 0;

            if (_is_active)
                _status |= Active;
            if (_is_current_password)
                _status |= CurrentPassword;
            if (_deleted_at is not null)
                _status |= Deleted;

        }

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }

        private static string? NormalizeNullableText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return value.Trim();
        }

        // 🔴 Secure comparison (Timing-safe)
        public static bool FixedTimeEqual(byte[]? x, byte[]? y)
        {
            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return CryptographicOperations.FixedTimeEquals(x, y);
        }



        // =============================== INHERITENCE ============================== \\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>
        public override bool Equals(object? obj)
        {
            return obj is Password password && Equals(password);
        }

        public bool Equals(Password? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return this._ID == other._ID
                && this._GUID == other._GUID
                && this._account_id == other._account_id
                && this._account_guid == other._account_guid
                && string.Equals(this._password_hash_phc, other._password_hash_phc, StringComparison.Ordinal)
                && string.Equals(this._password_algorithm, other._password_algorithm, StringComparison.OrdinalIgnoreCase)
                && this._password_version == other._password_version
                /*&& this._memory_kb == other._memory_kb
                && this._iterations == other._iterations
                && this._parallelism == other._parallelism
                && SequenceEqual(this._password_salt, other._password_salt)
                && SequenceEqual(this._password_hash, other._password_hash)
                && SequenceEqual(this._key_id, other._key_id)
                && SequenceEqual(this._data, other._data)*/
                && string.Equals(this._changed_reason, other._changed_reason, StringComparison.OrdinalIgnoreCase)
                && this._changed_at == other._changed_at
                && this._is_active == other._is_active
                && this._is_current_password == other._is_current_password
                && this._must_change_on_next_login == other._must_change_on_next_login
                && this._created_at == other._created_at
                && this._updated_at == other._updated_at
                && this._deleted_at == other._deleted_at
                && this._status == other._status
                && SequenceEqual(this._row_version, other._row_version);

        }

        public static bool Equals(Password? left, Password? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._ID == right._ID
                && left._GUID == right._GUID
                && left._account_id == right._account_id
                && left._account_guid == right._account_guid
                && string.Equals(left._password_hash_phc, right._password_hash_phc, StringComparison.Ordinal)
                && string.Equals(left._password_algorithm, right._password_algorithm, StringComparison.OrdinalIgnoreCase)
                && left._password_version == right._password_version
                /*&& left._memory_kb == right._memory_kb
                && left._iterations == right._iterations
                && left._parallelism == right._parallelism
                && SequenceEqual(left._password_salt, right._password_salt)
                && SequenceEqual(left._password_hash, right._password_hash)
                && SequenceEqual(left._key_id, right._key_id)
                && SequenceEqual(left._data, right._data)*/
                && string.Equals(left._changed_reason, right._changed_reason, StringComparison.OrdinalIgnoreCase)
                && left._changed_at == right._changed_at
                && left._is_active == right._is_active
                && left._is_current_password == right._is_current_password
                && left._must_change_on_next_login == right._must_change_on_next_login
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._deleted_at == right._deleted_at
                && left._status == right._status
                && SequenceEqual(left._row_version, right._row_version);

        }



        public bool ComparisonKeyEquals(object? obj)
        {
            return obj is Password password && ComparisonKeyEquals(password);
        }

        public bool ComparisonKeyEquals(Password? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return string.Equals(
                this._password_hash_phc,
                other._password_hash_phc, StringComparison.Ordinal)
                && string.Equals(
                    this._password_algorithm,
                    other._password_algorithm, StringComparison.OrdinalIgnoreCase)
                && this._password_version == other._password_version;

        }

        public static bool ComparisonKeyEquals(Password? left, Password? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return string.Equals(
                left._password_hash_phc,
                right._password_hash_phc, StringComparison.Ordinal)
                && string.Equals(
                    left._password_algorithm,
                    right._password_algorithm, StringComparison.OrdinalIgnoreCase)
                && left._password_version == right._password_version;
        }



        // ================= OPERATORS
        public static bool operator ==(Password? left, Password? right)
        {
            if (left is null && right is null)
                return true;

            if (left is null || right is null)
                return false;

            return Equals(left, right);
        }

        public static bool operator !=(Password? left, Password? right)
        {
            return !(left == right);
        }




        // ================= HASH CODE 
        public override int GetHashCode()
        {

            var hash = new HashCode();

            hash.Add(_ID);
            hash.Add(_GUID);
            hash.Add(_account_id);
            hash.Add(_account_guid);
            hash.Add(_password_hash_phc, StringComparer.Ordinal);
            hash.Add(_password_algorithm, StringComparer.OrdinalIgnoreCase);
            hash.Add(_password_version);
            hash.Add(_changed_reason, StringComparer.OrdinalIgnoreCase);
            hash.Add(_changed_at);
            hash.Add(_is_active);
            hash.Add(_is_current_password);
            hash.Add(_must_change_on_next_login);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_deleted_at);
            hash.Add(_status);
            hash.AddBytes(_row_version);

            return hash.ToHashCode();
        }

        public static int GetHashCode(Password obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();

            hash.Add(obj._ID);
            hash.Add(obj._GUID);
            hash.Add(obj._account_id);
            hash.Add(obj._account_guid);
            hash.Add(obj._password_hash_phc, StringComparer.Ordinal);
            hash.Add(obj._password_algorithm, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._password_version);
            hash.Add(obj._changed_reason, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._changed_at);
            hash.Add(obj._is_active);
            hash.Add(obj._is_current_password);
            hash.Add(obj._must_change_on_next_login);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._deleted_at);
            hash.Add(obj._status);
            hash.AddBytes(obj._row_version);

            return hash.ToHashCode();

        }



        public int GetHashCodeComparisonKey()
        {

            var hash = new HashCode();
            hash.Add(_password_hash_phc, StringComparer.Ordinal);
            hash.Add(_password_algorithm, StringComparer.OrdinalIgnoreCase);
            hash.Add(_password_version);

            return hash.ToHashCode();
        }

        public static int ComparisonKeyGetHashCode(Password obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._password_hash_phc, StringComparer.Ordinal);
            hash.Add(obj._password_algorithm, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._password_version);

            return hash.ToHashCode();
        }



        // ============= byte[] SEQUENCE
        public static bool SequenceEqual(byte[]? x, byte[]? y)
        {

            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return x.AsSpan().SequenceEqual(y);

        }



        // ================================ 

        public static readonly IEqualityComparer<Password> FullComparer = new FullEqualityComparer();

        public static readonly IEqualityComparer<Password> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();

        public static readonly IEqualityComparer<Password> GuidComparer = new GuidEqualityComparer();

        // ======================================================
        // NESTED COMPARER CLASSES
        // ======================================================

        private sealed class FullEqualityComparer : IEqualityComparer<Password>
        {
            public bool Equals(Password? left, Password? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left._ID == right._ID
                    && left._GUID == right._GUID
                    && left._account_id == right._account_id
                    && left._account_guid == right._account_guid
                    && string.Equals(left._password_hash_phc, right._password_hash_phc, StringComparison.Ordinal)
                    && string.Equals(left._password_algorithm, right._password_algorithm, StringComparison.OrdinalIgnoreCase)
                    && left._password_version == right._password_version
                    /*&& left._memory_kb == right._memory_kb
                    && left._iterations == right._iterations
                    && left._parallelism == right._parallelism
                    && SequenceEqual(left._password_salt, right._password_salt)
                    && SequenceEqual(left._password_hash, right._password_hash)
                    && SequenceEqual(left._key_id, right._key_id)
                    && SequenceEqual(left._data, right._data)*/
                    && string.Equals(left._changed_reason, right._changed_reason, StringComparison.OrdinalIgnoreCase)
                    && left._changed_at == right._changed_at
                    && left._is_active == right._is_active
                    && left._is_current_password == right._is_current_password
                    && left._must_change_on_next_login == right._must_change_on_next_login
                    && left._created_at == right._created_at
                    && left._updated_at == right._updated_at
                    && left._deleted_at == right._deleted_at
                    && left._status == right._status
                    && SequenceEqual(left._row_version, right._row_version);

            }

            public int GetHashCode(Password obj)
            {
                if (obj is null)
                    return 0;

                var hash = new HashCode();

                hash.Add(obj._ID);
                hash.Add(obj._GUID);
                hash.Add(obj._account_id);
                hash.Add(obj._account_guid);
                hash.Add(obj._password_hash_phc, StringComparer.Ordinal);
                hash.Add(obj._password_algorithm, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._password_version);
                hash.Add(obj._changed_reason, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._changed_at);
                hash.Add(obj._is_active);
                hash.Add(obj._is_current_password);
                hash.Add(obj._must_change_on_next_login);
                hash.Add(obj._created_at);
                hash.Add(obj._updated_at);
                hash.Add(obj._deleted_at);
                hash.Add(obj._status);
                hash.AddBytes(obj._row_version);

                return hash.ToHashCode();

            }


        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Password>
        {
            public bool Equals(Password? left, Password? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return string.Equals(
                    left._password_hash_phc,
                    right._password_hash_phc, StringComparison.Ordinal)
                    && string.Equals(
                        left._password_algorithm,
                        right._password_algorithm, StringComparison.OrdinalIgnoreCase)
                    && left._password_version == right._password_version;
            }

            public int GetHashCode(Password obj)
            {
                if (obj is null)
                    return 0;

                var hash = new HashCode();
                hash.Add(obj._password_hash_phc, StringComparer.Ordinal);
                hash.Add(obj._password_algorithm, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._password_version);

                return hash.ToHashCode();
            }
        }

        private sealed class GuidEqualityComparer : IEqualityComparer<Password>
        {
            public bool Equals(Password? x, Password? y)
            {
                if (ReferenceEquals(x, y))
                    return true;

                if (x is null || y is null)
                    return false;

                return x._GUID == y._GUID;
            }

            public int GetHashCode(Password obj)
            {
                return obj._GUID.GetHashCode();
            }
        }


    }

    #endregion

}
