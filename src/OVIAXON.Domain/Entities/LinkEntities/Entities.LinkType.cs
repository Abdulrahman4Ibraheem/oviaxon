namespace OVIAXON.Domain.Entities
{


    #region ================================= LINK TYPES =================================
    public sealed record LinkTypeComparisonKey(long TypeCode);

    public sealed record LinkTypeSnapshot(
        long TypeCode,
        string TypeName,
        string Description,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        long? UpdatedByAccountId
    );

    public class LinkType
    {
        // =============================== CONSTS | LIMITS ===============================
        private const int MaxTypeNameLength = 255;
        private const int MaxDescriptionLength = 512;


        // =============================== LINK TYPE FIELDS ===============================

        // =============================== STATUS FLAGS ===============================
        // These mirror the intent of dbo.AccountFlags as bitkeys.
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


        // ================================ PROPERTIES =======================================
        public long TypeCode { get => _type_code; private set => _type_code = value; }
        public string TypeName { get => _type_name; private set => _type_name = value; }
        public string Description { get => _description; private set => _description = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }


        // =============================== CONSTRUCTORS ===============================
        // =========== FULL COPY CONSTRUCTOR =================
        public LinkType(LinkType linkType)
        {

            if (linkType is null)
                throw new ArgumentNullException(nameof(linkType), "\"Link Type\" cannot be null.");

            _type_code = linkType._type_code;
            _type_name = linkType._type_name;
            _description = linkType._description;
            _created_at = linkType._created_at;
            _updated_at = linkType._updated_at;
            _updated_by_account_id = linkType._updated_by_account_id;

        }


        // =========== DE/HYDRATION CONSTRUCTOR =================
        private LinkType(long typeCode, string typeName, string description,
            DateTime createdAt, DateTime updatedAt, long? updatedByAccountId)
        {

            if (typeCode < 1)
                throw new ArgumentOutOfRangeException(nameof(typeCode), "\"type code\" must be positive.");

            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("\"type name\" is required.", nameof(typeName));

            if (typeName.Length > MaxTypeNameLength)
                throw new InvalidOperationException($"Maximum \"type name\" Length is {MaxTypeNameLength} characters.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("\"description\" is required.", nameof(description));

            if (description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters.");

            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");

            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            if (updatedByAccountId is not null && updatedByAccountId < 1)
                throw new ArgumentOutOfRangeException(nameof(updatedByAccountId), "\"updated by account id\" must be positive.");


            _type_code = typeCode;
            _type_name = typeName.Trim();
            _description = description.Trim();
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;

        }


        // =============================== CREATION FACTORY CONSTRUCTOR ===============================
        private LinkType(long typeCode, string typeName, string description, DateTime updateTime)
        {
            _type_code = typeCode;
            _type_name = typeName.Trim();
            _description = description.Trim();
            _created_at = updateTime;
            _updated_at = updateTime;
        }


        // =============================== CREATION FACTORY ===============================
        public static LinkType Create(long typeCode, string typeName, string description, DateTime updateTime, long? updatedByAccountId = null)
        {
            ValidateUtcNow(updateTime);

            if (typeCode < 1)
                throw new ArgumentOutOfRangeException(nameof(typeCode), "\"type code\" must be positive.");
            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("\"type name\" is required.", nameof(typeName));
            if (typeName.Length > MaxTypeNameLength)
                throw new InvalidOperationException($"Maximum \"type name\" Length is {MaxTypeNameLength} characters.");
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("\"description\" is required.", nameof(description));
            if (description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters.");

            return new LinkType(typeCode, typeName, description, updateTime)
            {
                _updated_by_account_id = updatedByAccountId
            };

        }

        // =============================== FROM DATABASE FACTORY ===============================
        public static LinkType ReconstituteFromDB(long typeCode, string typeName, string description, DateTime createdAt, DateTime updatedAt, long? updatedByAccountId)
            => new LinkType(typeCode, typeName, description, createdAt, updatedAt, updatedByAccountId);


        // =============================== SNAPSHOT ===============================
        public LinkTypeSnapshot ToSnapshot()
            => new LinkTypeSnapshot(_type_code, _type_name, _description, _created_at,
                _updated_at, _updated_by_account_id);


        // =============================== TO COMPARISON KEY ===============================
        public LinkTypeComparisonKey ToComparisonKey()
            => new LinkTypeComparisonKey(_type_code);


        // =============================== ID | GUID MIGRATION SUPPORT ===============================

        public void GiveAlternativeTypeCode_DbImigrationCaseOnly(long typeCode)
        {
            if (typeCode < 1)
                throw new ArgumentOutOfRangeException(nameof(typeCode), "\"type code\" must be positive.");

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


        // =========== BUSSINES METHODS ===========
        public void ChangeTypeName(string typeName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("\"type name\" is required.", nameof(typeName));

            if (typeName.Length > MaxTypeNameLength)
                throw new InvalidOperationException($"Maximum \"type name\" Length is {MaxTypeNameLength} characters.");

            typeName = typeName.Trim();
            if (_type_name == typeName)
                return;

            _type_name = typeName;
            _updated_at = updateTime;
        }

        public void ChangeDescription(string description, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("\"description\" is required.", nameof(description));

            if (description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters.");

            description = description.Trim();
            if (_description == description)
                return;

            _description = description;
            _updated_at = updateTime;
        }

        public void ChangeUpdatedByAccountId(long? updatedByAccountId, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (updatedByAccountId is not null && updatedByAccountId < 1)
                throw new ArgumentOutOfRangeException(nameof(updatedByAccountId), "\"updated by account id\" must be positive.");

            if (_updated_by_account_id == updatedByAccountId)
                return;

            _updated_by_account_id = updatedByAccountId;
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



        // ====================================== HELPERS =========================================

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
            return obj is LinkType linkType && Equals(linkType);
        }

        public bool Equals(LinkType? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return this._type_code == other._type_code
                && this._type_name == other._type_name
                && this._description == other._description
                && this._created_at == other._created_at
                && this._updated_at == other._updated_at
                && this._updated_by_account_id == other._updated_by_account_id;
        }

        public static bool Equals(LinkType? left, LinkType? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._type_code == right._type_code
                && left._type_name == right._type_name
                && left._description == right._description
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._updated_by_account_id == right._updated_by_account_id;

        }



        public bool ComparisonKeyEquals(object? obj)
        {
            return obj is LinkType linkType && ComparisonKeyEquals(linkType);
        }

        public bool ComparisonKeyEquals(LinkType? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return this._type_code == other._type_code;
        }

        public static bool ComparisonKeyEquals(LinkType? left, LinkType? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._type_code == right._type_code;
        }



        // ================= OPERATORS

        public static bool operator ==(LinkType? left, LinkType? right)
        {
            if (left is null && right is null)
                return true;

            if (left is null || right is null)
                return false;

            return Equals(left, right);
        }

        public static bool operator !=(LinkType? left, LinkType? right)
        {
            return !(left == right);
        }




        // ================= HASH CODE 
        public override int GetHashCode()
        {

            var hash = new HashCode();

            hash.Add(_type_code);
            hash.Add(_type_name);
            hash.Add(_description);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_updated_by_account_id);

            return hash.ToHashCode();
        }

        public static int GetHashCode(LinkType obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();

            hash.Add(obj._type_code);
            hash.Add(obj._type_name);
            hash.Add(obj._description);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._updated_by_account_id);

            return hash.ToHashCode();

        }


        public int GetHashCodeComparisonKey()
        {
            return _type_code.GetHashCode();
        }

        public static int ComparisonKeyGetHashCode(LinkType obj)
        {
            return obj._type_code.GetHashCode();
        }



        // ================================ 

        public static readonly IEqualityComparer<LinkType> FullComparer = new FullEqualityComparer();

        public static readonly IEqualityComparer<LinkType> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();


        // ======================================================
        // NESTED COMPARER CLASSES
        // ======================================================

        private sealed class FullEqualityComparer : IEqualityComparer<LinkType>
        {
            public bool Equals(LinkType? left, LinkType? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left._type_code == right._type_code
                    && left._type_name == right._type_name
                    && left._description == right._description
                    && left._created_at == right._created_at
                    && left._updated_at == right._updated_at
                    && left._updated_by_account_id == right._updated_by_account_id;

            }

            public int GetHashCode(LinkType obj)
            {
                if (obj is null)
                    return 0;

                var hash = new HashCode();

                hash.Add(obj._type_code);
                hash.Add(obj._type_name);
                hash.Add(obj._description);
                hash.Add(obj._created_at);
                hash.Add(obj._updated_at);
                hash.Add(obj._updated_by_account_id);

                return hash.ToHashCode();

            }


        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<LinkType>
        {
            public bool Equals(LinkType? left, LinkType? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left._type_code == right._type_code;
            }

            public int GetHashCode(LinkType obj)
            {
                return obj._type_code.GetHashCode();
            }

        }

    }


    #endregion


}
