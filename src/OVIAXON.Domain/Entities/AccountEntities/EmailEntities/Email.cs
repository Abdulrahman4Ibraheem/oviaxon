namespace OVIAXON.Domain.Entities
{


    #region ================================== EMAIL =====================================

    public sealed record EmailComparisonKey(string NormalizedEmail);

    public sealed record EmailSnapshot(
         long ID,
         Guid GUID,
         long AccountId,
         Guid AccountGuid,
         long EmailType,
         string Email,
         string NormalizedEmail,
         bool IsActive,
         bool IsPrimary,
         bool IsVerified,
         DateTime? VerifiedAt,
         DateTime CreatedAt,
         DateTime UpdatedAt,
         DateTime? DeletedAt,
         long Status,
         byte[]? RowVersion
     );

    public class Email
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxEmailLength = 320;



        // =============================== STATUS FLAGS ===============================
        // These mirror the intent of dbo.AccountFlags as bitkeys.

        public static long Active = 1;
        public static long Primary = 2;
        public static long Deleted = 4;
        public static long Suspended = 8;
        public static long Verified = 16;
        public static long Requested = 32;
        public static long Reversed = 64;
        public static long Temporary = 128;
        public static long Planet = 256;
        public static long HasEntity = 512;


        // =============================== EMAIL FIELDS ===============================

        private long _ID;
        private Guid _GUID;

        private long _account_id;
        private Guid _account_guid;

        private long _email_type;

        private string _email;
        private string _normalized_email;

        private bool _is_active;
        private bool _is_primary;
        private bool _is_verified;

        private DateTime? _verified_at;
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


        // =============================== PROPERTIES ===============================

        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }

        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }

        public long EmailType { get => _email_type; private set => _email_type = value; }

        public string Email_ { get => _email; private set => _email = value; }
        public string NormalizedEmail { get => _normalized_email; private set => _normalized_email = value; }

        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public bool IsVerified { get => _is_verified; private set => _is_verified = value; }

        public DateTime? VerifiedAt { get => _verified_at; private set => _verified_at = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public long Status { get => _status; private set => _status = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }


        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public Email(Email newEmail)
        {
            if (newEmail is null)
                throw new ArgumentNullException(nameof(newEmail), "\"Email\" cannot be null.");

            _ID = newEmail._ID;
            _GUID = newEmail._GUID;

            _account_id = newEmail._account_id;
            _account_guid = newEmail._account_guid;

            _email_type = newEmail._email_type;

            _email = newEmail._email;
            _normalized_email = newEmail._normalized_email;

            _is_active = newEmail._is_active;
            _is_primary = newEmail._is_primary;
            _is_verified = newEmail._is_verified;

            _verified_at = newEmail._verified_at;
            _created_at = newEmail._created_at;
            _updated_at = newEmail._updated_at;
            _deleted_at = newEmail._deleted_at;

            _status = newEmail._status;

            _row_version = newEmail._row_version;

        }

        // =========== DE/HYDRATION CONSTRUCTOR =================
        private Email(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long emailType,
            string email,
            string normalizedEmail,
            bool isActive,
            bool isPrimary,
            bool isVerified,
            DateTime? verifiedAt,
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

            if (emailType < 0)
                throw new ArgumentOutOfRangeException(nameof(emailType), "\"email type\" must be non-negative.");

            ValidateRawEmail(email);

            if (string.IsNullOrWhiteSpace(normalizedEmail))
                throw new ArgumentException("\"normalized email\" is required.", nameof(normalizedEmail));

            if (normalizedEmail.Length > MaxEmailLength)
                throw new InvalidOperationException($"Maximum \"normalized email\" Length is {MaxEmailLength} characters.");

            normalizedEmail = NormalizeEmail(normalizedEmail);
            email = email.Trim();

            if (verifiedAt is not null && verifiedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(verifiedAt), "\"verified at\" cannot be in the future.");

            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");

            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            if (deletedAt is not null && deletedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(deletedAt), "\"deleted at\" cannot be in the future.");

            if (rowVersion is null)
                throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");


            _ID = id;
            _GUID = guid;

            _account_id = accountId;
            _account_guid = accountGuid;

            _email_type = emailType;

            _email = email;
            _normalized_email = normalizedEmail;

            _is_active = isActive;
            _is_primary = isPrimary;
            _is_verified = isVerified;

            _verified_at = verifiedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;

            _status = status;

            _row_version = rowVersion;

        }



        // =========== CREATION FACTORY CONSTRUCTOR =================
        private Email(
            long accountId,
            Guid accountGuid,
            long emailType,
            string email,
            string normalizedEmail,
            bool isActive,
            bool isPrimary,
            bool isVerified,
            DateTime? verifiedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status)
        {

            _account_id = accountId;
            _account_guid = accountGuid;

            _email_type = emailType;

            _email = email;
            _normalized_email = normalizedEmail;

            _is_active = isActive;
            _is_primary = isPrimary;
            _is_verified = isVerified;

            _verified_at = verifiedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;

            _status = status;

        }


        // =============================== CREATION FACTORY ===============================

        public static Email Create(
            long accountId,
            Guid accountGuid,
            long emailType,
            string email,
            DateTime updateTime,
            bool isPrimary = false)
        {

            ValidateUtcNow(updateTime);

            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");

            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));

            if (emailType < 0)
                throw new ArgumentOutOfRangeException(nameof(emailType), "\"email type\" must be non-negative.");

            ValidateRawEmail(email);

            email = email.Trim();
            string normalizedEmail = NormalizeEmail(email);

            return new Email(
                accountId: accountId,
                accountGuid: accountGuid,
                emailType: emailType,
                email: email,
                normalizedEmail: normalizedEmail,
                isActive: true,
                isPrimary: isPrimary,
                isVerified: false,
                verifiedAt: null,
                createdAt: updateTime,
                updatedAt: updateTime,
                deletedAt: null,
                status: isPrimary ? (Active | Primary) : Active);

        }



        // =============================== FROM DATABASE FACTORY ===============================

        public static Email ReconstituteFromDB(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long emailType,
            string email,
            string normalizedEmail,
            bool isActive,
            bool isPrimary,
            bool isVerified,
            DateTime? verifiedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status,
            byte[] rowVersion)
        {

            return new Email(
                id,
                guid,
                accountId,
                accountGuid,
                emailType,
                email,
                normalizedEmail,
                isActive,
                isPrimary,
                isVerified,
                verifiedAt,
                createdAt,
                updatedAt,
                deletedAt,
                status,
                rowVersion);

        }


        // =============================== SNAPSHOT ===============================

        public EmailSnapshot ToSnapshot()
        {
            return new EmailSnapshot(
                _ID, _GUID, _account_id, _account_guid, _email_type, _email, _normalized_email,
                _is_active, _is_primary, _is_verified, _verified_at, _created_at, _updated_at,
                _deleted_at, _status, _row_version);
        }


        // =============================== COMPARISON KEY ===============================

        public EmailComparisonKey ToComparisonKey()
        {
            return new EmailComparisonKey(_normalized_email);
        }

        public static EmailComparisonKey ToComparisonKey(string email)
        {
            ValidateRawEmail(email);
            return new EmailComparisonKey(NormalizeEmail(email));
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


        // =============================== EMAIL BUSINESS ===============================

        public void ChangeEmail(string email, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateRawEmail(email);

            email = email.Trim();
            string normalizedEmail = NormalizeEmail(email);

            if (_normalized_email == normalizedEmail)
                return;

            _email = email;
            _normalized_email = normalizedEmail;

            _is_verified = false;
            _status &= ~Verified;
            _verified_at = null;

            _updated_at = updateTime;

        }

        public void ChangeEmailType(long emailType, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (emailType < 0)
                throw new ArgumentOutOfRangeException(nameof(emailType), "\"email type\" must be non-negative.");

            if (_email_type == emailType)
                return;

            _email_type = emailType;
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

            _is_primary = false;
            _status &= ~Primary;

            _is_active = false;
            _status &= ~Active;
            _updated_at = updateTime;
        }

        public bool IsActive_()
        {
            return _is_active && (_status & Active) == Active;
        }


        // ========== PRIORITY OPERATIONS
        public void Prime(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_is_primary && (_status & Primary) == Primary)
                return;

            _is_active = true;
            _status |= Active;

            _deleted_at = null;
            _status &= ~Deleted;

            _is_primary = true;
            _status |= Primary;
            _updated_at = updateTime;
        }

        public void Unprime(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_primary && (_status & Primary) == 0)
                return;

            _is_primary = false;
            _status &= ~Primary;
            _updated_at = updateTime;
        }

        public bool IsPrimary_()
        {
            return _is_primary && (_status & Primary) == Primary;
        }


        // ========== DELETION OPERATIONS
        public void Delete(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at is not null && (_status & Deleted) == Deleted)
                return;

            _is_primary = false;
            _status &= ~Primary;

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


        // ========== VERIFICATION OPERATIONS
        public void Verify(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_is_verified && (_status & Verified) == Verified)
                return;

            _is_active = true;
            _status |= Active;

            _deleted_at = null;
            _status &= ~Deleted;

            _is_verified = true;
            _status |= Verified;
            _updated_at = updateTime;
        }

        public void Unverify(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_verified && (_status & Verified) == 0)
                return;

            _is_verified = false;
            _status &= ~Verified;
            _updated_at = updateTime;
        }

        public bool IsVerified_()
        {
            return _is_verified && (_status & Verified) == Verified;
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
            _is_primary = (_status & Primary) == Primary;
            _is_verified = (_status & Verified) == Verified;
        }

        private void RebuildStatusFromFlags()
        {
            _status = 0;

            if (_is_active)
                _status |= Active;
            if (_is_primary)
                _status |= Primary;
            if (_is_verified)
                _status |= Verified;
            if (_deleted_at is not null)
                _status |= Deleted;

        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private static void ValidateRawEmail(string rawEmail)
        {
            if (string.IsNullOrWhiteSpace(rawEmail))
                throw new ArgumentException("\"email\" cannot be null or empty.", nameof(rawEmail));

            if (rawEmail.Length > MaxEmailLength)
                throw new ArgumentException($"Maximum \"email\" Length is {MaxEmailLength} characters.", nameof(rawEmail));

            if (!rawEmail.Contains('@'))
                throw new InvalidOperationException("Invalid \"email\".");
        }

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }



        //=============================== INHERITENCE ==============================\\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>
        public override bool Equals(object? obj)
        {
            return obj is Email email && Equals(email);
        }

        public bool Equals(Email? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return this._ID == other._ID
                && this._GUID == other._GUID
                && this._account_id == other._account_id
                && this._account_guid == other._account_guid
                && this._email_type == other._email_type
                && this._email == other._email
                && StringComparer.OrdinalIgnoreCase.Equals(this._email, other._email)
                && StringComparer.Ordinal.Equals(this._normalized_email, other._normalized_email)
                && this._is_active == other._is_active
                && this._is_primary == other._is_primary
                && this._is_verified == other._is_verified
                && this._verified_at == other._verified_at
                && this._created_at == other._created_at
                && this._updated_at == other._updated_at
                && this._deleted_at == other._deleted_at
                && this._status == other._status
                && SequenceEqual(this._row_version, other._row_version);
        }

        public static bool Equals(Email? left, Email? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._ID == right._ID
                && left._GUID == right._GUID
                && left._account_id == right._account_id
                && left._account_guid == right._account_guid
                && left._email_type == right._email_type
                && StringComparer.OrdinalIgnoreCase.Equals(left._email, right._email)
                && StringComparer.Ordinal.Equals(left._normalized_email, right._normalized_email)
                && left._is_active == right._is_active
                && left._is_primary == right._is_primary
                && left._is_verified == right._is_verified
                && left._verified_at == right._verified_at
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._deleted_at == right._deleted_at
                && left._status == right._status
                && SequenceEqual(left._row_version, right._row_version);

        }

        public bool ComparisonKeyEquals(object? obj)
        {
            return obj is Email email && ComparisonKeyEquals(email);
        }

        public bool ComparisonKeyEquals(Email? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return StringComparer.Ordinal.Equals(
                this._normalized_email,
                other._normalized_email);
        }

        public static bool ComparisonKeyEquals(Email? left, Email? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return StringComparer.Ordinal.Equals(
                left._normalized_email,
                right._normalized_email);
        }



        // ================= OPERATORS

        public static bool operator ==(Email? left, Email? right)
        {
            if (left is null && right is null)
                return true;

            if (left is null || right is null)
                return false;

            return Equals(left, right);
        }

        public static bool operator !=(Email? left, Email? right)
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
            hash.Add(_email_type);
            hash.Add(_email, StringComparer.OrdinalIgnoreCase);
            hash.Add(_normalized_email, StringComparer.Ordinal);
            hash.Add(_is_active);
            hash.Add(_is_primary);
            hash.Add(_is_verified);
            hash.Add(_verified_at);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_deleted_at);
            hash.Add(_status);
            hash.AddBytes(_row_version);

            return hash.ToHashCode();
        }

        public static int GetHashCode(Email obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();

            hash.Add(obj._ID);
            hash.Add(obj._GUID);
            hash.Add(obj._account_id);
            hash.Add(obj._account_guid);
            hash.Add(obj._email_type);
            hash.Add(obj._email, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._normalized_email, StringComparer.Ordinal);
            hash.Add(obj._is_active);
            hash.Add(obj._is_primary);
            hash.Add(obj._is_verified);
            hash.Add(obj._verified_at);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._deleted_at);
            hash.Add(obj._status);
            hash.AddBytes(obj._row_version);

            return hash.ToHashCode();

        }

        public int GetHashCodeComparisonKey()
        {
            return _normalized_email is null
                ? 0
                : StringComparer.Ordinal.GetHashCode(_normalized_email);
        }

        public static int ComparisonKeyGetHashCode(Email obj)
        {
            return obj._normalized_email is null
                ? 0
                : StringComparer.Ordinal.GetHashCode(obj._normalized_email);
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

        public static readonly IEqualityComparer<Email> FullComparer = new FullEqualityComparer();

        public static readonly IEqualityComparer<Email> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();

        public static readonly IEqualityComparer<Email> GuidComparer = new GuidEqualityComparer();


        // ======================================================
        // NESTED COMPARER CLASSES
        // ======================================================

        private sealed class FullEqualityComparer : IEqualityComparer<Email>
        {
            public bool Equals(Email? left, Email? right)
            {

                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left._ID == right._ID
                    && left._GUID == right._GUID
                    && left._account_id == right._account_id
                    && left._account_guid == right._account_guid
                    && left._email_type == right._email_type
                    && StringComparer.OrdinalIgnoreCase.Equals(left._email, right._email)
                    && StringComparer.Ordinal.Equals(left._normalized_email, right._normalized_email)
                    && left._is_active == right._is_active
                    && left._is_primary == right._is_primary
                    && left._is_verified == right._is_verified
                    && left._verified_at == right._verified_at
                    && left._created_at == right._created_at
                    && left._updated_at == right._updated_at
                    && left._deleted_at == right._deleted_at
                    && left._status == right._status
                    && SequenceEqual(left._row_version, right._row_version);

            }

            public int GetHashCode(Email obj)
            {
                if (obj is null) return 0;

                var hash = new HashCode();
                hash.Add(obj._ID);
                hash.Add(obj._GUID);
                hash.Add(obj._account_id);
                hash.Add(obj._account_guid);
                hash.Add(obj._email_type);
                hash.Add(obj._email, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._normalized_email, StringComparer.Ordinal);
                hash.Add(obj._is_active);
                hash.Add(obj._is_primary);
                hash.Add(obj._is_verified);
                hash.Add(obj._verified_at);
                hash.Add(obj._created_at);
                hash.Add(obj._updated_at);
                hash.Add(obj._deleted_at);
                hash.Add(obj._status);
                hash.AddBytes(obj._row_version);
                return hash.ToHashCode();
            }


        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Email>
        {
            public bool Equals(Email? x, Email? y)
            {
                if (ReferenceEquals(x, y))
                    return true;

                if (x is null || y is null)
                    return false;

                return StringComparer.Ordinal.Equals(
                    x._normalized_email,
                    y._normalized_email);
            }

            public int GetHashCode(Email obj)
            {
                return obj._normalized_email is null
                    ? 0
                    : StringComparer.Ordinal.GetHashCode(obj._normalized_email);
            }


        }

        private sealed class GuidEqualityComparer : IEqualityComparer<Email>
        {
            public bool Equals(Email? x, Email? y)
            {
                if (ReferenceEquals(x, y))
                    return true;

                if (x is null || y is null)
                    return false;

                return x._GUID == y._GUID;
            }

            public int GetHashCode(Email obj)
            {
                return obj._GUID.GetHashCode();
            }
        }


    }


    #endregion



}
