
namespace OVIAXON.Domain.Entities
{
    // THIS IS DONE
    #region ================================ PHONE =====================================


    // =============================== STATUS FLAGS ===============================
    // These mirror the intent of dbo.AccountFlags as bitkeys.

    [Flags]
    public enum PhoneStatus : long
    {
        None = 0,
        Active = 1 << 0,  // 1
        Primary = 1 << 1,  // 2
        Deleted = 1 << 2,  // 4
        Suspended = 1 << 3,  // 8
        Verified = 1 << 4,  // 16
        Requested = 1 << 5,  // 32
        Reversed = 1 << 6,  // 64
        Temporary = 1 << 7,   // 128
        Planet = 1 << 8,    // 256
        HasEntity = 1 << 9,   // 512

    }

    public sealed record PhoneIdentityKey
    {

        // =============================== PHONE IDENTITY KEY FIELDS ===============================
        private Guid _GUID;



        // =============================== PROPERTIES ===============================
        public Guid GUID { get => _GUID; private set => _GUID = value; }



        // =============================== CONSTRUCTORS ===============================
        public PhoneIdentityKey(Guid GUID)
        {
            _GUID = GUID;
        }



        // ====================================== INHERITENCE =========================================
        // ====================================== IEQUATABLE / IEQUALITY COMPARER =========================================

        public bool Equals(PhoneIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null)
                return false;

            return _GUID == other._GUID;
        }

        public static bool Equals(PhoneIdentityKey? left, PhoneIdentityKey? right)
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

