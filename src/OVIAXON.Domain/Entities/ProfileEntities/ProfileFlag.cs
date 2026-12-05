namespace OVIAXON.Domain.Entities
{


    #region ================================= PROFILE FLAGS =================================

    public sealed record ProfileFlagComparisonKey(long FlagCode);

    public sealed record ProfileFlagSnapshot(
        long FlagCode,
        string FlagName,
        string Description,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        long? UpdatedByProfileId
    );

    public class ProfileFlag
    {
        private const int MaxFlagNameLength = 255;
        private const int MaxDescriptionLength = 512;

        private long _flag_code;
        private string _flag_name;
        private string _description;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long? _updated_by_profile_id;

        public long FlagCode { get => _flag_code; private set => _flag_code = value; }
        public string FlagName { get => _flag_name; private set => _flag_name = value; }
        public string Description { get => _description; private set => _description = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long? UpdatedByProfileId { get => _updated_by_profile_id; private set => _updated_by_profile_id = value; }

        public ProfileFlag(ProfileFlag other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"ProfileStoreChain Flag\" cannot be null.");
            _flag_code = other._flag_code; _flag_name = other._flag_name; _description = other._description; _created_at = other._created_at; _updated_at = other._updated_at; _updated_by_profile_id = other._updated_by_profile_id;
        }

        private ProfileFlag(long flagCode, string flagName, string description, DateTime createdAt, DateTime updatedAt, long? updatedByProfileId)
        {
            if (flagCode < 0)
                throw new ArgumentOutOfRangeException(nameof(flagCode), "\"flag code\" must be non-negative.");
            if (string.IsNullOrWhiteSpace(flagName))
                throw new ArgumentException("\"flag name\" is required.", nameof(flagName));
            if (flagName.Length > MaxFlagNameLength)
                throw new InvalidOperationException($"Maximum \"flag name\" Length is {MaxFlagNameLength} characters.");
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("\"description\" is required.", nameof(description));
            if (description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters.");
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (updatedByProfileId is not null && updatedByProfileId < 1)
                throw new ArgumentOutOfRangeException(nameof(updatedByProfileId), "\"updated by profile id\" must be positive.");

            _flag_code = flagCode; _flag_name = flagName.Trim(); _description = description.Trim(); _created_at = createdAt; _updated_at = updatedAt; _updated_by_profile_id = updatedByProfileId;
        }

        private ProfileFlag(long flagCode, string flagName, string description, DateTime updateTime)
        {
            _flag_code = flagCode; _flag_name = flagName.Trim(); _description = description.Trim(); _created_at = updateTime; _updated_at = updateTime;
        }

        public static ProfileFlag Create(long flagCode, string flagName, string description, DateTime updateTime, long? updatedByProfileId = null)
        {
            ValidateUtcNow(updateTime);
            if (flagCode < 0)
                throw new ArgumentOutOfRangeException(nameof(flagCode), "\"flag code\" must be non-negative.");
            if (string.IsNullOrWhiteSpace(flagName))
                throw new ArgumentException("\"flag name\" is required.", nameof(flagName));
            if (flagName.Length > MaxFlagNameLength)
                throw new InvalidOperationException($"Maximum \"flag name\" Length is {MaxFlagNameLength} characters.");
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("\"description\" is required.", nameof(description));
            if (description.Length > MaxDescriptionLength)
                throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters.");

            return new ProfileFlag(flagCode, flagName, description, updateTime) { _updated_by_profile_id = updatedByProfileId };
        }

        public static ProfileFlag ReconstituteFromDB(long flagCode, string flagName, string description, DateTime createdAt, DateTime updatedAt, long? updatedByProfileId)
            => new ProfileFlag(flagCode, flagName, description, createdAt, updatedAt, updatedByProfileId);

        public ProfileFlagSnapshot ToSnapshot() => new ProfileFlagSnapshot(_flag_code, _flag_name, _description, _created_at, _updated_at, _updated_by_profile_id);
        public ProfileFlagComparisonKey ToComparisonKey() => new ProfileFlagComparisonKey(_flag_code);
        public void ChangeFlagName(string flagName, DateTime updateTime) { ValidateUtcNow(updateTime); if (string.IsNullOrWhiteSpace(flagName)) throw new ArgumentException("\"flag name\" is required.", nameof(flagName)); if (flagName.Length > MaxFlagNameLength) throw new InvalidOperationException($"Maximum \"flag name\" Length is {MaxFlagNameLength} characters."); flagName = flagName.Trim(); if (_flag_name == flagName) return; _flag_name = flagName; _updated_at = updateTime; }
        public void ChangeDescription(string description, DateTime updateTime) { ValidateUtcNow(updateTime); if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("\"description\" is required.", nameof(description)); if (description.Length > MaxDescriptionLength) throw new InvalidOperationException($"Maximum \"description\" Length is {MaxDescriptionLength} characters."); description = description.Trim(); if (_description == description) return; _description = description; _updated_at = updateTime; }
        public void ChangeUpdatedByProfileId(long? updatedByProfileId, DateTime updateTime) { ValidateUtcNow(updateTime); if (updatedByProfileId is not null && updatedByProfileId < 1) throw new ArgumentOutOfRangeException(nameof(updatedByProfileId), "\"updated by profile id\" must be positive."); if (_updated_by_profile_id == updatedByProfileId) return; _updated_by_profile_id = updatedByProfileId; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is ProfileFlag profileFlag && Equals(profileFlag);
        public bool Equals(ProfileFlag? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _flag_code == other._flag_code && _flag_name == other._flag_name && _description == other._description && _created_at == other._created_at && _updated_at == other._updated_at && _updated_by_profile_id == other._updated_by_profile_id; }
        public static bool Equals(ProfileFlag? left, ProfileFlag? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is ProfileFlag profileFlag && ComparisonKeyEquals(profileFlag);
        public bool ComparisonKeyEquals(ProfileFlag? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _flag_code == other._flag_code; }
        public static bool ComparisonKeyEquals(ProfileFlag? left, ProfileFlag? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._flag_code == right._flag_code; }
        public static bool operator ==(ProfileFlag? left, ProfileFlag? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(ProfileFlag? left, ProfileFlag? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_flag_code); hash.Add(_flag_name); hash.Add(_description); hash.Add(_created_at); hash.Add(_updated_at); hash.Add(_updated_by_profile_id); return hash.ToHashCode(); }
        public static int GetHashCode(ProfileFlag obj) => obj?.GetHashCode() ?? 0;
        public int GetHashCodeComparisonKey() => _flag_code.GetHashCode();
        public static int ComparisonKeyGetHashCode(ProfileFlag obj) => obj._flag_code.GetHashCode();
        public static readonly IEqualityComparer<ProfileFlag> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<ProfileFlag> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<ProfileFlag> { public bool Equals(ProfileFlag? left, ProfileFlag? right) => ProfileFlag.Equals(left, right); public int GetHashCode(ProfileFlag obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<ProfileFlag> { public bool Equals(ProfileFlag? left, ProfileFlag? right) => ProfileFlag.ComparisonKeyEquals(left, right); public int GetHashCode(ProfileFlag obj) => obj.GetHashCodeComparisonKey(); }
    }

    #endregion


}
