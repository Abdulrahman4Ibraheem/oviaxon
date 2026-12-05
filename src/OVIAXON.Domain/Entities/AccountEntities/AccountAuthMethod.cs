
namespace OVIAXON.Domain.Entities
{
    // THIS IS DONE
    #region ================================ ACCOUNT AUTH METHOD =====================================

    public sealed record AccountAuthMethodIdentityKey
    {

        // =============================== ACCOUNT AUTH METHOD IDENTITY KEY FIELDS ===============================
        private Guid _guid;


        // =============================== PROPERTIES ===============================
        public Guid Guid { get => _guid; private set => _guid = value; }



        // =============================== CONSTRUCTORS ===============================
        public AccountAuthMethodIdentityKey(Guid guid)
        {
            _guid = guid;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountAuthMethodIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null)
                return false;

            return _guid == other._guid;
        }

        public static bool Equals(AccountAuthMethodIdentityKey? left, AccountAuthMethodIdentityKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._guid == right._guid;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_guid);
        }

        public static int GetHashCode(AccountAuthMethodIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._guid);
        }

    }

    public sealed record AccountAuthMethodComparisonKey
    {


        // =============================== ACCOUNT AUTH METHOD COMPARISON KEY FIELDS ===============================
        private int _provider;
        private string _identity_type;
        private string _normalized_identity_value;



        // =============================== PROPERTIES ===============================
        public int Provider { get => _provider; private set => _provider = value; }
        public string IdentityType { get => _identity_type; private set => _identity_type = value; }
        public string NormalizedIdentityValue { get => _normalized_identity_value; private set => _normalized_identity_value = value; }



        // =============================== CONSTRUCTORS ===============================
        public AccountAuthMethodComparisonKey(int provider, string identityType, string normalizedIdentityValue)
        {
            _provider = provider;
            _identity_type = identityType;
            _normalized_identity_value = normalizedIdentityValue;
        }




        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountAuthMethodComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null)
                return false;

            return _provider == other._provider
                && string.Equals(_identity_type, other._identity_type, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_normalized_identity_value, other._normalized_identity_value, StringComparison.Ordinal);
        }

        public static bool Equals(AccountAuthMethodComparisonKey? left, AccountAuthMethodComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._provider == right._provider
                && string.Equals(left._identity_type, right._identity_type, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._normalized_identity_value, right._normalized_identity_value, StringComparison.Ordinal);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_provider);
            hash.Add(_identity_type, StringComparer.OrdinalIgnoreCase);
            hash.Add(_normalized_identity_value, StringComparer.Ordinal);
            return hash.ToHashCode();
        }

        public static int GetHashCode(AccountAuthMethodComparisonKey obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._provider);
            hash.Add(obj._identity_type, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._normalized_identity_value, StringComparer.Ordinal);
            return hash.ToHashCode();
        }

    }

    public sealed record AccountAuthMethodSnapshot
    {

        // =============================== ACCOUNT AUTH METHOD SNAPSHOT FIELDS ===============================
        private long _id;
        private Guid _guid;
        private long _account_id;
        private Guid _account_guid;
        private int _provider;
        private string _identity_type;
        private string _identity_value;
        private string _normalized_identity_value;
        private string? _external_subject_id;
        private DateTime? _verified_at;
        private DateTime? _last_used_at;
        private bool _is_enabled;
        private bool _is_primary;
        private DateTime _linked_at;
        private DateTime? _unlinked_at;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private byte[] _row_version;


        // =============================== PROPERTIES ===============================
        public long ID { get => _id; private set => _id = value; }
        public Guid GUID { get => _guid; private set => _guid = value; }
        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public int Provider { get => _provider; private set => _provider = value; }
        public string IdentityType { get => _identity_type; private set => _identity_type = value; }
        public string IdentityValue { get => _identity_value; private set => _identity_value = value; }
        public string NormalizedIdentityValue { get => _normalized_identity_value; private set => _normalized_identity_value = value; }
        public string? ExternalSubjectId { get => _external_subject_id; private set => _external_subject_id = value; }
        public DateTime? VerifiedAt { get => _verified_at; private set => _verified_at = value; }
        public DateTime? LastUsedAt { get => _last_used_at; private set => _last_used_at = value; }
        public bool IsEnabled { get => _is_enabled; private set => _is_enabled = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public DateTime LinkedAt { get => _linked_at; private set => _linked_at = value; }
        public DateTime? UnlinkedAt { get => _unlinked_at; private set => _unlinked_at = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }



        // =============================== CONSTRUCTORS ===============================
        public AccountAuthMethodSnapshot(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            int provider,
            string identityType,
            string identityValue,
            string normalizedIdentityValue,
            string? externalSubjectId,
            DateTime? verifiedAt,
            DateTime? lastUsedAt,
            bool isEnabled,
            bool isPrimary,
            DateTime linkedAt,
            DateTime? unlinkedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            byte[] rowVersion)
        {
            _id = id;
            _guid = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _provider = provider;
            _identity_type = identityType;
            _identity_value = identityValue;
            _normalized_identity_value = normalizedIdentityValue;
            _external_subject_id = externalSubjectId;
            _verified_at = verifiedAt;
            _last_used_at = lastUsedAt;
            _is_enabled = isEnabled;
            _is_primary = isPrimary;
            _linked_at = linkedAt;
            _unlinked_at = unlinkedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _row_version = [.. rowVersion ?? []];
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountAuthMethodSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null)
                return false;

            return _id == other._id
                && _guid == other._guid
                && _account_id == other._account_id
                && _account_guid == other._account_guid
                && _provider == other._provider
                && string.Equals(_identity_type, other._identity_type, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_identity_value, other._identity_value, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_normalized_identity_value, other._normalized_identity_value, StringComparison.Ordinal)
                && _external_subject_id == other._external_subject_id
                && _verified_at == other._verified_at
                && _last_used_at == other._last_used_at
                && _is_enabled == other._is_enabled
                && _is_primary == other._is_primary
                && _linked_at == other._linked_at
                && _unlinked_at == other._unlinked_at
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _deleted_at == other._deleted_at
                && SequenceEqual(_row_version, other._row_version);
        }

        public static bool Equals(AccountAuthMethodSnapshot? left, AccountAuthMethodSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._id == right._id
                && left._guid == right._guid
                && left._account_id == right._account_id
                && left._account_guid == right._account_guid
                && left._provider == right._provider
                && string.Equals(left._identity_type, right._identity_type, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._identity_value, right._identity_value, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._normalized_identity_value, right._normalized_identity_value, StringComparison.Ordinal)
                && left._external_subject_id == right._external_subject_id
                && left._verified_at == right._verified_at
                && left._last_used_at == right._last_used_at
                && left._is_enabled == right._is_enabled
                && left._is_primary == right._is_primary
                && left._linked_at == right._linked_at
                && left._unlinked_at == right._unlinked_at
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._deleted_at == right._deleted_at
                && SequenceEqual(left._row_version, right._row_version);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_id);
            hash.Add(_guid);
            hash.Add(_account_id);
            hash.Add(_account_guid);
            hash.Add(_provider);
            hash.Add(_identity_type, StringComparer.OrdinalIgnoreCase);
            hash.Add(_identity_value, StringComparer.OrdinalIgnoreCase);
            hash.Add(_normalized_identity_value, StringComparer.Ordinal);
            hash.Add(_external_subject_id);
            hash.Add(_verified_at);
            hash.Add(_last_used_at);
            hash.Add(_is_enabled);
            hash.Add(_is_primary);
            hash.Add(_linked_at);
            hash.Add(_unlinked_at);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_deleted_at);
            hash.AddBytes(_row_version);
            return hash.ToHashCode();
        }

        public static int GetHashCode(AccountAuthMethodSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._id);
            hash.Add(obj._guid);
            hash.Add(obj._account_id);
            hash.Add(obj._account_guid);
            hash.Add(obj._provider);
            hash.Add(obj._identity_type, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._identity_value, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._normalized_identity_value, StringComparer.Ordinal);
            hash.Add(obj._external_subject_id);
            hash.Add(obj._verified_at);
            hash.Add(obj._last_used_at);
            hash.Add(obj._is_enabled);
            hash.Add(obj._is_primary);
            hash.Add(obj._linked_at);
            hash.Add(obj._unlinked_at);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._deleted_at);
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

    public class AccountAuthMethod : IEquatable<AccountAuthMethod>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxIdentityTypeLength = 255;
        private const int MaxIdentityValueLength = 320;
        private const int MaxNormalizedIdentityValueLength = 320;
        private const int MaxExternalSubjectIdLength = 255;

        private static readonly HashSet<string> AllowedIdentityTypes = new(StringComparer.Ordinal)
        {
            "email", "phone", "username", "external_subject", "passkey", "recovery"
        };




        // =============================== ACCOUNT AUTH METHOD FIELDS ===============================
        private long _ID;
        private Guid _GUID;
        private long _account_id;
        private Guid _account_guid;
        private int _provider;
        private string _identity_type;
        private string _identity_value;
        private string _normalized_identity_value;
        private string? _external_subject_id;
        private DateTime? _verified_at;
        private DateTime? _last_used_at;
        private bool _is_enabled;
        private bool _is_primary;
        private DateTime _linked_at;
        private DateTime? _unlinked_at;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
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
        public int Provider { get => _provider; private set => _provider = value; }
        public string IdentityType { get => _identity_type; private set => _identity_type = value; }
        public string IdentityValue { get => _identity_value; private set => _identity_value = value; }
        public string NormalizedIdentityValue { get => _normalized_identity_value; private set => _normalized_identity_value = value; }
        public string? ExternalSubjectId { get => _external_subject_id; private set => _external_subject_id = value; }
        public DateTime? VerifiedAt { get => _verified_at; private set => _verified_at = value; }
        public DateTime? LastUsedAt { get => _last_used_at; private set => _last_used_at = value; }
        public bool IsEnabled { get => _is_enabled; private set => _is_enabled = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public DateTime LinkedAt { get => _linked_at; private set => _linked_at = value; }
        public DateTime? UnlinkedAt { get => _unlinked_at; private set => _unlinked_at = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public long PreviousID { get => _IDs._previous_ID; private set => _IDs._previous_ID = value; }
        public long NewID { get => _IDs._new_ID; private set => _IDs._new_ID = value; }
        public Guid PreviousGUID { get => _GUIDs._previous_GUID; private set => _GUIDs._previous_GUID = value; }
        public Guid NewGUID { get => _GUIDs._new_GUID; private set => _GUIDs._new_GUID = value; }




        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public AccountAuthMethod(AccountAuthMethod other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountAuthMethod\" cannot be null.");

            _ID = other._ID;
            _GUID = other._GUID;
            _account_id = other._account_id;
            _account_guid = other._account_guid;
            _provider = other._provider;
            _identity_type = other._identity_type;
            _identity_value = other._identity_value;
            _normalized_identity_value = other._normalized_identity_value;
            _external_subject_id = other._external_subject_id;
            _verified_at = other._verified_at;
            _last_used_at = other._last_used_at;
            _is_enabled = other._is_enabled;
            _is_primary = other._is_primary;
            _linked_at = other._linked_at;
            _unlinked_at = other._unlinked_at;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _deleted_at = other._deleted_at;
            _row_version = [.. other._row_version ?? []];
            CopyIDs(other._IDs);
            CopyGUIDs(other._GUIDs);

        }



        // =========== DE/HYDRATION CONSTRUCTOR =================
        private AccountAuthMethod(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            int provider,
            string identityType,
            string identityValue,
            string normalizedIdentityValue,
            string? externalSubjectId,
            DateTime? verifiedAt,
            DateTime? lastUsedAt,
            bool isEnabled,
            bool isPrimary,
            DateTime linkedAt,
            DateTime? unlinkedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            byte[] rowVersion)
        {

            _ID = id;
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _provider = provider;
            _identity_type = identityType;
            _identity_value = identityValue;
            _normalized_identity_value = normalizedIdentityValue;
            _external_subject_id = externalSubjectId;
            _verified_at = verifiedAt;
            _last_used_at = lastUsedAt;
            _is_enabled = isEnabled;
            _is_primary = isPrimary;
            _linked_at = linkedAt;
            _unlinked_at = unlinkedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _row_version = [.. rowVersion];

        }




        // =========== CREATION FACTORY CONSTRUCTOR =================
        private AccountAuthMethod(
            Guid guid,
            long accountId,
            Guid accountGuid,
            int provider,
            string identityType,
            string identityValue,
            string normalizedIdentityValue,
            DateTime linkedAt,
            DateTime createdAt,
            DateTime updatedAt,
            bool isEnabled = true,
            bool isPrimary = false)
        {
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _provider = provider;
            _identity_type = identityType;
            _identity_value = identityValue;
            _normalized_identity_value = normalizedIdentityValue;
            _linked_at = linkedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _is_enabled = isEnabled;
            _is_primary = isPrimary;
            _row_version = [];
        }




        // =============================== FROM DATABASE FACTORY ===============================
        public static AccountAuthMethod ReconstituteFromDB(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            int provider,
            string identityType,
            string identityValue,
            string normalizedIdentityValue,
            string? externalSubjectId,
            DateTime? verifiedAt,
            DateTime? lastUsedAt,
            bool isEnabled,
            bool isPrimary,
            DateTime linkedAt,
            DateTime? unlinkedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            byte[] rowVersion)
        {

            ValidateId(id);
            ValidateGuid(guid);
            ValidateAccountId(accountId);
            ValidateAccountGuid(accountGuid);
            ValidateProvider(provider);
            ValidateIdentityType(identityType);
            ValidateIdentityValue(identityValue);
            ValidateNormalizedIdentityValue(normalizedIdentityValue);
            ValidateExternalSubjectId(externalSubjectId);
            ValidateTimestamps(verifiedAt, lastUsedAt, linkedAt, unlinkedAt, createdAt, updatedAt, deletedAt);
            ValidateRowVersion(rowVersion);

            return new AccountAuthMethod(
                id,
                guid,
                accountId,
                accountGuid,
                provider,
                TrimText(identityType),
                TrimText(identityValue),
                TrimText(normalizedIdentityValue),
                TrimNullableText(externalSubjectId),
                verifiedAt,
                lastUsedAt,
                isEnabled,
                isPrimary,
                linkedAt,
                unlinkedAt,
                createdAt,
                updatedAt,
                deletedAt,
                rowVersion);

        }




        // =============================== CREATION FACTORY ===============================
        public static AccountAuthMethod Create(
            long accountId,
            Guid accountGuid,
            int provider,
            string identityType,
            string identityValue,
            DateTime updateTime,
            string? externalSubjectId = null,
            bool isPrimary = false)
        {

            ValidateUtcNow(updateTime);
            ValidateAccountId(accountId);
            ValidateAccountGuid(accountGuid);
            ValidateProvider(provider);
            ValidateIdentityType(identityType);
            ValidateIdentityValue(identityValue);
            ValidateExternalSubjectId(externalSubjectId);

            identityValue = TrimText(identityValue);

            return new AccountAuthMethod(
                Guid.NewGuid(),
                accountId,
                accountGuid,
                provider,
                TrimText(identityType),
                identityValue,
                NormalizeText(identityValue),
                updateTime,
                updateTime,
                updateTime,
                true,
                isPrimary);

        }




        // =============================== SNAPSHOT ===============================
        public AccountAuthMethodSnapshot ToSnapshot()
        {
            return new AccountAuthMethodSnapshot(
                _ID, _GUID, _account_id, _account_guid, _provider,
                _identity_type, _identity_value, _normalized_identity_value,
                _external_subject_id, _verified_at, _last_used_at,
                _is_enabled, _is_primary, _linked_at, _unlinked_at,
                _created_at, _updated_at, _deleted_at, _row_version);
        }



        // =============================== COMPARISON KEY ===============================
        public AccountAuthMethodComparisonKey ToComparisonKey()
        {
            return new AccountAuthMethodComparisonKey(
                _provider, _identity_type, _normalized_identity_value);
        }



        // =============================== IDENTITY KEY ===============================
        public AccountAuthMethodIdentityKey ToIdentityKey()
        {
            return new AccountAuthMethodIdentityKey(_GUID);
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

        // =============================== ACCOUNT AUTH METHOD BUSINESS ===============================

        // ============ PROVIDER BUSSINES ============

        public void ChangeProvider(int provider, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateProvider(provider);

            if (_provider == provider)
                return;

            _provider = provider;
            _updated_at = updateTime;
        }


        // ============ IDENTITY_TYPE BUSSINES ============
        public void ChangeIdentityType(string identityType, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateIdentityType(identityType);

            identityType = TrimText(identityType);

            if (string.Equals(_identity_type, identityType, StringComparison.OrdinalIgnoreCase))
                return;

            _identity_type = identityType;
            _updated_at = updateTime;

        }

        // ============ IDENTITY_VALUE BUSSINES ============
        public void ChangeIdentityValue(string identityValue, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateIdentityValue(identityValue);

            identityValue = TrimText(identityValue);

            if (string.Equals(_normalized_identity_value, identityValue, StringComparison.OrdinalIgnoreCase))
                return;

            _identity_value = identityValue;
            _normalized_identity_value = NormalizeText(identityValue);
            _verified_at = null;
            _updated_at = updateTime;

        }

        // ============ EXTERNAL_SUBJECT_ID BUSSINES ============
        public void ChangeExternalSubjectId(string? externalSubjectId, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateExternalSubjectId(externalSubjectId);

            externalSubjectId = TrimNullableText(externalSubjectId);
            if (string.Equals(_external_subject_id, externalSubjectId, StringComparison.OrdinalIgnoreCase))
                return;

            _external_subject_id = externalSubjectId;
            _updated_at = updateTime;

        }



        // ============ VERIFIED_AT BUSSINES ============
        public void SetVerifiedAt(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_verified_at is not null)
                return;

            _verified_at = updateTime;
            _updated_at = updateTime;

        }

        public void Unverify(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_verified_at is null)
                return;

            _verified_at = null;
            _updated_at = updateTime;
        }

        public bool IsVerified(DateTime updateTime)
        {
            return _verified_at is not null;
        }



        // ============ LAST_USED_AT BUSSINES ============
        public void SetLastUsed(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _last_used_at = updateTime;
            _updated_at = updateTime;
        }


        // ============ IS_ENABLED BUSSINES ============
        public void Enable(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_is_enabled)
                return;
            _is_enabled = true;
            _updated_at = updateTime;
        }

        public void Disable(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (!_is_enabled)
                return;
            _is_enabled = false;
            _updated_at = updateTime;
        }

        public bool IsEnabled_(DateTime updateTime)
        {
            return _is_enabled;
        }


        // ============ IS_PRIMARY BUSSINES ============
        public void SetAsPrimary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_is_primary)
                return;
            _is_primary = true;
            _updated_at = updateTime;
        }

        public void UnsetPrimary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (!_is_primary)
                return;
            _is_primary = false;
            _updated_at = updateTime;
        }

        public bool IsPrimary_(DateTime updateTime)
        {
            return _is_primary;
        }



        // ============ LINKED_AT BUSSINES ============
        public void SetLinkAt(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _unlinked_at = updateTime;
            _updated_at = updateTime;
        }

        public bool IsLinked()
        {
            return _unlinked_at is null;
        }


        // ============ UNLINKED_AT BUSSINES ============
        public void Unlink(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_unlinked_at is null)
                return;
            _unlinked_at = updateTime;
            _updated_at = updateTime;
        }




        // ========== DELETION OPERATIONS
        public void Delete(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at != null)
                return;

            _is_primary = false;

            _deleted_at = updateTime;
            _updated_at = updateTime;
        }

        public void Restore(DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (_deleted_at is null)
                return;

            _deleted_at = null;
            _updated_at = updateTime;

        }

        public bool IsDeleted()
        {
            return _deleted_at is not null;
        }


        // ============ UPDATED_AT BUSSINES ============
        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }





        // =============================== HELPERS ===============================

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

        private static void ValidateProvider(int provider)
        {
            if (provider < 1)
                throw new ArgumentOutOfRangeException(nameof(provider), "\"provider\" must be positive.");
        }

        private static void ValidateIdentityType(string identityType)
        {
            if (string.IsNullOrWhiteSpace(identityType))
                throw new ArgumentException("\"text\" cannot be null or empty.", nameof(identityType));

            identityType = identityType.Trim();
            if (identityType.Length > MaxIdentityTypeLength)
                throw new ArgumentException($"\"text\" length must be at most {MaxIdentityTypeLength}.", nameof(identityType));

            if (!AllowedIdentityTypes.Contains(identityType))
                throw new ArgumentOutOfRangeException(nameof(identityType), "\"identity type\" is not valid.");
        }

        private static void ValidateIdentityValue(string identityValue)
        {
            if (string.IsNullOrWhiteSpace(identityValue))
                throw new ArgumentException("\"identityValue\" cannot be null or empty.", nameof(identityValue));
            if (identityValue.Trim().Length > MaxIdentityValueLength)
                throw new ArgumentException($"\"identityValue\" length must be at most {MaxIdentityValueLength}.", nameof(identityValue));
        }

        private static void ValidateNormalizedIdentityValue(string normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized))
                throw new ArgumentException("\"normalizedIdentityValue\" cannot be null or empty.", nameof(normalized));
            if (normalized.Trim().Length > MaxNormalizedIdentityValueLength)
                throw new ArgumentException($"\"normalizedIdentityValue\" length must be at most {MaxNormalizedIdentityValueLength}.", nameof(normalized));
        }

        private static void ValidateExternalSubjectId(string? externalSubjectId)
        {
            if (externalSubjectId is not null && externalSubjectId.Trim().Length > MaxExternalSubjectIdLength)
                throw new ArgumentException($"\"externalSubjectId\" length must be at most {MaxExternalSubjectIdLength}.", nameof(externalSubjectId));
        }

        private static void ValidateTimestamps(
            DateTime? verifiedAt,
            DateTime? lastUsedAt,
            DateTime linkedAt,
            DateTime? unlinkedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt)
        {

            var now = DateTime.UtcNow;

            if (verifiedAt is not null && verifiedAt > now)
                throw new ArgumentOutOfRangeException("\"VerifiedAt\" cannot be in the future.", nameof(verifiedAt));

            if (lastUsedAt is not null && lastUsedAt > now)
                throw new ArgumentOutOfRangeException("\"lastUsedAt\" cannot be in the future.", nameof(lastUsedAt));

            if (linkedAt > now)
                throw new ArgumentOutOfRangeException("\"linkedAt\" cannot be in the future.", nameof(linkedAt));

            if (unlinkedAt is not null && unlinkedAt > now)
                throw new ArgumentOutOfRangeException("\"unlinkedAt\" cannot be in the future.", nameof(unlinkedAt));

            if (createdAt > now)
                throw new ArgumentOutOfRangeException("\"createdAt\" cannot be in the future.", nameof(createdAt));

            if (updatedAt > now)
                throw new ArgumentOutOfRangeException("\"updatedAt\" cannot be in the future.", nameof(updatedAt));

            if (deletedAt is not null && deletedAt > now)
                throw new ArgumentOutOfRangeException("\"deletedAt\" cannot be in the future.", nameof(deletedAt));


            if (updatedAt < createdAt)
                throw new ArgumentException("\"updatedAt\" cannot be earlier than \"createdAt\".", nameof(updatedAt));
            if (unlinkedAt is not null && unlinkedAt < linkedAt)
                throw new ArgumentException("\"unlinkedAt\" cannot be earlier than \"linkedAt\".", nameof(unlinkedAt));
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



        //=============================== INHERITENCE ==============================\\

        // FULL EQUALITY
        public override bool Equals(object? obj)
            => obj is AccountAuthMethod other && Equals(other);

        public bool Equals(AccountAuthMethod? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }

        // COMPARISON KEY EQUALITY
        public bool ComparisonKeyEquals(object? obj)
            => obj is AccountAuthMethod other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(AccountAuthMethod? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }

        // IDENTITY EQUALITY
        public bool IdentityKeyEquals(object? obj)
            => obj is AccountAuthMethod other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(AccountAuthMethod? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }

        // OPERATORS
        public static bool operator ==(AccountAuthMethod? left, AccountAuthMethod? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(AccountAuthMethod? left, AccountAuthMethod? right)
            => !(left == right);




        // ================================= HASH CODE
        public override int GetHashCode()
            => ToSnapshot().GetHashCode();

        public int GetHashCodeComparisonKey()
            => ToComparisonKey().GetHashCode();

        public int GetHashCodeIdentityKey()
            => ToIdentityKey().GetHashCode();



        // ================================ COMPARERS
        public static readonly IEqualityComparer<AccountAuthMethod> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountAuthMethod> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<AccountAuthMethod> IdentityKeyComparer = new IdentityKeyEqualityComparer();


        // ================================= COMPARER CLASSES ======================================================

        private sealed class FullEqualityComparer : IEqualityComparer<AccountAuthMethod>
        {
            public bool Equals(AccountAuthMethod? left, AccountAuthMethod? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(AccountAuthMethod obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountAuthMethod>
        {
            public bool Equals(AccountAuthMethod? left, AccountAuthMethod? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(AccountAuthMethod obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();

        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<AccountAuthMethod>
        {
            public bool Equals(AccountAuthMethod? left, AccountAuthMethod? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(AccountAuthMethod obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();
        }

    }

    #endregion

}