        public static int GetHashCode(PhoneIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._GUID);

        }

    }

    public sealed record PhoneComparisonKey 
    {

        // =============================== PHONE COMPARISON KEY FIELDS ===============================
        private string? _country_calling_code;
        private string _normalized_phone_number;



        // =============================== PROPERTIES ===============================
        public string? CountryCallingCode { get => _country_calling_code; private set => _country_calling_code = value; }
        public string NormalizedPhoneNumber { get => _normalized_phone_number; private set => _normalized_phone_number = value; }


        // =============================== CONSTRUCTORS ===============================
        public PhoneComparisonKey(string? countyCallingCode, string normalizedPhoneNumber)
        {
            _country_calling_code = countyCallingCode;
            _normalized_phone_number = normalizedPhoneNumber;
        }



        // ====================================== INHERITENCE =========================================
        // ====================================== IEQUATABLE / IEQUALITY COMPARER =========================================

        public bool Equals(PhoneComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null)
                return false;

            return string.Equals(
                this._country_calling_code,
                other._country_calling_code, StringComparison.Ordinal)
                && string.Equals(
                    this._normalized_phone_number,
                    other._normalized_phone_number, StringComparison.Ordinal);
        }

        public static bool Equals(PhoneComparisonKey? left, PhoneComparisonKey? right)
        {

            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return string.Equals(
                left._country_calling_code,
                right._country_calling_code, StringComparison.Ordinal)
                && string.Equals(
                    left._normalized_phone_number,
                    right._normalized_phone_number, StringComparison.Ordinal);

        }

        public override int GetHashCode()
        {
            var hash = new HashCode();

            hash.Add(_country_calling_code, StringComparer.Ordinal);
            hash.Add(_normalized_phone_number, StringComparer.Ordinal);

            return hash.ToHashCode();
        }

        public static int GetHashCode(PhoneComparisonKey obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();

            hash.Add(obj._country_calling_code, StringComparer.Ordinal);
            hash.Add(obj._normalized_phone_number, StringComparer.Ordinal);

            return hash.ToHashCode();

        }

    }

    public sealed record PhoneSnapshot
    {

        // =============================== PHONE SNAPSHOT FIELDS ===============================

        private long _ID;
        private Guid _GUID;

        private long _account_id;
        private Guid _account_guid;

        private long _phone_type;

        private string? _country_calling_code;
        private string _phone_number;
        private string _normalized_phone_number;
        private string? _extension;

        private bool _is_active;
        private bool _is_primary;
        private bool _is_verified;

        private DateTime? _verified_at;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private PhoneStatus _status;
        private byte[] _row_version;




        // =============================== PROPERTIES ===============================

        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }

        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }

        public long PhoneType { get => _phone_type; private set => _phone_type = value; }

        public string? CountryCallingCode { get => _country_calling_code; private set => _country_calling_code = value; }
        public string PhoneNumber { get => _phone_number; private set => _phone_number = value; }
        public string NormalizedPhoneNumber { get => _normalized_phone_number; private set => _normalized_phone_number = value; }
        public string? Extension { get => _extension; private set => _extension = value; }

        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public bool IsVerified { get => _is_verified; private set => _is_verified = value; }

        public DateTime? VerifiedAt { get => _verified_at; private set => _verified_at = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public PhoneStatus Status { get => _status; private set => _status = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }


        // =============================== CONSTRUCTORS ===============================

        public PhoneSnapshot(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long phoneType,
            string? countryCallingCode,
            string phoneNumber,
            string normalizedPhoneNumber,
            string? extension,
            bool isActive,
            bool isPrimary,
            bool isVerified,
            DateTime? verifiedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            PhoneStatus status,
            byte[] rowVersion)
        {

            _ID = id;
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _phone_type = phoneType;
            _country_calling_code = countryCallingCode;
            _phone_number = phoneNumber;
            _normalized_phone_number = normalizedPhoneNumber;
            _extension = extension;
            _is_active = isActive;
            _is_primary = isPrimary;
            _is_verified = isVerified;
            _verified_at = verifiedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;
            _row_version = rowVersion?.ToArray() ?? []; // نسخة عميقة

        }




        // ====================================== INHERITENCE =========================================
        // ====================================== IEQUATABLE / IEQUALITY COMPARER =========================================

        public bool Equals(PhoneSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null)
                return false;

            return this._ID == other._ID
                && this._GUID == other._GUID
                && this._account_id == other._account_id
                && this._account_guid == other._account_guid
                && this._phone_type == other._phone_type
                && string.Equals(this._country_calling_code, other._country_calling_code, StringComparison.Ordinal)
                && string.Equals(this._phone_number, other._phone_number, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._normalized_phone_number, other._normalized_phone_number, StringComparison.Ordinal)
                && this._extension == other._extension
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

        public static bool Equals(PhoneSnapshot? left, PhoneSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._ID == right._ID
                && left._GUID == right._GUID
                && left._account_id == right._account_id
                && left._account_guid == right._account_guid
                && left._phone_type == right._phone_type
                && string.Equals(left._country_calling_code, right._country_calling_code, StringComparison.Ordinal)
                && string.Equals(left._phone_number, right._phone_number, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._normalized_phone_number, right._normalized_phone_number, StringComparison.Ordinal)
                && left._extension == right._extension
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

        public override int GetHashCode()
        {
            var hash = new HashCode();

            hash.Add(_ID);
            hash.Add(_GUID);
            hash.Add(_account_id);
            hash.Add(_account_guid);
            hash.Add(_phone_type);
            hash.Add(_country_calling_code, StringComparer.Ordinal);
            hash.Add(_phone_number, StringComparer.OrdinalIgnoreCase);
            hash.Add(_normalized_phone_number, StringComparer.Ordinal);
            hash.Add(_extension);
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

        public static int GetHashCode(PhoneSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();

            hash.Add(obj._ID);
            hash.Add(obj._GUID);
            hash.Add(obj._account_id);
            hash.Add(obj._account_guid);
            hash.Add(obj._phone_type);
            hash.Add(obj._country_calling_code, StringComparer.Ordinal);
            hash.Add(obj._phone_number, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._normalized_phone_number, StringComparer.Ordinal);
            hash.Add(obj._extension);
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



        // =============================== HELPERS ===============================
        public static bool SequenceEqual(byte[]? x, byte[]? y)
        {

            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return x.AsSpan().SequenceEqual(y);

        }
    
    }

    public class Phone : IEquatable<Phone>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxPhoneNumberLength = 20;
        private const int MinPhoneNumberLength = 8;
        private const int MaxCountryCallingCodeLength = 5;
        private const int MaxExtensionLength = 10;


        

        // =============================== PHONE FIELDS ===============================
         
        private long _ID;
        private Guid _GUID;

        private long _account_id;
        private Guid _account_guid;

        private long _phone_type;

        private string? _country_calling_code;
        private string _phone_number;
        private string _normalized_phone_number;
        private string? _extension;

        private bool _is_active;
        private bool _is_primary;
        private bool _is_verified;

        private DateTime? _verified_at;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private PhoneStatus _status;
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

        public long PhoneType { get => _phone_type; private set => _phone_type = value; }

        public string? CountryCallingCode { get => _country_calling_code; private set => _country_calling_code = value; }
        public string PhoneNumber { get => _phone_number; private set => _phone_number = value; }
        public string NormalizedPhoneNumber { get => _normalized_phone_number; private set => _normalized_phone_number = value; }
        public string? Extension { get => _extension; private set => _extension = value; }

        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public bool IsVerified { get => _is_verified; private set => _is_verified = value; }

        public DateTime? VerifiedAt { get => _verified_at; private set => _verified_at = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public PhoneStatus Status { get => _status; private set => _status = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }



        public long PreviousID { get => _IDs._previous_ID; private set => _IDs._previous_ID = value; }
        public long NewID { get => _IDs._new_ID; private set => _IDs._new_ID = value; }
        public Guid PreviousGUID { get => _GUIDs._previous_GUID; private set => _GUIDs._previous_GUID = value; }
        public Guid NewGUID { get => _GUIDs._new_GUID; private set => _GUIDs._new_GUID = value; }




        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public Phone(Phone newPhone)
        {
            if (newPhone is null)
                throw new ArgumentNullException(nameof(newPhone), "\"Phone\" cannot be null.");

            _ID = newPhone._ID;
            _GUID = newPhone._GUID;
            _account_id = newPhone._account_id;
            _account_guid = newPhone._account_guid;
            _phone_type = newPhone._phone_type;
            _country_calling_code = newPhone._country_calling_code;
            _phone_number = newPhone._phone_number;
            _normalized_phone_number = newPhone._normalized_phone_number;
            _extension = newPhone._extension;
            _is_active = newPhone._is_active;
            _is_primary = newPhone._is_primary;
            _is_verified = newPhone._is_verified;
            _verified_at = newPhone._verified_at;
            _created_at = newPhone._created_at;
            _updated_at = newPhone._updated_at;
            _deleted_at = newPhone._deleted_at;
            _status = newPhone._status;
            _row_version = [.. newPhone._row_version ?? []];
            CopyIDs(newPhone._IDs);
            CopyGUIDs(newPhone._GUIDs);

        }




        // =========== DE/HYDRATION CONSTRUCTOR =================

        private Phone(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long phoneType,
            string? countryCallingCode,
            string phoneNumber,
            string normalizedPhoneNumber,
            string? extension,
            bool isActive,
            bool isPrimary,
            bool isVerified,
            DateTime? verifiedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            PhoneStatus status,
            byte[] rowVersion)
        {

            _ID = id;
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _phone_type = phoneType;
            _country_calling_code = countryCallingCode;
            _phone_number = phoneNumber;
            _normalized_phone_number = normalizedPhoneNumber;
            _extension = extension;
            _is_active = isActive;
            _is_primary = isPrimary;
            _is_verified = isVerified;
            _verified_at = verifiedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;
            _row_version = [..rowVersion];

        }




        // =========== CREATION FACTORY CONSTRUCTOR =================
        private Phone(
            Guid guid,
            long accountId,
            Guid accountGuid,
            long phoneType,
            string? countryCallingCode,
            string phoneNumber,
            string normalizedPhoneNumber,
            string? extension,
            bool isActive,
            bool isPrimary,
            bool isVerified,
            DateTime? verifiedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            PhoneStatus status)
        {

            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _phone_type = phoneType;
            _country_calling_code = countryCallingCode;
            _phone_number = phoneNumber;
            _normalized_phone_number = normalizedPhoneNumber;
            _extension = extension;
            _is_active = isActive;
            _is_primary = isPrimary;
            _is_verified = isVerified;
            _verified_at = verifiedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;
            _row_version = [];

        }




        // =============================== FROM DATABASE FACTORY ===============================
        public static Phone ReconstituteFromDB(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long phoneType,
            string? countryCallingCode,
            string phoneNumber,
            string normalizedPhoneNumber,
            string? extension,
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

            ValidateId(id);
            ValidateGuid(guid);
            ValidateAccountIdAndGuid(accountId, accountGuid);
            ValidatePhoneType(phoneType);
            ValidatePhoneNumber(phoneNumber);
            ValidateNormalizedPhoneNumber(normalizedPhoneNumber);
            ValidateCountryCallingCode(countryCallingCode);
            ValidateExtension(extension);
            ValidateTimestamps(verifiedAt, createdAt, updatedAt, deletedAt);
            ValidateRowVersion(rowVersion);

            countryCallingCode = TrimNullableText(countryCallingCode);
            phoneNumber = TrimText(phoneNumber);
            normalizedPhoneNumber = TrimText(normalizedPhoneNumber);
            extension = TrimNullableText(extension);

            return new Phone(
                id,
                guid,
                accountId,
                accountGuid,
                phoneType,
                countryCallingCode,
                phoneNumber,
                normalizedPhoneNumber,
                extension,
                isActive,
                isPrimary,
                isVerified,
                verifiedAt,
                createdAt,
                updatedAt,
                deletedAt,
                (PhoneStatus)status,
                rowVersion);
        }




        // =============================== CREATION FACTORY ===============================
        public static Phone Create(
            long accountId,
            Guid accountGuid,
            long phoneType,
            string phoneNumber,
            DateTime updateTime,
            string? extension = null,
            bool isPrimary = false)
        {

            ValidateUtcNow(updateTime);
            ValidateAccountIdAndGuid(accountId, accountGuid);
            ValidatePhoneType(phoneType);
            ValidatePhoneNumber(phoneNumber);
            ValidateExtension(extension);


            phoneNumber = TrimText(phoneNumber);

            var analyzedPhone = PhoneService.Analyze(phoneNumber);
            string normalizedPhoneNumber = analyzedPhone.Success ? analyzedPhone.E164! :
                throw new InvalidOperationException("\"phoneNumber\" could not be normalized");
            string? countryCallingCode = analyzedPhone.CountryCallingCode ?? null;

            extension = TrimNullableText(extension);

            PhoneStatus status = PhoneStatus.Active;
            if (isPrimary)
                status |= PhoneStatus.Primary;

            return new Phone(
                guid: Guid.NewGuid(),
                accountId: accountId,
                accountGuid: accountGuid,
                phoneType: phoneType,
                countryCallingCode: countryCallingCode,
                phoneNumber: phoneNumber,
                normalizedPhoneNumber: normalizedPhoneNumber,
                extension: extension,
                isActive: true,
                isPrimary: isPrimary,
                isVerified: false,
                verifiedAt: null,
                createdAt: updateTime,
                updatedAt: updateTime,
                deletedAt: null,
                status: status);

        }




        // =============================== SNAPSHOT ===============================
        public PhoneSnapshot ToSnapshot()
        {
            return new PhoneSnapshot(
                _ID, _GUID, _account_id, _account_guid, _phone_type,
                _country_calling_code, _phone_number, _normalized_phone_number, _extension,
                _is_active, _is_primary, _is_verified, _verified_at, _created_at,
                _updated_at, _deleted_at, _status, _row_version);
        }



        // =============================== COMPARISON KEY ===============================
        public PhoneComparisonKey ToComparisonKey()
        {
            return new PhoneComparisonKey(_country_calling_code, _normalized_phone_number);
        }



        // =============================== IDENTITY KEY ===============================
        public PhoneIdentityKey ToIdentityKey()
        {
            return new PhoneIdentityKey(_GUID);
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




        // =============================== PHONE BUSINESS ===============================

        // ============ PHONE_TYPE BUSSINES ============
        public void ChangePhoneType(long phoneType, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidatePhoneType(phoneType);

            if (_phone_type == phoneType)
                return;

            _phone_type = phoneType;
            _updated_at = updateTime;
        }


        // ============ PHONE_NUMBER BUSSINES ============
        public void ChangePhoneNumber(string phoneNumber, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidatePhoneNumber(phoneNumber);

            phoneNumber = TrimText(phoneNumber);

            var analyzedPhone = PhoneService.Analyze(phoneNumber);

            string normalizedPhoneNumber = analyzedPhone.Success ? analyzedPhone.E164! :
                throw new InvalidOperationException("\"phoneNumber\" could not be normalized");

            if (string.Equals(normalizedPhoneNumber, _normalized_phone_number, StringComparison.Ordinal))
                return;

            _is_verified = false;
            _verified_at = null;

            _country_calling_code = analyzedPhone.CountryCallingCode;
            _phone_number = phoneNumber;
            _normalized_phone_number = normalizedPhoneNumber;

            _updated_at = updateTime;

        }


        // ============ EXTENSION BUSSINES ============
        public void ChangeExtension(string? extension, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateExtension(extension);

            extension = TrimNullableText(extension);
            if (_extension == extension)
                return;

            _extension = extension;
            _updated_at = updateTime;
        }


        // ============ UPDATED_AT BUSSINES ============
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


        // ========== BITKEYS OPERATIONS 
        public bool IsStatusBitkeyApplied(PhoneStatus bitkey)
        {
            return (_status & bitkey) == bitkey;
        }



        // ============= ACTIVATION OPERATIONS
        public void Activate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_is_active)
                return;


            _status &= ~PhoneStatus.Deleted;
            _deleted_at = null;

            _status |= PhoneStatus.Active;
            _is_active = true;
            _updated_at = updateTime;
        }

        public void Deactivate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_active)
                return;


            _status &= ~PhoneStatus.Primary;
            _is_primary = false;

            _status &= ~PhoneStatus.Active;
            _is_active = false;
            _updated_at = updateTime;
        }

        public bool IsActive_()
        {
            return _is_active;
        }


        // ========== PRIORITY OPERATIONS
        public void Prime(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at != null)
                throw new InvalidOperationException("Cannot set primary on a deleted phone.");

            if (_is_primary)
                return;

            _status |= PhoneStatus.Active; // Force activate
            _is_active = true;

            _status |= PhoneStatus.Primary;
            _is_primary = true;
            _updated_at = updateTime;
        }

        public void Unprime(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_primary)
                return;

            _status &= ~PhoneStatus.Primary;
            _is_primary = false;
            _updated_at = updateTime;
        }

        public bool IsPrimary_()
        {
            return _is_primary;
        }


        // ========== DELETION OPERATIONS
        public void Delete(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at != null)
                return;


            _status &= ~PhoneStatus.Primary;
            _is_primary = false;

            _status &= ~PhoneStatus.Active;
            _is_active = false;

            _status |= PhoneStatus.Deleted;
            _deleted_at = updateTime;
            _updated_at = updateTime;
        }

        public void Restore(DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (_deleted_at is null)
                return;


            _status |= PhoneStatus.Active;
            _is_active = true;

            _status &= ~PhoneStatus.Deleted;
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

            if (_is_verified)
                return;

            _status |= PhoneStatus.Verified;
            _is_verified = true;
            _verified_at = updateTime;
            _updated_at = updateTime;
        }

        public void Unverify(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_verified)
                return;


            _status &= ~PhoneStatus.Verified;
            _is_verified = false;
            _verified_at = null;
            _updated_at = updateTime;
        }

        public bool IsVerified_()
        {
            return _is_verified;
        }


        // ========== SUSPEND OPERATIONS
        public void Suspend(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & PhoneStatus.Suspended) == PhoneStatus.Suspended)
                return;

            _status |= PhoneStatus.Suspended;
            _updated_at = updateTime;
        }

        public void Unsuspend(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & PhoneStatus.Suspended) == 0)
                return;

            _status &= ~PhoneStatus.Suspended;
            _updated_at = updateTime;
        }

        public bool IsSuspended()
        {
            return (_status & PhoneStatus.Suspended) == PhoneStatus.Suspended;
        }
         

        // ========== REQUEST OPERATIONS
        public void Request(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & PhoneStatus.Requested) == PhoneStatus.Requested)
                return;

            _status |= PhoneStatus.Requested;
            _updated_at = updateTime;
        }

        public void Unrequest(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & PhoneStatus.Requested) == 0)
                return;

            _status &= ~PhoneStatus.Requested;
            _updated_at = updateTime;
        }

        public bool IsRequested()
        {
            return (_status & PhoneStatus.Requested) == PhoneStatus.Requested;
        }


        // ========== REVERSE OPERATIONS
        public void Reverse(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & PhoneStatus.Reversed) == PhoneStatus.Reversed)
                return;

            _status |= PhoneStatus.Reversed;
            _updated_at = updateTime;
        }

        public void Unreverse(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & PhoneStatus.Reversed) == 0)
                return;

            _status &= ~PhoneStatus.Reversed;
            _updated_at = updateTime;
        }

        public bool IsReversed()
        {
            return (_status & PhoneStatus.Reversed) == PhoneStatus.Reversed;
        }


        // ========== MAKE TEMPORRY OPERATIONS
        public void MakeTemporary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & PhoneStatus.Temporary) == PhoneStatus.Temporary)
                return;

            _status |= PhoneStatus.Temporary;
            _updated_at = updateTime;
        }

        public void RemoveTemporary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & PhoneStatus.Temporary) == 0)
                return;

            _status &= ~PhoneStatus.Temporary;
            _updated_at = updateTime;
        }

        public bool IsTemporaryStatus()
        {
            return (_status & PhoneStatus.Temporary) == PhoneStatus.Temporary;
        }



        // ====================================== HELPERS =========================================


        // ================ VALIDATIONS ================
        
        private static void ValidateId(long id)
        {
            if (id < 1)
                throw new ArgumentException("\"ID\" must be positive", nameof(id));
        }

        private static void ValidateGuid(Guid guid)
        {
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty", nameof(guid));
        }

        private static void ValidateAccountIdAndGuid(long accountId, Guid accountGuid)
        {
            ValidateId(accountId);
            ValidateGuid(accountGuid);
        }

        private static void ValidatePhoneType(long phoneType)
        {
            if (phoneType < 1)
                throw new ArgumentOutOfRangeException(nameof(phoneType), "\"phone type\" must be positive.");
        }

        private static void ValidatePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("\"phone number\" cannot be null or empty", nameof(phoneNumber));

            var trimmed = phoneNumber.Trim();
            if (trimmed.Length < MinPhoneNumberLength || trimmed.Length > MaxPhoneNumberLength)
                throw new ArgumentException($"\"phone number\" length must be between {MinPhoneNumberLength} and {MaxPhoneNumberLength}");
        }

        private static void ValidateNormalizedPhoneNumber(string normalized)
        {

            if (string.IsNullOrWhiteSpace(normalized))
                throw new ArgumentException("Normalized phone number cannot be empty");

            if (normalized.Length < MinPhoneNumberLength)
                throw new ArgumentException($"Normalized phone number must be at least {MinPhoneNumberLength} digits");

            if (!normalized.All(char.IsDigit))
                throw new ArgumentException("Normalized phone number must contain only digits");

        }

        private static void ValidateCountryCallingCode(string? code)
        {
            if (code is not null && code.Length > MaxCountryCallingCodeLength)
                throw new ArgumentException($"Country calling code max length {MaxCountryCallingCodeLength}");
        }

        private static void ValidateExtension(string? extension)
        {
            if (extension is not null && extension.Length > MaxExtensionLength)
                throw new ArgumentException($"Extension max length {MaxExtensionLength}");
        }

        private static void ValidateTimestamps(DateTime? verifiedAt, DateTime createdAt, DateTime updatedAt, DateTime? deletedAt)
        {
            var now = DateTime.UtcNow;

            if (verifiedAt is not null && verifiedAt > now)
                throw new ArgumentOutOfRangeException("\"VerifiedAt\" cannot be in the future.", nameof(verifiedAt));
            if (createdAt > now)
                throw new ArgumentOutOfRangeException("\"CreatedAt\" cannot be in the future.", nameof(createdAt));
            if (updatedAt > now)
                throw new ArgumentOutOfRangeException("\"UpdatedAt\" cannot be in the future.", nameof(updatedAt));
            if (deletedAt is not null && deletedAt > now)
                throw new ArgumentOutOfRangeException("\"DeletedAt\" cannot be in the future.", nameof(deletedAt));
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


        // ============= NORMALIZATIONS ==============
        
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

        private static string NormalizePhoneNumber(string phoneNumber)
        {

            var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());

            if (digits.Length < MinPhoneNumberLength)
                throw new InvalidOperationException($"Minimum \"phone number\" Length is {MinPhoneNumberLength} characters.");

            return digits;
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

        // FULL EQUALITY (ALL FIELDS)
        public override bool Equals(object? obj)
        {
            return obj is Phone phone && Equals(phone);
        }

        public bool Equals(Phone? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return ToSnapshot().Equals(other.ToSnapshot());

        }


        // COMPARISON KEY EQUALITY (COUNTRY CALLING CODE + NORMALIZED PHONE NUMBER)
        public bool ComparisonKeyEquals(object? obj)
        {
            return obj is Phone phone && ComparisonKeyEquals(phone);
        }

        public bool ComparisonKeyEquals(Phone? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return ToComparisonKey().Equals(other.ToComparisonKey());

        }


        // IDENTITY EQUALITY (GUID ONLY)
        public bool IdentityKeyEquals(object? obj)
        {
            return obj is Phone phone && IdentityKeyEquals(phone);
        }
        
        public bool IdentityKeyEquals(Phone? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null)
                return false;

            return ToIdentityKey().Equals(other.ToIdentityKey());
        }
        
        

        // ================================= OPERATORS
        public static bool operator ==(Phone? left, Phone? right)
        {
            if (left is null && right is null)
                return true;

            if (left is null || right is null)
                return false;

            return Equals(left, right);
        }

        public static bool operator !=(Phone? left, Phone? right)
        {
            return !(left == right);
        }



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

        public static readonly IEqualityComparer<Phone> FullComparer = new FullEqualityComparer();

        public static readonly IEqualityComparer<Phone> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();

        public static readonly IEqualityComparer<Phone> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // ================================= COMPARER CLASSES ======================================================

        private sealed class FullEqualityComparer : IEqualityComparer<Phone>
        {
            public bool Equals(Phone? left, Phone? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left.ToSnapshot().Equals(right.ToSnapshot());

            }

            public int GetHashCode(Phone obj)
            {
                if (obj is null)
                    return 0;

                return obj.ToSnapshot().GetHashCode();

            }

        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Phone>
        {
            public bool Equals(Phone? left, Phone? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(Phone obj)
            {
                if (obj is null)
                    return 0;

                return obj.ToComparisonKey().GetHashCode();
            }

        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<Phone>
        {
            public bool Equals(Phone? left, Phone? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(Phone obj)
            {
                if (obj is null)
                    return 0;

                return obj.ToIdentityKey().GetHashCode();
            }
        
        }


    }

    #endregion

}
