namespace OVIAXON.Domain.Entities
{

    public sealed record EntityIdentityKey
    {

        // =============================== ENTITY IDENTITY KEY FIELDS ===============================
        private long _entity_code;


        // =============================== PROPERTIES ===============================
        public long EntityCode { get => _entity_code; private set => _entity_code = value; }


        // =============================== CONSTRUCTOR ===============================
        public EntityIdentityKey(long entityCode)
        {
            _entity_code = entityCode;
        }


        // ====================================== INHERITENCE =========================================
        public bool Equals(EntityIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _entity_code == other._entity_code;
        }

        public static bool Equals(EntityIdentityKey? left, EntityIdentityKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._entity_code == right._entity_code;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_entity_code);
        }

        public static int GetHashCode(EntityIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._entity_code);
        }

    }

    public sealed record EntityComparisonKey
    {

        // =============================== ENTITY COMPARISON KEY FIELDS ===============================
        private string _entity_name;


        // =============================== PROPERTIES ===============================
        public string EntityName { get => _entity_name; private set => _entity_name = value; }


        // =============================== CONSTRUCTOR ===============================
        public EntityComparisonKey(string entityName)
        {
            _entity_name = entityName;
        }


        // ====================================== INHERITENCE =========================================
        public bool Equals(EntityComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return string.Equals(_entity_name, other._entity_name, StringComparison.OrdinalIgnoreCase);
        }

        public static bool Equals(EntityComparisonKey? left, EntityComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return string.Equals(left._entity_name, right._entity_name, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return string.GetHashCode(_entity_name ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

        public static int GetHashCode(EntityComparisonKey obj)
        {
            if (obj is null)
                return 0;

            return string.GetHashCode(obj._entity_name ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

    }

    public sealed record EntitySnapshot
    {

        // =============================== ENTITY SNAPSHOT FIELDS ===============================
        private long _entity_code;
        private string _entity_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;


        // =============================== PROPERTIES ===============================
        public long EntityCode { get => _entity_code; private set => _entity_code = value; }
        public string EntityName { get => _entity_name; private set => _entity_name = value; }
        public string Description { get => _description; private set => _description = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }



        // =============================== CONSTRUCTOR ===============================
        public EntitySnapshot(
            long entityCode,
            string entityName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            _entity_code = entityCode;
            _entity_name = entityName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(EntitySnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _entity_code == other._entity_code
                && string.Equals(_entity_name, other._entity_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_description, other._description, StringComparison.OrdinalIgnoreCase)
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _updated_by_account_id == other._updated_by_account_id;
        }

        public static bool Equals(EntitySnapshot? left, EntitySnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._entity_code == right._entity_code
                && string.Equals(left._entity_name, right._entity_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._description, right._description, StringComparison.OrdinalIgnoreCase)
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._updated_by_account_id == right._updated_by_account_id;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_entity_code);
            hash.Add(_entity_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(_description, StringComparer.OrdinalIgnoreCase);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_updated_by_account_id);
            return hash.ToHashCode();
        }

        public static int GetHashCode(EntitySnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._entity_code);
            hash.Add(obj._entity_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._description, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._updated_by_account_id);
            return hash.ToHashCode();
        }

    }

    public class Entity : IEquatable<Entity>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxEntityNameLength = 255;
        private const int MaxDescriptionLength = 512;


        // =============================== ENTITY FIELDS ===============================
        private long _entity_code;
        private string _entity_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;


        // =================================== SPECIAL FIELDS =========================================
        private struct EntityCodes
        {
            public long _previous_EntityCode;
            public long _new_EntityCode;
        }

        private EntityCodes _EntityCodes;



        // =============================== PROPERTIES ===============================
        public long EntityCode { get => _entity_code; private set => _entity_code = value; }
        public string EntityName { get => _entity_name; private set => _entity_name = value; }
        public string Description { get => _description; private set => _description = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }


        public long PreviousEntityCode { get => _EntityCodes._previous_EntityCode; private set => _EntityCodes._previous_EntityCode = value; }
        public long NewEntityCode { get => _EntityCodes._new_EntityCode; private set => _EntityCodes._new_EntityCode = value; }




        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public Entity(Entity other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"Entity\" cannot be null.");

            _entity_code = other._entity_code;
            _entity_name = other._entity_name;
            _description = other._description;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _updated_by_account_id = other._updated_by_account_id;
            CopyEntityCodes(other._EntityCodes);
        }



        // =========== DE/HYDRATION CONSTRUCTOR =================
        private Entity(
            long entityCode,
            string entityName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {

            ValidateEntityCode(entityCode);
            ValidateEntityName(entityName);
            ValidateDescription(description);
            ValidateTimestamps(createdAt, updatedAt);
            ValidateUpdatedByAccountId(updatedByAccountId);

            _entity_code = entityCode;
            _entity_name = TrimText(entityName);
            _description = TrimText(description);
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }



        // =========== CREATION FACTORY CONSTRUCTOR =================
        private Entity(
            long entityCode,
            string entityName,
            string description,
            DateTime createdAt,
            DateTime updatedAt)
        {
            _entity_code = entityCode;
            _entity_name = entityName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
        }



        // =============================== CREATION FACTORY ===============================
        public static Entity Create(
            long entityCode,
            string entityName,
            string description,
            DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateEntityCode(entityCode);
            ValidateEntityName(entityName);
            ValidateDescription(description);

            var normalizedEntityName = TrimText(entityName);
            var normalizedDescription = TrimText(description);

            return new Entity(
                entityCode,
                normalizedEntityName,
                normalizedDescription,
                updateTime,
                updateTime);
        }



        // =============================== FROM DATABASE FACTORY ===============================
        public static Entity ReconstituteFromDB(
            long entityCode,
            string entityName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            return new Entity(
                entityCode,
                entityName,
                description,
                createdAt,
                updatedAt,
                updatedByAccountId);
        }




        // =============================== SNAPSHOT ===============================
        public EntitySnapshot ToSnapshot()
        {
            return new EntitySnapshot(
                _entity_code,
                _entity_name,
                _description,
                _created_at,
                _updated_at,
                _updated_by_account_id);
        }



        // =============================== COMPARISON KEY ===============================
        public EntityComparisonKey ToComparisonKey()
        {
            return new EntityComparisonKey(_entity_name);
        }



        // =============================== IDENTITY KEY ===============================
        public EntityIdentityKey ToIdentityKey()
        {
            return new EntityIdentityKey(_entity_code);
        }




        // =============================== EntityCode MIGRATION SUPPORT ===============================
        public void GiveAlternativeEntityCode_DbMigrationCaseOnly(long entityCode)
        {
            ValidateEntityCode(entityCode);
            _EntityCodes._previous_EntityCode = _entity_code;
            _EntityCodes._new_EntityCode = entityCode;
        }

        public bool ApplyNewEntityCode()
        {
            if (_EntityCodes._new_EntityCode > 0)
            {
                _entity_code = _EntityCodes._new_EntityCode;
                return true;
            }

            return false;
        }

        public bool ReturnOldEntityCode()
        {
            if (_EntityCodes._previous_EntityCode > 0)
            {
                _entity_code = _EntityCodes._previous_EntityCode;
                return true;
            }

            return false;
        }




        // =============================== ENTITY BUSINESS ===============================
        public void ChangeEntityName(string entityName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateEntityName(entityName);

            var normalized = TrimText(entityName);
            if (string.Equals(_entity_name, normalized, StringComparison.OrdinalIgnoreCase))
                return;

            _entity_name = normalized;
            _updated_at = updateTime;
        }

        public void ChangeDescription(string description, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateDescription(description);

            var normalized = TrimText(description);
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
        private static void ValidateEntityCode(long entityCode)
        {
            if (entityCode < 1)
                throw new ArgumentOutOfRangeException(nameof(entityCode), "\"EntityCode\" must be positive.");
        }

        private static void ValidateEntityName(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName))
                throw new ArgumentException("\"entityName\" cannot be null or empty.", nameof(entityName));

            if (entityName.Trim().Length > MaxEntityNameLength)
                throw new ArgumentException("\"entityName\" length must be at most " + MaxEntityNameLength + ".", nameof(entityName));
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

        private void CopyEntityCodes(EntityCodes values)
        {
            if (values._previous_EntityCode != _EntityCodes._previous_EntityCode)
                _EntityCodes._previous_EntityCode = values._previous_EntityCode;
            if (values._new_EntityCode != _EntityCodes._new_EntityCode)
                _EntityCodes._new_EntityCode = values._new_EntityCode;
        }

        // ================================ NORMALIZATION 
        private static string TrimText(string text)
            => text.Trim();




        //=============================== INHERITENCE ==============================\\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>

        // FULL EQUALITY (ALL FIELDS)
        public override bool Equals(object? obj)
            => obj is Entity other && Equals(other);

        public bool Equals(Entity? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }



        // COMPARISON KEY
        public bool ComparisonKeyEquals(object? obj)
            => obj is Entity other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(Entity? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }


        // IDENTITY EQUALITY
        public bool IdentityKeyEquals(object? obj)
            => obj is Entity other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(Entity? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }



        // ================================= OPERATORS
        public static bool operator ==(Entity? left, Entity? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(Entity? left, Entity? right)
            => !(left == right);



        // ================================= HASH CODE
        public override int GetHashCode()
            => ToSnapshot().GetHashCode();

        public int GetHashCodeComparisonKey()
            => ToComparisonKey().GetHashCode();

        public int GetHashCodeIdentityKey()
            => ToIdentityKey().GetHashCode();



        // ================================ COMPARERS
        public static readonly IEqualityComparer<Entity> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<Entity> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<Entity> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // ================================= COMPARER CLASSES ======================================================
        private sealed class FullEqualityComparer : IEqualityComparer<Entity>
        {
            public bool Equals(Entity? left, Entity? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(Entity obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Entity>
        {
            public bool Equals(Entity? left, Entity? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(Entity obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();
        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<Entity>
        {
            public bool Equals(Entity? left, Entity? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(Entity obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();
        }

    }

}
