namespace OVIAXON.Domain.Entities
{


    #region ================================= GENDERS =================================

    public sealed record GenderComparisonKey(long GenderCode);

    public sealed record GenderSnapshot(
        long GenderCode,
        string GenderName,
        string GenderLabel,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        long Status
    );

    public class Gender
    {
        // =============================== CONSTS | LIMITS ===============================
        private const int MaxGenderNameLength = 255;
        private const int MaxGenderLabelLength = 4000;


        // =============================== STATUS FLAGS ===============================
        public const long Active = 1;
        public const long Deleted = 2;
        public const long Suspended = 4;


        // =============================== GENDER FIELDS ===============================
        private long _gender_code;
        private string _gender_name;
        private string _gender_label;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long _status;


        // ========== PROPERTIES ==========
        public long GenderCode { get => _gender_code; private set => _gender_code = value; }
        public string GenderName { get => _gender_name; private set => _gender_name = value; }
        public string GenderLabel { get => _gender_label; private set => _gender_label = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long Status { get => _status; private set => _status = value; }


        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public Gender(Gender newGender)
        {
            if (newGender is null)
                throw new ArgumentNullException(nameof(newGender), "\"Gender\" cannot be null.");

            _gender_code = newGender._gender_code;
            _gender_name = newGender._gender_name;
            _gender_label = newGender._gender_label;
            _created_at = newGender._created_at;
            _updated_at = newGender._updated_at;
            _status = newGender._status;
        }

        // =========== DE/HYDRATION CONSTRUCTOR =================
        private Gender(long genderCode, string genderName, string genderLabel, DateTime createdAt, DateTime updatedAt, long status)
        {
            if (genderCode < 0)
                throw new ArgumentOutOfRangeException(nameof(genderCode), "\"gender code\" must be non-negative.");

            if (string.IsNullOrWhiteSpace(genderName))
                throw new ArgumentException("\"gender name\" is required.", nameof(genderName));

            if (genderName.Length > MaxGenderNameLength)
                throw new InvalidOperationException($"Maximum \"gender name\" Length is {MaxGenderNameLength} characters.");

            if (string.IsNullOrWhiteSpace(genderLabel))
                throw new ArgumentException("\"gender label\" is required.", nameof(genderLabel));

            if (genderLabel.Length > MaxGenderLabelLength)
                throw new InvalidOperationException($"Maximum \"gender label\" Length is {MaxGenderLabelLength} characters.");

            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");

            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            _gender_code = genderCode;
            _gender_name = genderName.Trim();
            _gender_label = genderLabel.Trim();
            _created_at = createdAt;
            _updated_at = updatedAt;
            _status = status;
        }

        // =========== CREATION FACTORY CONSTRUCTOR =================
        private Gender(long genderCode, string genderName, string genderLabel, DateTime updateTime)
        {
            _gender_code = genderCode;
            _gender_name = genderName.Trim();
            _gender_label = genderLabel.Trim();
            _created_at = updateTime;
            _updated_at = updateTime;
            _status = Active;
        }


        // =============================== CREATION FACTORY ===============================
        public static Gender Create(long genderCode, string genderName, string genderLabel, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (genderCode < 0)
                throw new ArgumentOutOfRangeException(nameof(genderCode), "\"gender code\" must be non-negative.");

            if (string.IsNullOrWhiteSpace(genderName))
                throw new ArgumentException("\"gender name\" is required.", nameof(genderName));

            if (genderName.Length > MaxGenderNameLength)
                throw new InvalidOperationException($"Maximum \"gender name\" Length is {MaxGenderNameLength} characters.");

            if (string.IsNullOrWhiteSpace(genderLabel))
                throw new ArgumentException("\"gender label\" is required.", nameof(genderLabel));

            if (genderLabel.Length > MaxGenderLabelLength)
                throw new InvalidOperationException($"Maximum \"gender label\" Length is {MaxGenderLabelLength} characters.");

            return new Gender(genderCode, genderName, genderLabel, updateTime);
        }

        // =============================== FROM DATABASE FACTORY ===============================
        public static Gender ReconstituteFromDB(long genderCode, string genderName, string genderLabel, DateTime createdAt, DateTime updatedAt, long status)
            => new Gender(genderCode, genderName, genderLabel, createdAt, updatedAt, status);


        // =============================== SNAPSHOT ===============================
        public GenderSnapshot ToSnapshot()
            => new GenderSnapshot(_gender_code, _gender_name, _gender_label, _created_at, _updated_at, _status);


        // =============================== TO COMPARISON KEY ===============================
        public GenderComparisonKey ToComparisonKey()
            => new GenderComparisonKey(_gender_code);


        // =============================== STATUS OPERATIONS ===============================
        public void ChangeGenderName(string genderName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(genderName))
                throw new ArgumentException("\"gender name\" is required.", nameof(genderName));

            if (genderName.Length > MaxGenderNameLength)
                throw new InvalidOperationException($"Maximum \"gender name\" Length is {MaxGenderNameLength} characters.");

            genderName = genderName.Trim();
            if (_gender_name == genderName)
                return;

            _gender_name = genderName;
            _updated_at = updateTime;
        }

