namespace OVIAXON.Domain.Entities
{


    #region ================================== CONSENT STATUSES =====================================

    public sealed record ConsentStatusComparisonKey(long StatusCode);

    public sealed record ConsentStatusSnapshot(
        long StatusCode,
        string StatusName,
        string Description,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        long? UpdatedByAccountId
    );

    public class ConsentStatus
    {
        private const int MaxStatusNameLength = 255;
        private const int MaxDescriptionLength = 512;

        private long _status_code;
        private string _status_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;

        public long StatusCode { get => _status_code; private set => _status_code = value; }
        public string StatusName { get => _status_name; private set => _status_name = value; }
        public string Description { get => _description; private set => _description = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }

        public ConsentStatus(ConsentStatus other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"Consent Status\" cannot be null.");

            _status_code = other._status_code;
            _status_name = other._status_name;
            _description = other._description;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _updated_by_account_id = other._updated_by_account_id;
        }

        private ConsentStatus(long statusCode, string statusName, string description, DateTime createdAt, DateTime updatedAt, long? updatedByAccountId)
        {
            if (statusCode < 1)
                throw new ArgumentOutOfRangeException(nameof(statusCode), "\"status code\" must be positive.");

            if (string.IsNullOrWhiteSpace(statusName))
                throw new ArgumentException("\"status name\" is required.", nameof(statusName));
            if (statusName.Length > MaxStatusNameLength)
                throw new InvalidOperationException($"Maximum \"status name\" Length is {MaxStatusNameLength} characters.");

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

            _status_code = statusCode;
            _status_name = statusName.Trim();
            _description = description.Trim();
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }

        private ConsentStatus(long statusCode, string statusName, string description, DateTime updateTime)
        {
            _status_code = statusCode;
            _status_name = statusName.Trim();
            _description = description.Trim();
            _created_at = updateTime;
            _updated_at = updateTime;
        }

        public static ConsentStatus Create(long statusCode, string statusName, string description, DateTime updateTime, long? updatedByAccountId = null)
        {
            ValidateUtcNow(updateTime);

            if (statusCode < 1)
                throw new ArgumentOutOfRangeException(nameof(statusCode), "\"status code\" must be positive.");
            if (string.IsNullOrWhiteSpace(statusName))
                throw new ArgumentException("\"status name\" is required.", nameof(statusName));
            if (statusName.Length > MaxStatusNameLength)
                throw new InvalidOperationException($"Maximum \"status name\" Length is {MaxStatusNameLength} characters.");
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("\"description\" is required.", nameof(description));
            if (description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters.");

            return new ConsentStatus(statusCode, statusName, description, updateTime)
            {
                _updated_by_account_id = updatedByAccountId
            };
        }

        public static ConsentStatus ReconstituteFromDB(long statusCode, string statusName, string description, DateTime createdAt, DateTime updatedAt, long? updatedByAccountId)
            => new ConsentStatus(statusCode, statusName, description, createdAt, updatedAt, updatedByAccountId);

        public ConsentStatusSnapshot ToSnapshot()
            => new ConsentStatusSnapshot(_status_code, _status_name, _description, _created_at, _updated_at, _updated_by_account_id);

        public ConsentStatusComparisonKey ToComparisonKey() => new ConsentStatusComparisonKey(_status_code);

        public void ChangeStatusName(string statusName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (string.IsNullOrWhiteSpace(statusName))
                throw new ArgumentException("\"status name\" is required.", nameof(statusName));
            if (statusName.Length > MaxStatusNameLength)
                throw new InvalidOperationException($"Maximum \"status name\" Length is {MaxStatusNameLength} characters.");

            statusName = statusName.Trim();
            if (_status_name == statusName)
                return;

            _status_name = statusName;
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

        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }

        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is ConsentStatus consentStatus && Equals(consentStatus);

        public bool Equals(ConsentStatus? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;

            return _status_code == other._status_code
                && _status_name == other._status_name
                && _description == other._description
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _updated_by_account_id == other._updated_by_account_id;
        }

        public static bool Equals(ConsentStatus? left, ConsentStatus? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public bool ComparisonKeyEquals(object? obj) => obj is ConsentStatus consentStatus && ComparisonKeyEquals(consentStatus);

        public bool ComparisonKeyEquals(ConsentStatus? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;
            return _status_code == other._status_code;
        }

        public static bool ComparisonKeyEquals(ConsentStatus? left, ConsentStatus? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._status_code == right._status_code;
        }

        public static bool operator ==(ConsentStatus? left, ConsentStatus? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return Equals(left, right);
        }

        public static bool operator !=(ConsentStatus? left, ConsentStatus? right) => !(left == right);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_status_code);
            hash.Add(_status_name);
            hash.Add(_description);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_updated_by_account_id);
            return hash.ToHashCode();
        }

        public static int GetHashCode(ConsentStatus obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._status_code);
            hash.Add(obj._status_name);
            hash.Add(obj._description);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._updated_by_account_id);
            return hash.ToHashCode();
        }

        public int GetHashCodeComparisonKey() => _status_code.GetHashCode();
        public static int ComparisonKeyGetHashCode(ConsentStatus obj) => obj._status_code.GetHashCode();

        public static readonly IEqualityComparer<ConsentStatus> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<ConsentStatus> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();

        private sealed class FullEqualityComparer : IEqualityComparer<ConsentStatus>
        {
            public bool Equals(ConsentStatus? left, ConsentStatus? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.Equals(right);
            }

            public int GetHashCode(ConsentStatus obj) => obj?.GetHashCode() ?? 0;
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<ConsentStatus>
        {
            public bool Equals(ConsentStatus? left, ConsentStatus? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left._status_code == right._status_code;
            }

            public int GetHashCode(ConsentStatus obj) => obj._status_code.GetHashCode();
        }
    }

    #endregion


}
