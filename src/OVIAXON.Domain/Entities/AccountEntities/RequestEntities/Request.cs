namespace OVIAXON.Domain.Entities
{

    public sealed record RequestIdentityKey
    {

        // =============================== REQUEST IDENTITY KEY FIELDS ===============================
        private long _request_code;


        // =============================== PROPERTIES ===============================
        public long RequestCode { get => _request_code; private set => _request_code = value; }



        // =============================== CONSTRUCTOR ===============================
        public RequestIdentityKey(long requestCode)
        {
            _request_code = requestCode;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(RequestIdentityKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _request_code == other._request_code;
        }

        public static bool Equals(RequestIdentityKey? left, RequestIdentityKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._request_code == right._request_code;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_request_code);
        }

        public static int GetHashCode(RequestIdentityKey obj)
        {
            if (obj is null)
                return 0;

            return HashCode.Combine(obj._request_code);
        }
    }

    public sealed record RequestComparisonKey
    {

        // =============================== REQUEST COMPARISON KEY FIELDS ===============================
        private string _request_name;


        // =============================== PROPERTIES ===============================
        public string RequestName { get => _request_name; private set => _request_name = value; }



        // =============================== CONSTRUCTOR ===============================
        public RequestComparisonKey(string requestName)
        {
            _request_name = requestName;
        }

        // ====================================== INHERITENCE =========================================
        public bool Equals(RequestComparisonKey? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return string.Equals(_request_name, other._request_name, StringComparison.OrdinalIgnoreCase);
        }

        public static bool Equals(RequestComparisonKey? left, RequestComparisonKey? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return string.Equals(left._request_name, right._request_name, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return string.GetHashCode(_request_name ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

        public static int GetHashCode(RequestComparisonKey obj)
        {
            if (obj is null)
                return 0;

            return string.GetHashCode(obj._request_name ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

    }

    public sealed record RequestSnapshot
    {

        // =============================== REQUEST SNAPSHOT FIELDS ===============================
        private long _request_code;
        private string _request_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;


        // =============================== PROPERTIES ===============================
        public long RequestCode { get => _request_code; private set => _request_code = value; }
        public string RequestName { get => _request_name; private set => _request_name = value; }
        public string Description { get => _description; private set => _description = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }



        // =============================== CONSTRUCTOR ===============================
        public RequestSnapshot(
            long requestCode,
            string requestName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            _request_code = requestCode;
            _request_name = requestName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }



        // ====================================== INHERITENCE =========================================
        public bool Equals(RequestSnapshot? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return _request_code == other._request_code
                && string.Equals(_request_name, other._request_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_description, other._description, StringComparison.OrdinalIgnoreCase)
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _updated_by_account_id == other._updated_by_account_id;
        }

        public static bool Equals(RequestSnapshot? left, RequestSnapshot? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left._request_code == right._request_code
                && string.Equals(left._request_name, right._request_name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._description, right._description, StringComparison.OrdinalIgnoreCase)
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._updated_by_account_id == right._updated_by_account_id;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_request_code);
            hash.Add(_request_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(_description, StringComparer.OrdinalIgnoreCase);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_updated_by_account_id);
            return hash.ToHashCode();
        }

        public static int GetHashCode(RequestSnapshot obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._request_code);
            hash.Add(obj._request_name, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._description, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._updated_by_account_id);
            return hash.ToHashCode();
        }

    }

    public class Request : IEquatable<Request>
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxRequestNameLength = 255;
        private const int MaxDescriptionLength = 512;


        // =============================== REQUEST FIELDS ===============================
        private long _request_code;
        private string _request_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_account_id;


        // =================================== SPECIAL FIELDS =========================================
        private struct RequestCodes
        {
            public long _previous_RequestCode;
            public long _new_RequestCode;
        }

        private RequestCodes _RequestCodes;



        // =============================== PROPERTIES ===============================
        public long RequestCode { get => _request_code; private set => _request_code = value; }
        public string RequestName { get => _request_name; private set => _request_name = value; }
        public string Description { get => _description; private set => _description = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }



        public long PreviousRequestCode { get => _RequestCodes._previous_RequestCode; private set => _RequestCodes._previous_RequestCode = value; }
        public long NewRequestCode { get => _RequestCodes._new_RequestCode; private set => _RequestCodes._new_RequestCode = value; }




        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public Request(Request other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"Request\" cannot be null.");

            _request_code = other._request_code;
            _request_name = other._request_name;
            _description = other._description;
            _created_at = other._created_at;
            _updated_at = other._updated_at;
            _updated_by_account_id = other._updated_by_account_id;
            CopyRequestCodes(other._RequestCodes);
        }



        // =========== DE/HYDRATION CONSTRUCTOR =================
        private Request(
            long requestCode,
            string requestName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            ValidateRequestCode(requestCode);
            ValidateRequestName(requestName);
            ValidateDescription(description);
            ValidateTimestamps(createdAt, updatedAt);
            ValidateUpdatedByAccountId(updatedByAccountId);

            _request_code = requestCode;
            _request_name = TrimText(requestName);
            _description = TrimText(description);
            _created_at = createdAt;
            _updated_at = updatedAt;
            _updated_by_account_id = updatedByAccountId;
        }



        // =========== CREATION FACTORY CONSTRUCTOR =================
        private Request(
            long requestCode,
            string requestName,
            string description,
            DateTime createdAt,
            DateTime updatedAt)
        {
            _request_code = requestCode;
            _request_name = requestName;
            _description = description;
            _created_at = createdAt;
            _updated_at = updatedAt;
        }



        // =============================== CREATION FACTORY ===============================
        public static Request Create(
            long requestCode,
            string requestName,
            string description,
            DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateRequestCode(requestCode);
            ValidateRequestName(requestName);
            ValidateDescription(description);

            var normalizedRequestName = TrimText(requestName)!;
            var normalizedDescription = TrimText(description)!;

            return new Request(
                requestCode,
                normalizedRequestName,
                normalizedDescription,
                updateTime,
                updateTime);
        }



        // =============================== FROM DATABASE FACTORY ===============================
        public static Request ReconstituteFromDB(
            long requestCode,
            string requestName,
            string description,
            DateTime createdAt,
            DateTime updatedAt,
            long? updatedByAccountId)
        {
            return new Request(
                requestCode,
                requestName,
                description,
                createdAt,
                updatedAt,
                updatedByAccountId);
        }




        // =============================== SNAPSHOT ===============================
        public RequestSnapshot ToSnapshot()
        {
            return new RequestSnapshot(
                _request_code,
                _request_name,
                _description,
                _created_at,
                _updated_at,
                _updated_by_account_id);
        }




        // =============================== COMPARISON KEY ===============================
        public RequestComparisonKey ToComparisonKey()
        {
            return new RequestComparisonKey(_request_name);
        }



        // =============================== IDENTITY KEY ===============================
        public RequestIdentityKey ToIdentityKey()
        {
            return new RequestIdentityKey(_request_code);
        }





        // =============================== RequestCode MIGRATION SUPPORT ===============================
        public void GiveAlternativeRequestCode_DbMigrationCaseOnly(long requestCode)
        {
            ValidateRequestCode(requestCode);
            _RequestCodes._previous_RequestCode = _request_code;
            _RequestCodes._new_RequestCode = requestCode;
        }

        public bool ApplyNewRequestCode()
        {
            if (_RequestCodes._new_RequestCode > 0)
            {
                _request_code = _RequestCodes._new_RequestCode;
                return true;
            }

            return false;
        }

        public bool ReturnOldRequestCode()
        {
            if (_RequestCodes._previous_RequestCode > 0)
            {
                _request_code = _RequestCodes._previous_RequestCode;
                return true;
            }

            return false;
        }





        // =============================== REQUEST BUSINESS ===============================
        public void ChangeRequestName(string requestName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateRequestName(requestName);

            var normalized = TrimText(requestName);
            if (string.Equals(_request_name, normalized, StringComparison.OrdinalIgnoreCase))
                return;

            _request_name = normalized;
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

        private static void ValidateRequestCode(long requestCode)
        {
            if (requestCode < 1)
                throw new ArgumentOutOfRangeException(nameof(requestCode), "\"RequestCode\" must be positive.");
        }

        private static void ValidateRequestName(string requestName)
        {
            if (string.IsNullOrWhiteSpace(requestName))
                throw new ArgumentException("\"requestName\" cannot be null or empty.", nameof(requestName));

            if (requestName.Trim().Length > MaxRequestNameLength)
                throw new ArgumentException("\"requestName\" length must be at most " + MaxRequestNameLength + ".", nameof(requestName));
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

        private void CopyRequestCodes(RequestCodes values)
        {
            if (values._previous_RequestCode != _RequestCodes._previous_RequestCode)
                _RequestCodes._previous_RequestCode = values._previous_RequestCode;
            if (values._new_RequestCode != _RequestCodes._new_RequestCode)
                _RequestCodes._new_RequestCode = values._new_RequestCode;
        }


        // Normalizes text by trimming and collapsing multiple spaces into one.
        private static string TrimText(string text)
            => text.Trim();






        //=============================== INHERITENCE ==============================\\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>

        // FULL EQUALITY (ALL FIELDS)
        public override bool Equals(object? obj)
            => obj is Request other && Equals(other);

        public bool Equals(Request? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToSnapshot().Equals(other.ToSnapshot());
        }


        // COMPARISON KEY EQUALITY
        public bool ComparisonKeyEquals(object? obj)
            => obj is Request other && ComparisonKeyEquals(other);

        public bool ComparisonKeyEquals(Request? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToComparisonKey().Equals(other.ToComparisonKey());
        }


        // IDENTITY EQUALITY
        public bool IdentityKeyEquals(object? obj)
            => obj is Request other && IdentityKeyEquals(other);

        public bool IdentityKeyEquals(Request? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;
            return ToIdentityKey().Equals(other.ToIdentityKey());
        }



        // ================================= OPERATORS
        public static bool operator ==(Request? left, Request? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        public static bool operator !=(Request? left, Request? right)
            => !(left == right);



        // ================================= HASH CODE
        public override int GetHashCode()
            => ToSnapshot().GetHashCode();

        public int GetHashCodeComparisonKey()
            => ToComparisonKey().GetHashCode();

        public int GetHashCodeIdentityKey()
            => ToIdentityKey().GetHashCode();



        // ================================ COMPARERS
        public static readonly IEqualityComparer<Request> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<Request> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        public static readonly IEqualityComparer<Request> IdentityKeyComparer = new IdentityKeyEqualityComparer();



        // ================================= COMPARER CLASSES ======================================================
        private sealed class FullEqualityComparer : IEqualityComparer<Request>
        {
            public bool Equals(Request? left, Request? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToSnapshot().Equals(right.ToSnapshot());
            }

            public int GetHashCode(Request obj)
                => obj is null ? 0 : obj.ToSnapshot().GetHashCode();
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Request>
        {
            public bool Equals(Request? left, Request? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToComparisonKey().Equals(right.ToComparisonKey());
            }

            public int GetHashCode(Request obj)
                => obj is null ? 0 : obj.ToComparisonKey().GetHashCode();
        }

        private sealed class IdentityKeyEqualityComparer : IEqualityComparer<Request>
        {
            public bool Equals(Request? left, Request? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.ToIdentityKey().Equals(right.ToIdentityKey());
            }

            public int GetHashCode(Request obj)
                => obj is null ? 0 : obj.ToIdentityKey().GetHashCode();
        }

    }

}
