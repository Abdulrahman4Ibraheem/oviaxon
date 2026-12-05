namespace OVIAXON.Domain.Entities
{


    #region ================================== TIME ZONES =====================================

    public sealed record TimeZoneComparisonKey(short TimezoneCode);

    public sealed record TimeZoneSnapshot(
        short TimezoneCode,
        string TimezoneName,
        string UtcOffset,
        string? CountryCode,
        string? Abbreviation,
        string? Parent,
        string? GeographicArea,
        byte Dst,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        long Status
    );

    public class TimeZone
    {
        // =============================== CONSTS | LIMITS ===============================
        private const int MaxTimezoneNameLength = 255;
        private const int MaxUtcOffsetLength = 6;
        private const int MaxCountryCodeLength = 2;
        private const int MaxAbbreviationLength = 10;
        private const int MaxParentLength = 100;
        private const int MaxGeographicAreaLength = 50;

        // =============================== STATUS FLAGS ===============================
        public const long Active = 1;
        public const long Deleted = 2;
        public const long Suspended = 4;

        // =============================== TIME ZONE FIELDS ===============================
        private short _timezone_code;
        private string _timezone_name;
        private string _utc_offset;
        private string? _country_code;
        private string? _abbreviation;
        private string? _parent;
        private string? _geographic_area;
        private byte _dst;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long _status;

        public short TimezoneCode { get => _timezone_code; private set => _timezone_code = value; }
        public string TimezoneName { get => _timezone_name; private set => _timezone_name = value; }
        public string UtcOffset { get => _utc_offset; private set => _utc_offset = value; }
        public string? CountryCode { get => _country_code; private set => _country_code = value; }
        public string? Abbreviation { get => _abbreviation; private set => _abbreviation = value; }
        public string? Parent { get => _parent; private set => _parent = value; }
        public string? GeographicArea { get => _geographic_area; private set => _geographic_area = value; }
        public byte Dst { get => _dst; private set => _dst = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long Status { get => _status; private set => _status = value; }

        // =============================== CONSTRUCTORS ===============================
        public TimeZone(TimeZone newTimeZone)
        {
            if (newTimeZone is null)
                throw new ArgumentNullException(nameof(newTimeZone), "\"Time Zone\" cannot be null.");

            _timezone_code = newTimeZone._timezone_code;
            _timezone_name = newTimeZone._timezone_name;
            _utc_offset = newTimeZone._utc_offset;
            _country_code = newTimeZone._country_code;
            _abbreviation = newTimeZone._abbreviation;
            _parent = newTimeZone._parent;
            _geographic_area = newTimeZone._geographic_area;
            _dst = newTimeZone._dst;
            _created_at = newTimeZone._created_at;
            _updated_at = newTimeZone._updated_at;
            _status = newTimeZone._status;
        }

        private TimeZone(short timezoneCode, string timezoneName, string utcOffset, string? countryCode, string? abbreviation, string? parent, string? geographicArea, byte dst, DateTime createdAt, DateTime updatedAt, long status)
        {
            if (timezoneCode < 0)
                throw new ArgumentOutOfRangeException(nameof(timezoneCode), "\"timezone code\" must be non-negative.");

            if (string.IsNullOrWhiteSpace(timezoneName))
                throw new ArgumentException("\"timezone name\" is required.", nameof(timezoneName));
            if (timezoneName.Length > MaxTimezoneNameLength)
                throw new InvalidOperationException($"Maximum \"timezone name\" Length is {MaxTimezoneNameLength} characters.");

            if (string.IsNullOrWhiteSpace(utcOffset))
                throw new ArgumentException("\"utc offset\" is required.", nameof(utcOffset));
            if (utcOffset.Length > MaxUtcOffsetLength)
                throw new InvalidOperationException($"Maximum \"utc offset\" Length is {MaxUtcOffsetLength} characters.");

            if (countryCode is not null && countryCode.Length > MaxCountryCodeLength)
                throw new InvalidOperationException($"Maximum \"country code\" Length is {MaxCountryCodeLength} characters.");

            if (abbreviation is not null && abbreviation.Length > MaxAbbreviationLength)
                throw new InvalidOperationException($"Maximum \"abbreviation\" Length is {MaxAbbreviationLength} characters.");

            if (parent is not null && parent.Length > MaxParentLength)
                throw new InvalidOperationException($"Maximum \"parent\" Length is {MaxParentLength} characters.");

            if (geographicArea is not null && geographicArea.Length > MaxGeographicAreaLength)
                throw new InvalidOperationException($"Maximum \"geographic area\" Length is {MaxGeographicAreaLength} characters.");

            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            _timezone_code = timezoneCode;
            _timezone_name = timezoneName.Trim();
            _utc_offset = utcOffset.Trim();
            _country_code = NormalizeNullableText(countryCode);
            _abbreviation = NormalizeNullableText(abbreviation);
            _parent = NormalizeNullableText(parent);
            _geographic_area = NormalizeNullableText(geographicArea);
            _dst = dst;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _status = status;
        }

        private TimeZone(short timezoneCode, string timezoneName, string utcOffset, string? countryCode, string? abbreviation, string? parent, string? geographicArea, byte dst, DateTime updateTime)
        {
            _timezone_code = timezoneCode;
            _timezone_name = timezoneName.Trim();
            _utc_offset = utcOffset.Trim();
            _country_code = NormalizeNullableText(countryCode);
            _abbreviation = NormalizeNullableText(abbreviation);
            _parent = NormalizeNullableText(parent);
            _geographic_area = NormalizeNullableText(geographicArea);
            _dst = dst;
            _created_at = updateTime;
            _updated_at = updateTime;
            _status = Active;
        }

        // =============================== CREATION FACTORY ===============================
        public static TimeZone Create(short timezoneCode, string timezoneName, string utcOffset, DateTime updateTime, string? countryCode = null, string? abbreviation = null, string? parent = null, string? geographicArea = null, byte dst = 0)
        {
            ValidateUtcNow(updateTime);

            if (timezoneCode < 0)
                throw new ArgumentOutOfRangeException(nameof(timezoneCode), "\"timezone code\" must be non-negative.");
            if (string.IsNullOrWhiteSpace(timezoneName))
                throw new ArgumentException("\"timezone name\" is required.", nameof(timezoneName));
            if (timezoneName.Length > MaxTimezoneNameLength)
                throw new InvalidOperationException($"Maximum \"timezone name\" Length is {MaxTimezoneNameLength} characters.");
            if (string.IsNullOrWhiteSpace(utcOffset))
                throw new ArgumentException("\"utc offset\" is required.", nameof(utcOffset));
            if (utcOffset.Length > MaxUtcOffsetLength)
                throw new InvalidOperationException($"Maximum \"utc offset\" Length is {MaxUtcOffsetLength} characters.");

            countryCode = NormalizeNullableText(countryCode);
            abbreviation = NormalizeNullableText(abbreviation);
            parent = NormalizeNullableText(parent);
            geographicArea = NormalizeNullableText(geographicArea);

            return new TimeZone(timezoneCode, timezoneName, utcOffset, countryCode, abbreviation, parent, geographicArea, dst, updateTime);
        }

        // =============================== FROM DATABASE FACTORY ===============================
        public static TimeZone ReconstituteFromDB(short timezoneCode, string timezoneName, string utcOffset, string? countryCode, string? abbreviation, string? parent, string? geographicArea, byte dst, DateTime createdAt, DateTime updatedAt, long status)
            => new TimeZone(timezoneCode, timezoneName, utcOffset, countryCode, abbreviation, parent, geographicArea, dst, createdAt, updatedAt, status);

        // =============================== SNAPSHOT ===============================
        public TimeZoneSnapshot ToSnapshot()
            => new TimeZoneSnapshot(_timezone_code, _timezone_name, _utc_offset, _country_code, _abbreviation, _parent, _geographic_area, _dst, _created_at, _updated_at, _status);

        // =============================== TO COMPARISON KEY ===============================
        public TimeZoneComparisonKey ToComparisonKey()
            => new TimeZoneComparisonKey(_timezone_code);

        // =============================== BUSINESS METHODS ===============================
        public void ChangeTimezoneName(string timezoneName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (string.IsNullOrWhiteSpace(timezoneName))
                throw new ArgumentException("\"timezone name\" is required.", nameof(timezoneName));
            if (timezoneName.Length > MaxTimezoneNameLength)
                throw new InvalidOperationException($"Maximum \"timezone name\" Length is {MaxTimezoneNameLength} characters.");

            timezoneName = timezoneName.Trim();
            if (_timezone_name == timezoneName)
                return;

            _timezone_name = timezoneName;
            _updated_at = updateTime;
        }

        public void ChangeUtcOffset(string utcOffset, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (string.IsNullOrWhiteSpace(utcOffset))
                throw new ArgumentException("\"utc offset\" is required.", nameof(utcOffset));
            if (utcOffset.Length > MaxUtcOffsetLength)
                throw new InvalidOperationException($"Maximum \"utc offset\" Length is {MaxUtcOffsetLength} characters.");

            utcOffset = utcOffset.Trim();
            if (_utc_offset == utcOffset)
                return;

            _utc_offset = utcOffset;
            _updated_at = updateTime;
        }

        public void ChangeCountryCode(string? countryCode, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            countryCode = NormalizeNullableText(countryCode);
            if (countryCode is not null && countryCode.Length > MaxCountryCodeLength)
                throw new InvalidOperationException($"Maximum \"country code\" Length is {MaxCountryCodeLength} characters.");

            if (_country_code == countryCode)
                return;

            _country_code = countryCode;
            _updated_at = updateTime;
        }

        public void ChangeAbbreviation(string? abbreviation, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            abbreviation = NormalizeNullableText(abbreviation);
            if (abbreviation is not null && abbreviation.Length > MaxAbbreviationLength)
                throw new InvalidOperationException($"Maximum \"abbreviation\" Length is {MaxAbbreviationLength} characters.");

            if (_abbreviation == abbreviation)
                return;

            _abbreviation = abbreviation;
            _updated_at = updateTime;
        }

        public void ChangeParent(string? parent, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            parent = NormalizeNullableText(parent);
            if (parent is not null && parent.Length > MaxParentLength)
                throw new InvalidOperationException($"Maximum \"parent\" Length is {MaxParentLength} characters.");

            if (_parent == parent)
                return;

            _parent = parent;
            _updated_at = updateTime;
        }

        public void ChangeGeographicArea(string? geographicArea, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            geographicArea = NormalizeNullableText(geographicArea);
            if (geographicArea is not null && geographicArea.Length > MaxGeographicAreaLength)
                throw new InvalidOperationException($"Maximum \"geographic area\" Length is {MaxGeographicAreaLength} characters.");

            if (_geographic_area == geographicArea)
                return;

            _geographic_area = geographicArea;
            _updated_at = updateTime;
        }

        public void ChangeDst(byte dst, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (_dst == dst)
                return;

            _dst = dst;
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
        private static string? NormalizeNullableText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return value.Trim();
        }

        public override bool Equals(object? obj) => obj is TimeZone timeZone && Equals(timeZone);

        public bool Equals(TimeZone? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;

            return _timezone_code == other._timezone_code
                && _timezone_name == other._timezone_name
                && _utc_offset == other._utc_offset
                && _country_code == other._country_code
                && _abbreviation == other._abbreviation
                && _parent == other._parent
                && _geographic_area == other._geographic_area
                && _dst == other._dst
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _status == other._status;
        }

        public static bool Equals(TimeZone? left, TimeZone? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public bool ComparisonKeyEquals(object? obj) => obj is TimeZone timeZone && ComparisonKeyEquals(timeZone);

        public bool ComparisonKeyEquals(TimeZone? other)
        {
            
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;

            return _timezone_code == other._timezone_code;
        }

        
        public static bool ComparisonKeyEquals(TimeZone? left, TimeZone? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;

            return left._timezone_code == right._timezone_code;
        }

        public static bool operator ==(TimeZone? left, TimeZone? right)
        {
            if (left is null && right is null)
                return true;
            if (left is null || right is null)
                return false;
            return Equals(left, right);
        }

        public static bool operator !=(TimeZone? left, TimeZone? right) => !(left == right);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_timezone_code);
            hash.Add(_timezone_name);
            hash.Add(_utc_offset);
            hash.Add(_country_code);
            hash.Add(_abbreviation);
            hash.Add(_parent);
            hash.Add(_geographic_area);
            hash.Add(_dst);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_status);
            return hash.ToHashCode();
        }

        public static int GetHashCode(TimeZone obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._timezone_code);
            hash.Add(obj._timezone_name);
            hash.Add(obj._utc_offset);
            hash.Add(obj._country_code);
            hash.Add(obj._abbreviation);
            hash.Add(obj._parent);
            hash.Add(obj._geographic_area);
            hash.Add(obj._dst);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._status);
            return hash.ToHashCode();
        }

        public int GetHashCodeComparisonKey() => _timezone_code.GetHashCode();
        public static int ComparisonKeyGetHashCode(TimeZone obj) => obj._timezone_code.GetHashCode();

        public static readonly IEqualityComparer<TimeZone> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<TimeZone> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();

        private sealed class FullEqualityComparer : IEqualityComparer<TimeZone>
        {
            public bool Equals(TimeZone? left, TimeZone? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.Equals(right);
            }

            public int GetHashCode(TimeZone obj) => obj?.GetHashCode() ?? 0;
        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<TimeZone>
        {
            public bool Equals(TimeZone? left, TimeZone? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left._timezone_code == right._timezone_code;
            }

            public int GetHashCode(TimeZone obj) => obj._timezone_code.GetHashCode();
        }
    }

    #endregion



}
