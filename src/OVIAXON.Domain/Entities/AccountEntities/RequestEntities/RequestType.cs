namespace OVIAXON.Domain.Entities
{

    public sealed record RequestTypeIdentityKey
    {
        // =============================== REQUESTTYPE IDENTITY KEY FIELDS ===============================
        private long _type_code;


        // =============================== PROPERTIES ===============================
        public long TypeCode { get => _type_code; private set => _type_code = value; }


        // =============================== CONSTRUCTOR ===============================
        public RequestTypeIdentityKey(long typeCode)
        {
            _type_code = typeCode;
        }


        // ====================================== INHERITENCE =========================================
        public bool Equals(RequestTypeIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _type_code == other._type_code;
        }

        public static bool Equals(RequestTypeIdentityKey? left, RequestTypeIdentityKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._type_code == right._type_code;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_type_code);
        }

        public static int GetHashCode(RequestTypeIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._type_code);
        }
    }

    public sealed record RequestTypeComparisonKey
    {
        // =============================== REQUESTTYPE COMPARISON KEY FIELDS ===============================
        private string _type_name;


        // =============================== PROPERTIES ===============================
        public string TypeName { get => _type_name; private set => _type_name = value; }


        // =============================== CONSTRUCTOR ===============================
        public RequestTypeComparisonKey(string typeName)
        {
            _type_name = typeName;
        }


        // ====================================== INHERITENCE =========================================
        public bool Equals(RequestTypeComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return string.Equals(_type_name, other._type_name, StringComparison.OrdinalIgnoreCase);
        }

        public static bool Equals(RequestTypeComparisonKey? left, RequestTypeComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return string.Equals(left._type_name, right._type_name, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return string.GetHashCode(_type_name ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

        public static int GetHashCode(RequestTypeComparisonKey obj)
        {
            if (obj is null)
                return 0;

            return string.GetHashCode(obj._type_name ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }
    }

    public sealed record RequestTypeSnapshot
    {

        // =============================== REQUESTTYPE SNAPSHOT FIELDS ===============================
        private long _type_code;
        private string _type_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;


        // =============================== PROPERTIES ===============================
        public long TypeCode { get => _type_code; private set => _type_code = value; }

        public string TypeName { get => _type_name; private set => _type_name = value; }

        public string Description { get => _description; private set => _description = value; }

        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }

        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }

        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }


        // =============================== CONSTRUCTOR ===============================
        public RequestTypeSnapshot(
            long typeCode,
            string typeName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            _type_code = typeCode;
            _type_name = typeName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }


        // ====================================== INHERITENCE =========================================
        public bool Equals(RequestTypeSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _type_code == other._type_code
                && string.Equals(_type_name, other._type_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_description, other._description, StringComparison.OrdinalIgnoreCase)
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _updated_by_account_id == other._updated_by_account_id;
        }

        public static bool Equals(RequestTypeSnapshot? left, RequestTypeSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._type_code == right._type_code
                && string.Equals(left._type_name, right._type_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._description, right._description, StringComparison.OrdinalIgnoreCase)
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._updated_by_account_id == right._updated_by_account_id;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_type_code);
            hash.Add(_type_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(_description, StringComparer.OrdinalIgnoreCase);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_updated_by_account_id);
            return hash.ToHashCode();
        }

        public static int GetHashCode(RequestTypeSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._type_code);
            hash.Add(obj._type_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._description, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._updated_by_account_id);
            return hash.ToHashCode();
        }
    }

    public class RequestType : IEquatable<RequestType>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxTypeNameLength = 255;
        private const int MaxDescriptionLength = 512;


        // =============================== REQUESTTYPE FIELDS ===============================
        private long _type_code;
        private string _type_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;


        // =================================== SPECIAL FIELDS =========================================
        private struct TypeCodes
        {
            public long _previous_TypeCode;
            public long _new_TypeCode;
        }

        private TypeCodes _TypeCodes;



        // =============================== PROPERTIES ===============================
        public long TypeCode { get => _type_code; private set => _type_code = value; }

        public string TypeName { get => _type_name; private set => _type_name = value; }

        public string Description { get => _description; private set => _description = value; }

        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }

        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }

        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }



        public long PreviousTypeCode { get => _TypeCodes._previous_TypeCode; private set => _TypeCodes._previous_TypeCode = value; }

        public long NewTypeCode { get => _TypeCodes._new_TypeCode; private set => _TypeCodes._new_TypeCode = value; }





        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public RequestType(RequestType other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"RequestType\" cannot be null.");

            _type_code = other._type_code;
            _type_name = other._type_name;
            _description = other._description;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _updated_by_account_id = other._updated_by_account_id;
            CopyTypeCodes(other._TypeCodes);
        }



        // =========== DE/HYDRATION CONSTRUCTOR =================
        private RequestType(
            long typeCode,
            string typeName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            ValidateTypeCode(typeCode);
            ValidateTypeName(typeName);
            ValidateDescription(description);
            ValidateTimestamps(createdAt, updatedAt);
            ValidateUpdatedByAccountId(updatedByAccountId);

            _type_code = typeCode;
            _type_name = TrimText(typeName)!;
            _description = TrimText(description)!;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }




        // =========== CREATION FACTORY CONSTRUCTOR =================
        private RequestType(
            long typeCode,
            string typeName,
            string description,
            DateTime createdAt,
            DateTime updatedAt)
        {
            _type_code = typeCode;
            _type_name = typeName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
        }




        // =============================== CREATION FACTORY ===============================
        public static RequestType Create(
            long typeCode,
            string typeName,
            string description,
            DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateTypeCode(typeCode);
            ValidateTypeName(typeName);
            ValidateDescription(description);

            var normalizedTypeName = TrimText(typeName)!;
            var normalizedDescription = TrimText(description)!;

            return new RequestType(
                typeCode,
                normalizedTypeName,
                normalizedDescription,
                updateTime,
                updateTime);
        }



        // =============================== FROM DATABASE FACTORY ===============================
        public static RequestType ReconstituteFromDB(
            long typeCode,
            string typeName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            return new RequestType(
                typeCode,
                typeName,
                description,
                createdAt,
                updatedAt,
                updatedByAccountId);
        }

        // =============================== SNAPSHOT ===============================
        public RequestTypeSnapshot ToSnapshot()
        {
            return new RequestTypeSnapshot(
                _type_code,
                _type_name,
                _description,
                _created_at,
                _updated_at,
                _updated_by_account_id);
        }



        // =============================== COMPARISON KEY ===============================
        public RequestTypeComparisonKey ToComparisonKey()
        {
            return new RequestTypeComparisonKey(_type_name);
        }



        // =============================== IDENTITY KEY ===============================
        public RequestTypeIdentityKey ToIdentityKey()
        {
            return new RequestTypeIdentityKey(_type_code);
        }




        // =============================== TypeCode MIGRATION SUPPORT ===============================
        public void GiveAlternativeTypeCode_DbMigrationCaseOnly(long typeCode)
        {
            ValidateTypeCode(typeCode);
            _TypeCodes._previous_TypeCode = _type_code;
            _TypeCodes._new_TypeCode = typeCode;
        }

        public bool ApplyNewTypeCode()
        {
            if (_TypeCodes._new_TypeCode > 0)
            {
                _type_code = _TypeCodes._new_TypeCode;
                return true;
            }

            return false;
        }

        public bool ReturnOldTypeCode()
        {
            if (_TypeCodes._previous_TypeCode > 0)
            {
                _type_code = _TypeCodes._previous_TypeCode;
                return true;
            }

            return false;
        }




        // =============================== REQUEST TYPE BUSINESS ===============================

        public void ChangeTypeName(string typeName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateTypeName(typeName);

            var normalized = TrimText(typeName)!;
            if (string.Equals(_type_name, normalized, StringComparison.OrdinalIgnoreCase))
                return;

            _type_name = normalized;
            _updated_at = updateTime;
        }

        public void ChangeDescription(string description, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateDescription(description);

            var normalized = TrimText(description)!;
            if (string.Equals(_description, normalized, StringComparison.OrdinalIgnoreCase))
                return;

            _description = normalized;
            _updated_at = updateTime;
        }

        public void SetUpdatedByAccountId(long? accountId, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateUpdatedByAccountId(accountId);

            if (_updated_by_account_id == accountId)
                return;

            _updated_by_account_id = accountId;
            _updated_at = updateTime;
        }

        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }





        // =============================== HELPERS ===============================
        private static void ValidateTypeCode(long typeCode)
        {
            if (typeCode < 1)
                throw new ArgumentOutOfRangeException(nameof(typeCode), "\"TypeCode\" must be positive.");
        }

        private static void ValidateTypeName(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("\"typeName\" cannot be null or empty.", nameof(typeName));

            if (typeName.Trim().Length > MaxTypeNameLength)
                throw new ArgumentException("\"typeName\" length must be at most " + MaxTypeNameLength + ".", nameof(typeName));
        }

        private static void ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("\"description\" cannot be null or empty.", nameof(description));

            if (description.Trim().Length > MaxDescriptionLength)
                throw new ArgumentException("\"description\" length must be at most " + MaxDescriptionLength + ".", nameof(description));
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

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }

        private void CopyTypeCodes(TypeCodes values)
        {
            if (values._previous_TypeCode != _TypeCodes._previous_TypeCode)
                _TypeCodes._previous_TypeCode = values._previous_TypeCode;
            if (values._new_TypeCode != _TypeCodes._new_TypeCode)
                _TypeCodes._new_TypeCode = values._new_TypeCode;
        }


        // ===================== NORMALIZATION =====================
        private static string TrimText(string text)
            => text.Trim();




        //=============================== INHERITENCE ==============================\\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>

        // FULL EQUALITY (ALL FIELDS)

        public override bool Equals(object? obj)
            => obj is RequestType other && Equals(other);

        public bool Equals(RequestType? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }


        // COMPARISON KEY EQUALITY
        public bool ComparisonKeyEquals(object? obj)
            => obj is RequestType other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(RequestType? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }


        // IDENTITY EQUALITY 
        public bool IdentityKeyEquals(object? obj)
            => obj is RequestType other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(RequestType? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }



        // ================================= OPERATORS
        public static bool operator ==(RequestType? left, RequestType? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(RequestType? left, RequestType? right)
            => !(left == right);



        // ================================= HASH CODE 
        public override int GetHashCode()
            => ToSnapshot().GetHashCode();

        public int GetHashCodeComparisonKey()
            => ToComparisonKey().GetHashCode();

        public int GetHashCodeIdentityKey()
            => ToIdentityKey().GetHashCode();




        // ================================ COMPARERS
        public static readonly IEqualityComparer<RequestType> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<RequestType> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<RequestType> IdentityKeyComparer = new IdentityKeyEqualityComparer();




        // ================================= COMPARER CLASSES ======================================================

        private sealed class FullEqualityComparer : IEqualityComparer<RequestType>
        {
            public bool Equals(RequestType? left, RequestType? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(RequestType obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<RequestType>
        {
            public bool Equals(RequestType? left, RequestType? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(RequestType obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();
        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<RequestType>
        {
            public bool Equals(RequestType? left, RequestType? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(RequestType obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();
        }
    }

}
