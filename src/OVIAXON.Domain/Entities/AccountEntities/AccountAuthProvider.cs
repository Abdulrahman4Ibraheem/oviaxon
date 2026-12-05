namespace OVIAXON.Domain.Entities
{
    // THIS IS DONE
    #region ================================ ACCOUNT AUTH PROVIDER =====================================

    
    public sealed record AccountAuthProviderIdentityKey
    {

        // =============================== ACCOUNT AUTH PROVIDER IDENTITY KEY FIELDS ===============================
        private int _provider_code;


        // =============================== PROPERTIES ===============================
        public int ProviderCode { get => _provider_code; private set => _provider_code = value; }



        // =============================== CONSTRUCTORS ===============================
        public AccountAuthProviderIdentityKey(int providerCode)
        {
            _provider_code = providerCode;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountAuthProviderIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _provider_code == other._provider_code;
        }

        public static bool Equals(AccountAuthProviderIdentityKey? left, AccountAuthProviderIdentityKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._provider_code == right._provider_code;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_provider_code);
        }

        public static int GetHashCode(AccountAuthProviderIdentityKey obj)
        {
            if (obj is null)
                return 0;
            return HashCode.Combine(obj._provider_code);
        }
    
    }

    public sealed record AccountAuthProviderComparisonKey
    {


        // =============================== ACCOUNT AUTH PROVIDER COMPARISON KEY FIELDS ===============================
        private string _provider_key;


        // =============================== PROPERTIES ===============================
        public string ProviderKey { get => _provider_key; private set => _provider_key = value; }



        // =============================== CONSTRUCTORS ===============================
        public AccountAuthProviderComparisonKey(string providerKey)
        {
            _provider_key = providerKey;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountAuthProviderComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return string.Equals(_provider_key, other._provider_key, StringComparison.Ordinal);
        }

        public static bool Equals(AccountAuthProviderComparisonKey? left, AccountAuthProviderComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return string.Equals(left._provider_key, right._provider_key, StringComparison.Ordinal);
        }

        public override int GetHashCode()
        {
            return string.GetHashCode(_provider_key ?? string.Empty, StringComparison.Ordinal);
        }

        public static int GetHashCode(AccountAuthProviderComparisonKey obj)
        {
            if (obj is null)
                return 0;
            return string.GetHashCode(obj._provider_key ?? string.Empty, StringComparison.Ordinal);
        }


    }

    public sealed record AccountAuthProviderSnapshot
    {


        // =============================== ACCOUNT AUTH PROVIDER SNAPSHOT FIELDS ===============================
        private int _provider_code;
        private string _provider_key;
        private string _provider_name;
        private string? _description;
        private string _provider_category;
        private decimal _sort_order;
        private bool _is_external;
        private bool _is_password_based;
        private bool _is_mfa_capable;
        private bool _is_enabled;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;
        private byte[] _row_version;




        // =============================== PROPERTIES ===============================
        public int ProviderCode { get => _provider_code; private set => _provider_code = value; }
        public string ProviderKey { get => _provider_key; private set => _provider_key = value; }
        public string ProviderName { get => _provider_name; private set => _provider_name = value; }
        public string? Description { get => _description; private set => _description = value; }
        public string ProviderCategory { get => _provider_category; private set => _provider_category = value; }
        public decimal SortOrder { get => _sort_order; private set => _sort_order = value; }
        public bool IsExternal { get => _is_external; private set => _is_external = value; }
        public bool IsPasswordBased { get => _is_password_based; private set => _is_password_based = value; }
        public bool IsMfaCapable { get => _is_mfa_capable; private set => _is_mfa_capable = value; }
        public bool IsEnabled { get => _is_enabled; private set => _is_enabled = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }




        // =============================== CONSTRUCTORS ===============================
        public AccountAuthProviderSnapshot(
            int providerCode,
            string providerKey,
            string providerName,
            string? description,
            string providerCategory,
            decimal sortOrder,
            bool isExternal,
            bool isPasswordBased,
            bool isMfaCapable,
            bool isEnabled,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId,
            byte[] rowVersion)
        {
            _provider_code = providerCode;
            _provider_key = providerKey;
            _provider_name = providerName;
            _description = description;
            _provider_category = providerCategory;
            _sort_order = sortOrder;
            _is_external = isExternal;
            _is_password_based = isPasswordBased;
            _is_mfa_capable = isMfaCapable;
            _is_enabled = isEnabled;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
            _row_version = [.. rowVersion ?? []];
        }




        // ====================================== INHERITENCE =========================================
        public bool Equals(AccountAuthProviderSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;

            return _provider_code == other._provider_code
                && string.Equals(_provider_key, other._provider_key, StringComparison.Ordinal)
                && string.Equals(_provider_name, other._provider_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_description, other._description, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_provider_category, other._provider_category, StringComparison.OrdinalIgnoreCase)
                && _sort_order == other._sort_order
                && _is_external == other._is_external
                && _is_password_based == other._is_password_based
                && _is_mfa_capable == other._is_mfa_capable
                && _is_enabled == other._is_enabled
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _updated_by_account_id == other._updated_by_account_id
                && SequenceEqual(_row_version, other._row_version);

        }

        public static bool Equals(AccountAuthProviderSnapshot? left, AccountAuthProviderSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._provider_code == right._provider_code
                && string.Equals(left._provider_key, right._provider_key, StringComparison.Ordinal)
                && string.Equals(left._provider_name, right._provider_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._description, right._description, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._provider_category, right._provider_category, StringComparison.OrdinalIgnoreCase)
                && left._sort_order == right._sort_order
                && left._is_external == right._is_external
                && left._is_password_based == right._is_password_based
                && left._is_mfa_capable == right._is_mfa_capable
                && left._is_enabled == right._is_enabled
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._updated_by_account_id == right._updated_by_account_id
                && SequenceEqual(left._row_version, right._row_version);

        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_provider_code);
            hash.Add(_provider_key, StringComparer.Ordinal);
            hash.Add(_provider_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(_description, StringComparer.OrdinalIgnoreCase);
            hash.Add(_provider_category, StringComparer.OrdinalIgnoreCase);
            hash.Add(_sort_order);
            hash.Add(_is_external);
            hash.Add(_is_password_based);
            hash.Add(_is_mfa_capable);
            hash.Add(_is_enabled);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_updated_by_account_id);
            hash.AddBytes(_row_version);
            return hash.ToHashCode();
        }

        public static int GetHashCode(AccountAuthProviderSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._provider_code);
            hash.Add(obj._provider_key, StringComparer.Ordinal);
            hash.Add(obj._provider_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._description, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._provider_category, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._sort_order);
            hash.Add(obj._is_external);
            hash.Add(obj._is_password_based);
            hash.Add(obj._is_mfa_capable);
            hash.Add(obj._is_enabled);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._updated_by_account_id);
            hash.AddBytes(obj._row_version);
            return hash.ToHashCode();
        }


        // =============================== HELPER ===============================
        private static bool SequenceEqual(byte[]? left, byte[]? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.AsSpan().SequenceEqual(right);
        }

    }

    public class AccountAuthProvider : IEquatable<AccountAuthProvider>, IOrderedItem<int>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxProviderKeyLength = 255;
        private const int MaxProviderNameLength = 255;
        private const int MaxDescriptionLength = 512;
        private const int MaxProviderCategoryLength = 255;
        private const decimal MinSortOrder = 0m;
        private const decimal MaxSortOrder = 1000000m;



        // =============================== ACCOUNT AUTH PROVIDER FIELDS ===============================
        private int _provider_code;
        private string _provider_key;
        private string _provider_name;
        private string? _description;
        private string _provider_category;
        private decimal _sort_order;
        private bool _is_external;
        private bool _is_password_based;
        private bool _is_mfa_capable;
        private bool _is_enabled;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;
        private byte[] _row_version;



        // =================================== SPECIAL FIELDS =========================================
        private struct ProviderCodes
        {
            public int _previous_ProviderCode;
            public int _new_ProviderCode;
        }

        private ProviderCodes _ProviderCodes;




        // =============================== PROPERTIES ===============================
        public int ProviderCode { get => _provider_code; private set => _provider_code = value; }

        // *** For InterFace IOrderedItem<T> Only***
        public int ID { get => _provider_code;}
        // *** For InterFace IOrderedItem<T> Only ***

        public string ProviderKey { get => _provider_key; private set => _provider_key = value; }
        public string ProviderName { get => _provider_name; private set => _provider_name = value; }
        public string? Description { get => _description; private set => _description = value; }
        public string ProviderCategory { get => _provider_category; private set => _provider_category = value; }
        public decimal SortOrder
        {
            get => _sort_order;
            set{ 
                ValidateSortOrder(value);
                _sort_order = value; 
            }
        }
        public bool IsExternal { get => _is_external; private set => _is_external = value; }
        public bool IsPasswordBased { get => _is_password_based; private set => _is_password_based = value; }
        public bool IsMfaCapable { get => _is_mfa_capable; private set => _is_mfa_capable = value; }
        public bool IsEnabled { get => _is_enabled; private set => _is_enabled = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }


        public int PreviousProviderCode { get => _ProviderCodes._previous_ProviderCode; private set => _ProviderCodes._previous_ProviderCode = value; }
        public int NewProviderCode { get => _ProviderCodes._new_ProviderCode; private set => _ProviderCodes._new_ProviderCode = value; }





        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public AccountAuthProvider(AccountAuthProvider other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"AccountAuthProvider\" cannot be null.");

            _provider_code = other._provider_code;
            _provider_key = other._provider_key;
            _provider_name = other._provider_name;
            _description = other._description;
            _provider_category = other._provider_category;
            _sort_order = other._sort_order;
            _is_external = other._is_external;
            _is_password_based = other._is_password_based;
            _is_mfa_capable = other._is_mfa_capable;
            _is_enabled = other._is_enabled;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _updated_by_account_id = other._updated_by_account_id;
            _row_version = [.. other._row_version ?? []];
            CopyProviderCodes(other._ProviderCodes);
        }




        // =========== DE/HYDRATION CONSTRUCTOR =================
        private AccountAuthProvider(
            int providerCode,
            string providerKey,
            string providerName,
            string? description,
            string providerCategory,
            decimal sortOrder,
            bool isExternal,
            bool isPasswordBased,
            bool isMfaCapable,
            bool isEnabled,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId,
            byte[] rowVersion)
        {
            
            _provider_code = providerCode;
            _provider_key = providerKey;
            _provider_name = providerName;
            _description = description;
            _provider_category = providerCategory;
            _sort_order = sortOrder;
            _is_external = isExternal;
            _is_password_based = isPasswordBased;
            _is_mfa_capable = isMfaCapable;
            _is_enabled = isEnabled;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
            _row_version = [.. rowVersion ?? []];
        }




        // =========== CREATION FACTORY CONSTRUCTOR =================
        private AccountAuthProvider(
            int providerCode,
            string providerKey,
            string providerName,
            string providerCategory,
            DateTime createdAt,
            DateTime updatedAt,
            string? description = null,
            decimal sortOrder = 0,
            bool isExternal = false,
            bool isPasswordBased = false,
            bool isMfaCapable = false,
            bool isEnabled = true)
        {
            _provider_code = providerCode;
            _provider_key = providerKey;
            _provider_name = providerName;
            _description = description;
            _provider_category = providerCategory;
            _sort_order = sortOrder;
            _is_external = isExternal;
            _is_password_based = isPasswordBased;
            _is_mfa_capable = isMfaCapable;
            _is_enabled = isEnabled;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = [];
        }





        // =============================== FROM DATABASE FACTORY ===============================
        public static AccountAuthProvider ReconstituteFromDB(
            int providerCode,
            string providerKey,
            string providerName,
            string? description,
            string providerCategory,
            decimal sortOrder,
            bool isExternal,
            bool isPasswordBased,
            bool isMfaCapable,
            bool isEnabled,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId,
            byte[] rowVersion)
        {

            ValidateProviderCode(providerCode);
            ValidateProviderKey(providerKey);
            ValidateProviderName(providerName);
            ValidateDescription(description);
            ValidateProviderCategory(providerCategory);
            ValidateSortOrder(sortOrder);
            ValidateTimestamps(createdAt, updatedAt);
            ValidateUpdatedByAccountId(updatedByAccountId);
            ValidateRowVersion(rowVersion);

            return new AccountAuthProvider(
                providerCode,
                TrimText(providerKey),
                TrimText(providerName),
                TrimNullableText(description),
                TrimText(providerCategory),
                sortOrder,
                isExternal,
                isPasswordBased,
                isMfaCapable,
                isEnabled,
                createdAt,
                updatedAt,
                updatedByAccountId,
                rowVersion);
        }




        // =============================== CREATION FACTORY ===============================
        public static AccountAuthProvider Create(
            int providerCode,
            string providerKey,
            string providerName,
            string providerCategory,
            DateTime updateTime,
            string? description = null,
            decimal sortOrder = 0,
            bool isExternal = false,
            bool isPasswordBased = false,
            bool isMfaCapable = false)
        {
            ValidateUtcNow(updateTime);
            ValidateProviderCode(providerCode);
            ValidateProviderKey(providerKey);
            ValidateProviderName(providerName);
            ValidateProviderCategory(providerCategory);
            ValidateDescription(description);
            ValidateSortOrder(sortOrder);

            return new AccountAuthProvider(
                providerCode,
                TrimText(providerKey),
                TrimText(providerName),
                TrimText(providerCategory),
                updateTime,
                updateTime,
                TrimNullableText(description),
                sortOrder,
                isExternal,
                isPasswordBased,
                isMfaCapable,
                true);
        }




        

        // =============================== SNAPSHOT ===============================
        public AccountAuthProviderSnapshot ToSnapshot()
        {
            return new AccountAuthProviderSnapshot(
                _provider_code, _provider_key, _provider_name, _description,
                _provider_category, _sort_order, _is_external, _is_password_based,
                _is_mfa_capable, _is_enabled, _created_at, _updated_at,
                _updated_by_account_id, _row_version);
        }



        // =============================== COMPARISON KEY ===============================
        public AccountAuthProviderComparisonKey ToComparisonKey()
        {
            return new AccountAuthProviderComparisonKey(_provider_key);
        }



        // =============================== IDENTITY KEY ===============================
        public AccountAuthProviderIdentityKey ToIdentityKey()
        {
            return new AccountAuthProviderIdentityKey(_provider_code);
        }





        // =============================== PROVIDER CODE MIGRATION SUPPORT ===============================
        public void GiveAlternativeProviderCode_DbMigrationCaseOnly(int providerCode)
        {
            ValidateProviderCode(providerCode);
            _ProviderCodes._previous_ProviderCode = _provider_code;
            _ProviderCodes._new_ProviderCode = providerCode;
        }

        public bool ApplyNewProviderCode()
        {
            if (_ProviderCodes._new_ProviderCode > 0)
            {
                _provider_code = _ProviderCodes._new_ProviderCode;
                return true;
            }
            return false;
        }

        public bool ReturnOldProviderCode()
        {
            if (_ProviderCodes._previous_ProviderCode > 0)
            {
                _provider_code = _ProviderCodes._previous_ProviderCode;
                return true;
            }
            return false;
        }





        // =============================== ACCOUNT AUTH PROVIDER BUSINESS ===============================

        // ============ PROVIDER KEY BUSSINES ============
        public void ChangeProviderKey(string providerKey, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateProviderKey(providerKey);
            providerKey = TrimText(providerKey);
            if (string.Equals(_provider_key, providerKey, StringComparison.Ordinal))
                return;
            _provider_key = providerKey;
            _updated_at = updateTime;
        }



        // ============ PROVIDER NAME BUSSINES ============
        public void ChangeProviderName(string providerName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateProviderName(providerName);
            providerName = TrimText(providerName);
            if (string.Equals(_provider_name, providerName, StringComparison.OrdinalIgnoreCase))
                return;
            _provider_name = providerName;
            _updated_at = updateTime;
        }


        // ============ DESCRIPTION BUSSINES ============
        public void ChangeDescription(string? description, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateDescription(description);
            description = TrimNullableText(description);
            if (string.Equals(_description, description, StringComparison.OrdinalIgnoreCase))
                return;
            _description = description;
            _updated_at = updateTime;
        }


        // ============ PROVIDER CATEGORY BUSSINES ============
        public void ChangeProviderCategory(string providerCategory, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateProviderCategory(providerCategory);
            var normalized = TrimText(providerCategory);
            if (string.Equals(_provider_category, normalized, StringComparison.OrdinalIgnoreCase))
                return;
            _provider_category = normalized;
            _updated_at = updateTime;
        }



        // ============ SORT_ORDER BUSSINES ============
        public void ChangeSortOrder(decimal sortOrder, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateSortOrder(sortOrder);
            if (_sort_order == sortOrder)
                return;
            _sort_order = sortOrder;
            _updated_at = updateTime;
        }

        public void GiveSortOrderBetweenTwoValues(decimal above, decimal below, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateSortOrder(above);
            ValidateSortOrder(below);
            if (above >= below)
                throw new ArgumentException("The 'above' sort order must be less than the 'below' sort order.");
            _sort_order = (above + below) / 2;
            _updated_at = updateTime;
        }



        // ============ IS_EXTERNAL BUSSINES ============
        public void SetExternal(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_is_external)
                return;
            _is_external = true;
            _updated_at = updateTime;
        }

        public void UnsetExternal(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (!_is_external)
                return;
            _is_external = false;
            _updated_at = updateTime;
        }

        public bool IsExternal_()
        {
            return _is_external;
        }



        // ============ IS_PASSWORD_BASED BUSSINES ============
        public void SetPasswordBased(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_is_password_based)
                return;
            _is_password_based = true;
            _updated_at = updateTime;
        }

        public void UnsetPasswordBased(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (!_is_password_based)
                return;
            _is_password_based = false;
            _updated_at = updateTime;
        }

        public bool IsPasswordBased_()
        {
            return _is_password_based;
        }



        // ============ IS_MFA_CAPABLE BUSSINES ============
        public void SetMfaCapable(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_is_mfa_capable)
                return;
            _is_mfa_capable = true;
            _updated_at = updateTime;
        }

        public void UnsetMfaCapable(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (!_is_mfa_capable)
                return;
            _is_mfa_capable = false;
            _updated_at = updateTime;
        }

        public bool IsMfaCapable_()
        {
            return _is_mfa_capable;
        }



        // ============ ENABLE/DISABLE BUSSINES ============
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

        public bool IsEnabled_()
        {
            return _is_enabled;
        }



        // ============ UPDATED_AT BUSSINES ============
        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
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





        // =============================== HELPERS ===============================
        private static void ValidateProviderCode(int providerCode)
        {
            if (providerCode < 1)
                throw new ArgumentOutOfRangeException(nameof(providerCode), "\"providerCode\" must be positive.");
        }

        private static void ValidateProviderKey(string providerKey)
        {
            if (string.IsNullOrWhiteSpace(providerKey))
                throw new ArgumentException("\"providerKey\" cannot be null or empty.", nameof(providerKey));
            if (providerKey.Trim().Length > MaxProviderKeyLength)
                throw new ArgumentException($"\"providerKey\" length must be at most {MaxProviderKeyLength}.", nameof(providerKey));
            if (providerKey != providerKey.ToLowerInvariant())
                throw new ArgumentException("\"providerKey\" must be lower case.", nameof(providerKey));
        }

        private static void ValidateProviderName(string providerName)
        {
            if (string.IsNullOrWhiteSpace(providerName))
                throw new ArgumentException("\"providerName\" cannot be null or empty.", nameof(providerName));
            if (providerName.Trim().Length > MaxProviderNameLength)
                throw new ArgumentException($"\"providerName\" length must be at most {MaxProviderNameLength}.", nameof(providerName));
        }

        private static void ValidateDescription(string? description)
        {
            if (description is not null && description.Trim().Length > MaxDescriptionLength)
                throw new ArgumentException($"\"description\" length must be at most {MaxDescriptionLength}.", nameof(description));
        }

        private static void ValidateProviderCategory(string providerCategory)
        {
            if (string.IsNullOrWhiteSpace(providerCategory))
                throw new ArgumentException("\"providerCategory\" cannot be null or empty.", nameof(providerCategory));
            if (providerCategory.Trim().Length > MaxProviderCategoryLength)
                throw new ArgumentException($"\"providerCategory\" length must be at most {MaxProviderCategoryLength}.", nameof(providerCategory));
        }

        private static void ValidateSortOrder(decimal sortOrder)
        {
            if(sortOrder < MinSortOrder || sortOrder > MaxSortOrder)
                throw new ArgumentOutOfRangeException(nameof(sortOrder), $"\"sortOrder\" must be between {MinSortOrder} and {MaxSortOrder} .");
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

        private void CopyProviderCodes(ProviderCodes codes)
        {
            if (codes._previous_ProviderCode != _ProviderCodes._previous_ProviderCode)
                _ProviderCodes._previous_ProviderCode = codes._previous_ProviderCode;
            if (codes._new_ProviderCode != _ProviderCodes._new_ProviderCode)
                _ProviderCodes._new_ProviderCode = codes._new_ProviderCode;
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





        // =============================== INHERITENCE ============================== \\

        // ============ EQUAL | SNAPSHOT
        public override bool Equals(object? obj)
            => obj is AccountAuthProvider other && Equals(other);

        public bool Equals(AccountAuthProvider? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }


        // ============ COMPARISON_KEY
        public bool ComparisonKeyEquals(object? obj)
            => obj is AccountAuthProvider other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(AccountAuthProvider? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }


        // ============ IDENTITY_KEY
        public bool IdentityKeyEquals(object? obj)
            => obj is AccountAuthProvider other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(AccountAuthProvider? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }




        // ============ OPERATORS
        public static bool operator ==(AccountAuthProvider? left, AccountAuthProvider? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(AccountAuthProvider? left, AccountAuthProvider? right)
            => !(left == right);




        // ============ GET_HASH_CODE
        public override int GetHashCode()
            => ToSnapshot().GetHashCode();

        public int GetHashCodeComparisonKey()
            => ToComparisonKey().GetHashCode();

        public int GetHashCodeIdentityKey()
            => ToIdentityKey().GetHashCode();



        // =============================== COMPARERS
        public static readonly IEqualityComparer<AccountAuthProvider> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<AccountAuthProvider> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<AccountAuthProvider> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // =============================== INHERITENCE ============================== \\
        private sealed class FullEqualityComparer : IEqualityComparer<AccountAuthProvider>
        {
            public bool Equals(AccountAuthProvider? left, AccountAuthProvider? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(AccountAuthProvider obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<AccountAuthProvider>
        {
            public bool Equals(AccountAuthProvider? left, AccountAuthProvider? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(AccountAuthProvider obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();
        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<AccountAuthProvider>
        {
            public bool Equals(AccountAuthProvider? left, AccountAuthProvider? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(AccountAuthProvider obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();

        }

    }

    #endregion

}
