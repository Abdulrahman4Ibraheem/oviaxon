namespace OVIAXON.Domain.Entities
{


    #region ================================= PROFILE STATUS FLAG =================================

    public sealed record ProfileStatusFlagComparisonKey(Guid AccountGuid, long FlagCode);

    public sealed record ProfileStatusFlagSnapshot(
        long ID,
        Guid GUID,
        long ProfileId,
        Guid ProfileGuid,
        long FlagCode,
        DateTime CreatedAt
    );

    public class ProfileStatusFlag
    {
        private long _ID;
        private Guid _GUID;
        private long _profile_id;
        private Guid _profile_guid;
        private long _flag_code;
        private DateTime _created_at;

        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }
        public long ProfileId { get => _profile_id; private set => _profile_id = value; }
        public Guid ProfileGuid { get => _profile_guid; private set => _profile_guid = value; }
        public long FlagCode { get => _flag_code; private set => _flag_code = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }

        public ProfileStatusFlag(ProfileStatusFlag other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"ProfileStoreChain Status Flag\" cannot be null.");
            _ID = other._ID; _GUID = other._GUID; _profile_id = other._profile_id; _profile_guid = other._profile_guid; _flag_code = other._flag_code; _created_at = other._created_at;
        }

        private ProfileStatusFlag(long id, Guid guid, long profileId, Guid profileGuid, long flagCode, DateTime createdAt)
        {
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));
            if (profileId < 1)
                throw new ArgumentOutOfRangeException(nameof(profileId), "\"profile id\" must be positive.");
            if (profileGuid == Guid.Empty)
                throw new ArgumentException("\"profile guid\" cannot be empty.", nameof(profileGuid));
            if (flagCode < 0)
                throw new ArgumentOutOfRangeException(nameof(flagCode), "\"flag code\" must be non-negative.");
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            _ID = id; _GUID = guid; _profile_id = profileId; _profile_guid = profileGuid; _flag_code = flagCode; _created_at = createdAt;
        }

        private ProfileStatusFlag(long profileId, Guid profileGuid, long flagCode, DateTime updateTime)
        {
            _profile_id = profileId;
            _profile_guid = profileGuid;
            _flag_code = flagCode;
            _created_at = updateTime;
        }

        public static ProfileStatusFlag Create(long profileId, Guid profileGuid, long flagCode, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (profileId < 1)
                throw new ArgumentOutOfRangeException(nameof(profileId), "\"profile id\" must be positive.");
            if (profileGuid == Guid.Empty)
                throw new ArgumentException("\"profile guid\" cannot be empty.", nameof(profileGuid));
            if (flagCode < 0)
                throw new ArgumentOutOfRangeException(nameof(flagCode), "\"flag code\" must be non-negative.");
            return new ProfileStatusFlag(profileId, profileGuid, flagCode, updateTime);
        }

        public static ProfileStatusFlag ReconstituteFromDB(long id, Guid guid, long profileId, Guid profileGuid, long flagCode, DateTime createdAt)
            => new ProfileStatusFlag(id, guid, profileId, profileGuid, flagCode, createdAt);

        public ProfileStatusFlagSnapshot ToSnapshot() => new ProfileStatusFlagSnapshot(_ID, _GUID, _profile_id, _profile_guid, _flag_code, _created_at);
        public ProfileStatusFlagComparisonKey ToComparisonKey() => new ProfileStatusFlagComparisonKey(_profile_guid, _flag_code);
        public void GiveAlternativeID_DbImigrationCaseOnly(long id) { if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive."); _ID = id; }
        public void GiveAlternativeGUID_DbImigrationCaseOnly(Guid guid) { if (guid == Guid.Empty) throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid)); _GUID = guid; }
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is ProfileStatusFlag profileStatusFlag && Equals(profileStatusFlag);
        public bool Equals(ProfileStatusFlag? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _ID == other._ID && _GUID == other._GUID && _profile_id == other._profile_id && _profile_guid == other._profile_guid && _flag_code == other._flag_code && _created_at == other._created_at; }
        public static bool Equals(ProfileStatusFlag? left, ProfileStatusFlag? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is ProfileStatusFlag profileStatusFlag && ComparisonKeyEquals(profileStatusFlag);
        public bool ComparisonKeyEquals(ProfileStatusFlag? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _profile_guid == other._profile_guid && _flag_code == other._flag_code; }
        public static bool ComparisonKeyEquals(ProfileStatusFlag? left, ProfileStatusFlag? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._profile_guid == right._profile_guid && left._flag_code == right._flag_code; }
        public static bool operator ==(ProfileStatusFlag? left, ProfileStatusFlag? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(ProfileStatusFlag? left, ProfileStatusFlag? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_ID); hash.Add(_GUID); hash.Add(_profile_id); hash.Add(_profile_guid); hash.Add(_flag_code); hash.Add(_created_at); return hash.ToHashCode(); }
        public static int GetHashCode(ProfileStatusFlag obj) => obj?.GetHashCode() ?? 0;
        public int GetHashCodeComparisonKey() => HashCode.Combine(_profile_guid, _flag_code);
        public static int ComparisonKeyGetHashCode(ProfileStatusFlag obj) => HashCode.Combine(obj._profile_guid, obj._flag_code);

        public static readonly IEqualityComparer<ProfileStatusFlag> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<ProfileStatusFlag> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<ProfileStatusFlag> { public bool Equals(ProfileStatusFlag? left, ProfileStatusFlag? right) => ProfileStatusFlag.Equals(left, right); public int GetHashCode(ProfileStatusFlag obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<ProfileStatusFlag> { public bool Equals(ProfileStatusFlag? left, ProfileStatusFlag? right) => ProfileStatusFlag.ComparisonKeyEquals(left, right); public int GetHashCode(ProfileStatusFlag obj) => obj.GetHashCodeComparisonKey(); }

    }

    #endregion


}