        public void ChangeGenderLabel(string genderLabel, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(genderLabel))
                throw new ArgumentException("\"gender label\" is required.", nameof(genderLabel));

            if (genderLabel.Length > MaxGenderLabelLength)
                throw new InvalidOperationException($"Maximum \"gender label\" Length is {MaxGenderLabelLength} characters.");

            genderLabel = genderLabel.Trim();
            if (_gender_label == genderLabel)
                return;

            _gender_label = genderLabel;
            _updated_at = updateTime;
        }

        public void ChangeStatus(long status, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_status == status)
                return;

            _status = status;
            _updated_at = updateTime;
        }

        public void Activate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if ((_status & Active) == Active)
                return;

            _status |= Active;
            _updated_at = updateTime;
        }

        public void Deactivate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if ((_status & Active) == 0)
                return;

            _status &= ~Active;
            _updated_at = updateTime;
        }

        public bool IsActive()
        {
            return (_status & Active) == Active;
        }


        // ================================ HELPERS ===============================
        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }

        public void UpdateTimestampUTC()
        {
            _updated_at = DateTime.UtcNow;
        }

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }

        //=============================== INHERITENCE ==============================\\

        public override bool Equals(object? obj)
        {
            return obj is Gender gender && Equals(gender);
        }

        public bool Equals(Gender? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return _gender_code == other._gender_code
                && _gender_name == other._gender_name
                && _gender_label == other._gender_label
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _status == other._status;
        }

        public static bool Equals(Gender? left, Gender? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._gender_code == right._gender_code
                && left._gender_name == right._gender_name
                && left._gender_label == right._gender_label
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._status == right._status;
        }

        public bool ComparisonKeyEquals(object? obj)
        {
            return obj is Gender gender && ComparisonKeyEquals(gender);
        }

        public bool ComparisonKeyEquals(Gender? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return _gender_code == other._gender_code;
        }

        public static bool ComparisonKeyEquals(Gender? left, Gender? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._gender_code == right._gender_code;
        }

        public static bool operator ==(Gender? left, Gender? right)
        {
            if (left is null && right is null)
                return true;

            if (left is null || right is null)
                return false;

            return Equals(left, right);
        }

        public static bool operator !=(Gender? left, Gender? right)
        {
            return !(left == right);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_gender_code);
            hash.Add(_gender_name);
            hash.Add(_gender_label);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_status);
            return hash.ToHashCode();
        }

        public static int GetHashCode(Gender obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._gender_code);
            hash.Add(obj._gender_name);
            hash.Add(obj._gender_label);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._status);
            return hash.ToHashCode();
        }

        public int GetHashCodeComparisonKey()
        {
            return _gender_code.GetHashCode();
        }

        public static int ComparisonKeyGetHashCode(Gender obj)
        {
            return obj._gender_code.GetHashCode();
        }

        public static readonly IEqualityComparer<Gender> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<Gender> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();

        private sealed class FullEqualityComparer : IEqualityComparer<Gender>
        {
            public bool Equals(Gender? left, Gender? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left._gender_code == right._gender_code
                    && left._gender_name == right._gender_name
                    && left._gender_label == right._gender_label
                    && left._created_at == right._created_at
                    && left._updated_at == right._updated_at
                    && left._status == right._status;
            }

            public int GetHashCode(Gender obj)
            {
                if (obj is null)
                    return 0;

                var hash = new HashCode();
                hash.Add(obj._gender_code);
                hash.Add(obj._gender_name);
                hash.Add(obj._gender_label);
                hash.Add(obj._created_at);
                hash.Add(obj._updated_at);
                hash.Add(obj._status);
                return hash.ToHashCode();
            }
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Gender>
        {
            public bool Equals(Gender? left, Gender? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left._gender_code == right._gender_code;
            }

            public int GetHashCode(Gender obj)
            {
                return obj._gender_code.GetHashCode();
            }
        }
    }

    #endregion



}
