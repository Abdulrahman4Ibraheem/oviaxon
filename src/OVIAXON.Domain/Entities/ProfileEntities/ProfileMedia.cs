namespace OVIAXON.Domain.Entities
{


    #region ================================= PROFILE MEDIA =================================

    public sealed record ProfileMediaComparisonKey(Guid ProfileGuid, Guid MediaGuid);

    public sealed record ProfileMediaSnapshot(
        long ID,
        Guid GUID,
        long ProfileId,
        Guid ProfileGuid,
        long MediaId,
        Guid MediaGuid,
        long MediaType,
        decimal SortOrder,
        bool IsPrimary,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        DateTime? DeletedAt,
        byte[] RowVersion
    );

    public class ProfileMedia
    {
        private long _ID;
        private Guid _GUID;
        private long _profile_id;
        private Guid _profile_guid;
        private long _media_id;
        private Guid _media_guid;
        private long _media_type;
        private decimal _sort_order;
        private bool _is_primary;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private byte[] _row_version;

        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }
        public long ProfileId { get => _profile_id; private set => _profile_id = value; }
        public Guid ProfileGuid { get => _profile_guid; private set => _profile_guid = value; }
        public long MediaId { get => _media_id; private set => _media_id = value; }
        public Guid MediaGuid { get => _media_guid; private set => _media_guid = value; }
        public long MediaType { get => _media_type; private set => _media_type = value; }
        public decimal SortOrder { get => _sort_order; private set => _sort_order = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public ProfileMedia(ProfileMedia other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"ProfileStoreChain Media\" cannot be null.");
            _ID = other._ID; _GUID = other._GUID; _profile_id = other._profile_id; _profile_guid = other._profile_guid; _media_id = other._media_id; _media_guid = other._media_guid; _media_type = other._media_type; _sort_order = other._sort_order; _is_primary = other._is_primary; _created_at = other._created_at; _updated_at = other._updated_at; _deleted_at = other._deleted_at; _row_version = other._row_version;
        }

        private ProfileMedia(long id, Guid guid, long profileId, Guid profileGuid, long mediaId, Guid mediaGuid, long mediaType, decimal sortOrder, bool isPrimary, DateTime createdAt, DateTime updatedAt, DateTime? deletedAt, byte[] rowVersion)
        {
            if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");
            if (guid == Guid.Empty) throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));
            if (profileId < 1) throw new ArgumentOutOfRangeException(nameof(profileId), "\"profile id\" must be positive.");
            if (profileGuid == Guid.Empty) throw new ArgumentException("\"profile guid\" cannot be empty.", nameof(profileGuid));
            if (mediaId < 1) throw new ArgumentOutOfRangeException(nameof(mediaId), "\"media id\" must be positive.");
            if (mediaGuid == Guid.Empty) throw new ArgumentException("\"media guid\" cannot be empty.", nameof(mediaGuid));
            if (mediaType < 1) throw new ArgumentOutOfRangeException(nameof(mediaType), "\"media type\" must be positive.");
            if (sortOrder < 0) throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative.");
            if (createdAt > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (deletedAt is not null && deletedAt > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(deletedAt), "\"deleted at\" cannot be in the future.");
            if (rowVersion is null) throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");

            _ID = id; _GUID = guid; _profile_id = profileId; _profile_guid = profileGuid; _media_id = mediaId; _media_guid = mediaGuid; _media_type = mediaType; _sort_order = sortOrder; _is_primary = isPrimary; _created_at = createdAt; _updated_at = updatedAt; _deleted_at = deletedAt; _row_version = rowVersion;
        }

        private ProfileMedia(long profileId, Guid profileGuid, long mediaId, Guid mediaGuid, long mediaType, decimal sortOrder, bool isPrimary, DateTime updateTime)
        {
            _profile_id = profileId; _profile_guid = profileGuid; _media_id = mediaId; _media_guid = mediaGuid; _media_type = mediaType; _sort_order = sortOrder; _is_primary = isPrimary; _created_at = updateTime; _updated_at = updateTime;
        }

        public static ProfileMedia Create(long profileId, Guid profileGuid, long mediaId, Guid mediaGuid, long mediaType, DateTime updateTime, decimal sortOrder = 0, bool isPrimary = false)
        {
            ValidateUtcNow(updateTime);
            if (profileId < 1) throw new ArgumentOutOfRangeException(nameof(profileId), "\"profile id\" must be positive.");
            if (profileGuid == Guid.Empty) throw new ArgumentException("\"profile guid\" cannot be empty.", nameof(profileGuid));
            if (mediaId < 1) throw new ArgumentOutOfRangeException(nameof(mediaId), "\"media id\" must be positive.");
            if (mediaGuid == Guid.Empty) throw new ArgumentException("\"media guid\" cannot be empty.", nameof(mediaGuid));
            if (mediaType < 1) throw new ArgumentOutOfRangeException(nameof(mediaType), "\"media type\" must be positive.");
            if (sortOrder < 0) throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative.");
            return new ProfileMedia(profileId, profileGuid, mediaId, mediaGuid, mediaType, sortOrder, isPrimary, updateTime);
        }

        public static ProfileMedia ReconstituteFromDB(long id, Guid guid, long profileId, Guid profileGuid, long mediaId, Guid mediaGuid, long mediaType, decimal sortOrder, bool isPrimary, DateTime createdAt, DateTime updatedAt, DateTime? deletedAt, byte[] rowVersion)
            => new ProfileMedia(id, guid, profileId, profileGuid, mediaId, mediaGuid, mediaType, sortOrder, isPrimary, createdAt, updatedAt, deletedAt, rowVersion);

        public ProfileMediaSnapshot ToSnapshot() => new ProfileMediaSnapshot(_ID, _GUID, _profile_id, _profile_guid, _media_id, _media_guid, _media_type, _sort_order, _is_primary, _created_at, _updated_at, _deleted_at, _row_version);
        public ProfileMediaComparisonKey ToComparisonKey() => new ProfileMediaComparisonKey(_profile_guid, _media_guid);
        public void ChangeSortOrder(decimal sortOrder, DateTime updateTime) { ValidateUtcNow(updateTime); if (sortOrder < 0) throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative."); if (_sort_order == sortOrder) return; _sort_order = sortOrder; _updated_at = updateTime; }
        public void Prime(DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_primary) return; _is_primary = true; _updated_at = updateTime; }
        public void Unprime(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_is_primary) return; _is_primary = false; _updated_at = updateTime; }
        public void Delete(DateTime updateTime) { ValidateUtcNow(updateTime); if (_deleted_at is not null) return; _deleted_at = updateTime; _updated_at = updateTime; }
        public void Restore(DateTime updateTime) { ValidateUtcNow(updateTime); if (_deleted_at is null) return; _deleted_at = null; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is ProfileMedia profileMedia && Equals(profileMedia);
        public bool Equals(ProfileMedia? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _ID == other._ID && _GUID == other._GUID && _profile_id == other._profile_id && _profile_guid == other._profile_guid && _media_id == other._media_id && _media_guid == other._media_guid && _media_type == other._media_type && _sort_order == other._sort_order && _is_primary == other._is_primary && _created_at == other._created_at && _updated_at == other._updated_at && _deleted_at == other._deleted_at && SequenceEqual(_row_version, other._row_version); }
        public static bool Equals(ProfileMedia? left, ProfileMedia? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is ProfileMedia profileMedia && ComparisonKeyEquals(profileMedia);
        public bool ComparisonKeyEquals(ProfileMedia? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _profile_guid == other._profile_guid && _media_guid == other._media_guid; }
        public static bool ComparisonKeyEquals(ProfileMedia? left, ProfileMedia? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._profile_guid == right._profile_guid && left._media_guid == right._media_guid; }
        public static bool operator ==(ProfileMedia? left, ProfileMedia? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(ProfileMedia? left, ProfileMedia? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_ID); hash.Add(_GUID); hash.Add(_profile_id); hash.Add(_profile_guid); hash.Add(_media_id); hash.Add(_media_guid); hash.Add(_media_type); hash.Add(_sort_order); hash.Add(_is_primary); hash.Add(_created_at); hash.Add(_updated_at); hash.Add(_deleted_at); hash.AddBytes(_row_version); return hash.ToHashCode(); }
        public static int GetHashCode(ProfileMedia obj) => obj?.GetHashCode() ?? 0;
        public int GetHashCodeComparisonKey() => HashCode.Combine(_profile_guid, _media_guid);
        public static int ComparisonKeyGetHashCode(ProfileMedia obj) => HashCode.Combine(obj._profile_guid, obj._media_guid);
        public static bool SequenceEqual(byte[]? x, byte[]? y) { if (ReferenceEquals(x, y)) return true; if (x is null || y is null) return false; return x.AsSpan().SequenceEqual(y); }
        public static readonly IEqualityComparer<ProfileMedia> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<ProfileMedia> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<ProfileMedia> { public bool Equals(ProfileMedia? left, ProfileMedia? right) => ProfileMedia.Equals(left, right); public int GetHashCode(ProfileMedia obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<ProfileMedia> { public bool Equals(ProfileMedia? left, ProfileMedia? right) => ProfileMedia.ComparisonKeyEquals(left, right); public int GetHashCode(ProfileMedia obj) => obj.GetHashCodeComparisonKey(); }
    }

    #endregion


}
