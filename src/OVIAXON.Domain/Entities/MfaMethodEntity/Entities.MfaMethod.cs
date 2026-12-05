namespace OVIAXON.Domain.Entities
{


    #region ================================== MFA METHODS =====================================

    public sealed record MfaMethodComparisonKey(int MethodCode);

    public sealed record MfaMethodSnapshot(
        int MethodCode,
        string MethodKey,
        string MethodName,
        string MethodGroup,
        string? Description,
        string FactorType,
        decimal SortOrder,
        bool IsPhishingResistant,
        bool RequiresDevice,
        bool RequiresNetwork,
        bool IsEnabled,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        long? UpdatedByAccountId,
        byte[] RowVersion
    );

    public class MfaMethod
    {
        private const int MaxMethodKeyLength = 50;
        private const int MaxMethodNameLength = 255;
        private const int MaxMethodGroupLength = 30;
        private const int MaxDescriptionLength = 512;
        private const int MaxFactorTypeLength = 30;

        private static readonly HashSet<string> AllowedMethodGroups = new(StringComparer.Ordinal)
        {
            "knowledge",
            "possession",
            "inherence",
            "recovery"
        };

        private static readonly HashSet<string> AllowedFactorTypes = new(StringComparer.Ordinal)
        {
            "second_factor",
            "step_up",
            "recovery"
        };

        private int _method_code;
        private string _method_key;
        private string _method_name;
        private string _method_group;
        private string? _description;
        private string _factor_type;
        private decimal _sort_order;
        private bool _is_phishing_resistant;
        private bool _requires_device;
        private bool _requires_network;
        private bool _is_enabled;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;
        private byte[] _row_version;

        public int MethodCode { get => _method_code; private set => _method_code = value; }
        public string MethodKey { get => _method_key; private set => _method_key = value; }
        public string MethodName { get => _method_name; private set => _method_name = value; }
        public string MethodGroup { get => _method_group; private set => _method_group = value; }
        public string? Description { get => _description; private set => _description = value; }
        public string FactorType { get => _factor_type; private set => _factor_type = value; }
        public decimal SortOrder { get => _sort_order; private set => _sort_order = value; }
        public bool IsPhishingResistant { get => _is_phishing_resistant; private set => _is_phishing_resistant = value; }
        public bool RequiresDevice { get => _requires_device; private set => _requires_device = value; }
        public bool RequiresNetwork { get => _requires_network; private set => _requires_network = value; }
        public bool IsEnabled { get => _is_enabled; private set => _is_enabled = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public MfaMethod(MfaMethod other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"MFA Method\" cannot be null.");

            _method_code = other._method_code;
            _method_key = other._method_key;
            _method_name = other._method_name;
            _method_group = other._method_group;
            _description = other._description;
            _factor_type = other._factor_type;
            _sort_order = other._sort_order;
            _is_phishing_resistant = other._is_phishing_resistant;
            _requires_device = other._requires_device;
            _requires_network = other._requires_network;
            _is_enabled = other._is_enabled;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _updated_by_account_id = other._updated_by_account_id;
            _row_version = other._row_version;
        }

        private MfaMethod(int methodCode, string methodKey, string methodName, string methodGroup, string? description, string factorType, decimal sortOrder, bool isPhishingResistant, bool requiresDevice, bool requiresNetwork, bool isEnabled, DateTime createdAt, DateTime updatedAt, long? updatedByAccountId, byte[] rowVersion)
        {
            ValidateCore(methodCode, methodKey, methodName, methodGroup, description, factorType);

            if (sortOrder < 0)
                throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative.");
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (updatedByAccountId is not null && updatedByAccountId < 1)
                throw new ArgumentOutOfRangeException(nameof(updatedByAccountId), "\"updated by account id\" must be positive.");
            if (rowVersion is null)
                throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");

            _method_code = methodCode;
            _method_key = NormalizeMethodKey(methodKey);
            _method_name = methodName.Trim();
            _method_group = methodGroup.Trim();
            _description = NormalizeNullableText(description);
            _factor_type = factorType.Trim();
            _sort_order = sortOrder;
            _is_phishing_resistant = isPhishingResistant;
            _requires_device = requiresDevice;
            _requires_network = requiresNetwork;
            _is_enabled = isEnabled;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
            _row_version = rowVersion;
        }

        private MfaMethod(int methodCode, string methodKey, string methodName, string methodGroup, string? description, string factorType, decimal sortOrder, bool isPhishingResistant, bool requiresDevice, bool requiresNetwork, bool isEnabled, DateTime updateTime)
        {
            ValidateCore(methodCode, methodKey, methodName, methodGroup, description, factorType);

            if (sortOrder < 0)
                throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative.");

            _method_code = methodCode;
            _method_key = NormalizeMethodKey(methodKey);
            _method_name = methodName.Trim();
            _method_group = methodGroup.Trim();
            _description = NormalizeNullableText(description);
            _factor_type = factorType.Trim();
            _sort_order = sortOrder;
            _is_phishing_resistant = isPhishingResistant;
            _requires_device = requiresDevice;
            _requires_network = requiresNetwork;
            _is_enabled = isEnabled;
            _created_at = updateTime;
            _updated_at = updateTime;
        }

        public static MfaMethod Create(
            int methodCode,
            string methodKey,
            string methodName,
            string methodGroup,
            string factorType,
            DateTime updateTime,
            string? description = null,
            decimal sortOrder = 0,
            bool isPhishingResistant = false,
            bool requiresDevice = false,
            bool requiresNetwork = false,
            bool isEnabled = true,
            long? updatedByAccountId = null)
        {
            ValidateUtcNow(updateTime);
            ValidateCore(methodCode, methodKey, methodName, methodGroup, description, factorType);

            if (sortOrder < 0)
                throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative.");

            return new MfaMethod(methodCode, methodKey, methodName, methodGroup, description, factorType, sortOrder, isPhishingResistant, requiresDevice, requiresNetwork, isEnabled, updateTime)
            {
                _updated_by_account_id = updatedByAccountId
            };
        }

        public static MfaMethod ReconstituteFromDB(
            int methodCode,
            string methodKey,
            string methodName,
            string methodGroup,
            string? description,
            string factorType,
            decimal sortOrder,
            bool isPhishingResistant,
            bool requiresDevice,
            bool requiresNetwork,
            bool isEnabled,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId,
            byte[] rowVersion)
            => new MfaMethod(methodCode, methodKey, methodName, methodGroup, description, factorType, sortOrder, isPhishingResistant, requiresDevice, requiresNetwork, isEnabled, createdAt, updatedAt, updatedByAccountId, rowVersion);

        public MfaMethodSnapshot ToSnapshot()
            => new MfaMethodSnapshot(_method_code, _method_key, _method_name, _method_group, _description, _factor_type, _sort_order, _is_phishing_resistant, _requires_device, _requires_network, _is_enabled, _created_at, _updated_at, _updated_by_account_id, _row_version);

        public MfaMethodComparisonKey ToComparisonKey() => new MfaMethodComparisonKey(_method_code);

        public void ChangeMethodKey(string methodKey, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (string.IsNullOrWhiteSpace(methodKey))
                throw new ArgumentException("\"method key\" is required.", nameof(methodKey));
            if (methodKey.Length > MaxMethodKeyLength)
                throw new InvalidOperationException($"Maximum \"method key\" Length is {MaxMethodKeyLength} characters.");
            if (methodKey != methodKey.ToLowerInvariant())
                throw new InvalidOperationException("\"method key\" must be lowercase.");

            methodKey = methodKey.Trim();
            if (_method_key == methodKey)
                return;

            _method_key = methodKey;
            _updated_at = updateTime;
        }

        public void ChangeMethodName(string methodName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (string.IsNullOrWhiteSpace(methodName))
                throw new ArgumentException("\"method name\" is required.", nameof(methodName));
            if (methodName.Length > MaxMethodNameLength)
                throw new InvalidOperationException($"Maximum \"method name\" Length is {MaxMethodNameLength} characters.");

            methodName = methodName.Trim();
            if (_method_name == methodName)
                return;

            _method_name = methodName;
            _updated_at = updateTime;
        }

        public void ChangeMethodGroup(string methodGroup, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateMethodGroup(methodGroup);

            methodGroup = methodGroup.Trim();
            if (_method_group == methodGroup)
                return;

            _method_group = methodGroup;
            _updated_at = updateTime;
        }

        public void ChangeFactorType(string factorType, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateFactorType(factorType);

            factorType = factorType.Trim();
            if (_factor_type == factorType)
                return;

            _factor_type = factorType;
            _updated_at = updateTime;
        }

        public void ChangeDescription(string? description, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (description is not null && description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters.");

            description = NormalizeNullableText(description);
            if (_description == description)
                return;

            _description = description;
            _updated_at = updateTime;
        }

        public void ChangeSortOrder(decimal sortOrder, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (sortOrder < 0)
                throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative.");
            if (_sort_order == sortOrder)
                return;

            _sort_order = sortOrder;
            _updated_at = updateTime;
        }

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

        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }

        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;

        private static void ValidateCore(int methodCode, string methodKey, string methodName, string methodGroup, string? description, string factorType)
        {
            if (methodCode < 0)
                throw new ArgumentOutOfRangeException(nameof(methodCode), "\"method code\" must be non-negative.");
            if (string.IsNullOrWhiteSpace(methodKey))
                throw new ArgumentException("\"method key\" is required.", nameof(methodKey));
            if (methodKey.Length > MaxMethodKeyLength)
                throw new InvalidOperationException($"Maximum \"method key\" Length is {MaxMethodKeyLength} characters.");
            if (methodKey != methodKey.ToLowerInvariant())
                throw new InvalidOperationException("\"method key\" must be lowercase.");
            if (string.IsNullOrWhiteSpace(methodName))
                throw new ArgumentException("\"method name\" is required.", nameof(methodName));
            if (methodName.Length > MaxMethodNameLength)
                throw new InvalidOperationException($"Maximum \"method name\" Length is {MaxMethodNameLength} characters.");
            ValidateMethodGroup(methodGroup);
            ValidateFactorType(factorType);
            if (description is not null && description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters.");
        }

        private static void ValidateMethodGroup(string methodGroup)
        {
            if (string.IsNullOrWhiteSpace(methodGroup))
                throw new ArgumentException("\"method group\" is required.", nameof(methodGroup));
            if (methodGroup.Length > MaxMethodGroupLength)
                throw new InvalidOperationException($"Maximum \"method group\" Length is {MaxMethodGroupLength} characters.");
            if (!AllowedMethodGroups.Contains(methodGroup.Trim()))
                throw new ArgumentOutOfRangeException(nameof(methodGroup), "\"method group\" is not valid.");
        }

        private static void ValidateFactorType(string factorType)
        {
            if (string.IsNullOrWhiteSpace(factorType))
                throw new ArgumentException("\"factor type\" is required.", nameof(factorType));
            if (factorType.Length > MaxFactorTypeLength)
                throw new InvalidOperationException($"Maximum \"factor type\" Length is {MaxFactorTypeLength} characters.");
            if (!AllowedFactorTypes.Contains(factorType.Trim()))
                throw new ArgumentOutOfRangeException(nameof(factorType), "\"factor type\" is not valid.");
        }

        private static string NormalizeMethodKey(string methodKey)
        {
            return methodKey.Trim().ToLowerInvariant();
        }

        private static string? NormalizeNullableText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return value.Trim();
        }

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is MfaMethod mfaMethod && Equals(mfaMethod);

        public bool Equals(MfaMethod? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;

            return _method_code == other._method_code
                && _method_key == other._method_key
                && _method_name == other._method_name
                && _method_group == other._method_group
                && _description == other._description
                && _factor_type == other._factor_type
                && _sort_order == other._sort_order
                && _is_phishing_resistant == other._is_phishing_resistant
                && _requires_device == other._requires_device
                && _requires_network == other._requires_network
                && _is_enabled == other._is_enabled
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _updated_by_account_id == other._updated_by_account_id
                && SequenceEqual(_row_version, other._row_version);
        }

        public static bool Equals(MfaMethod? left, MfaMethod? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public bool ComparisonKeyEquals(object? obj) => obj is MfaMethod mfaMethod && ComparisonKeyEquals(mfaMethod);
        public bool ComparisonKeyEquals(MfaMethod? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;
            return _method_code == other._method_code;
        }

        public static bool ComparisonKeyEquals(MfaMethod? left, MfaMethod? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._method_code == right._method_code;
        }

        public static bool operator ==(MfaMethod? left, MfaMethod? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return Equals(left, right);
        }

        public static bool operator !=(MfaMethod? left, MfaMethod? right) => !(left == right);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_method_code);
            hash.Add(_method_key);
            hash.Add(_method_name);
            hash.Add(_method_group);
            hash.Add(_description);
            hash.Add(_factor_type);
            hash.Add(_sort_order);
            hash.Add(_is_phishing_resistant);
            hash.Add(_requires_device);
            hash.Add(_requires_network);
            hash.Add(_is_enabled);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_updated_by_account_id);
            hash.AddBytes(_row_version);
            return hash.ToHashCode();
        }

        public static int GetHashCode(MfaMethod obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._method_code);
            hash.Add(obj._method_key);
            hash.Add(obj._method_name);
            hash.Add(obj._method_group);
            hash.Add(obj._description);
            hash.Add(obj._factor_type);
            hash.Add(obj._sort_order);
            hash.Add(obj._is_phishing_resistant);
            hash.Add(obj._requires_device);
            hash.Add(obj._requires_network);
            hash.Add(obj._is_enabled);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._updated_by_account_id);
            hash.AddBytes(obj._row_version);
            return hash.ToHashCode();
        }

        public int GetHashCodeComparisonKey() => _method_code.GetHashCode();
        public static int ComparisonKeyGetHashCode(MfaMethod obj) => obj._method_code.GetHashCode();

        public static readonly IEqualityComparer<MfaMethod> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<MfaMethod> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();

        private sealed class FullEqualityComparer : IEqualityComparer<MfaMethod>
        {
            public bool Equals(MfaMethod? left, MfaMethod? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.Equals(right);
            }

            public int GetHashCode(MfaMethod obj) => obj?.GetHashCode() ?? 0;
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<MfaMethod>
        {
            public bool Equals(MfaMethod? left, MfaMethod? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left._method_code == right._method_code;
            }

            public int GetHashCode(MfaMethod obj) => obj._method_code.GetHashCode();
        }

        public static bool SequenceEqual(byte[]? x, byte[]? y)
        {
            if (ReferenceEquals(x, y))
                return true;
            if (x is null || y is null)
                return false;
            return x.AsSpan().SequenceEqual(y);
        }
    
    }

    #endregion


}
