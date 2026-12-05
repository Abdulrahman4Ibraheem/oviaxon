namespace OVIAXON.Domain.Entities
{

    #region ================================= PROFILE LINK =================================

    public sealed record ProfileLinkComparisonKey(long ProfileId, long LinkType, string Url);

    public sealed record ProfileLinkSnapshot(
        long ID,
        Guid GUID,
        long ProfileId,
        Guid ProfileGuid,
        long LinkType,
        string Url,
        string? Label,
        decimal SortOrder,
        bool IsPrimary,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        DateTime? DeletedAt,
        byte[] RowVersion
    );

    public class ProfileLink
    {
        private const int MaxUrlLength = 2048;
        private const int MaxLabelLength = 255;
        private long _ID;
        private Guid _GUID;
        private long _profile_id;
        private Guid _profile_guid;
        private long _link_type;
        private string _url;
        private string? _label;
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
        public long LinkType { get => _link_type; private set => _link_type = value; }
        public string Url { get => _url; private set => _url = value; }
        public string? Label { get => _label; private set => _label = value; }
        public decimal SortOrder { get => _sort_order; private set => _sort_order = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public ProfileLink(ProfileLink other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"ProfileStoreChain Link\" cannot be null.");
            _ID = other._ID; _GUID = other._GUID; _profile_id = other._profile_id; _profile_guid = other._profile_guid; _link_type = other._link_type; _url = other._url; _label = other._label; _sort_order = other._sort_order; _is_primary = other._is_primary; _created_at = other._created_at; _updated_at = other._updated_at; _deleted_at = other._deleted_at; _row_version = other._row_version;
        }

        private ProfileLink(long id, Guid guid, long profileId, Guid profileGuid, long linkType, string url, string? label, decimal sortOrder, bool isPrimary, DateTime createdAt, DateTime updatedAt, DateTime? deletedAt, byte[] rowVersion)
        {
            if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");
            if (guid == Guid.Empty) throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));
            if (profileId < 1) throw new ArgumentOutOfRangeException(nameof(profileId), "\"profile id\" must be positive.");
            if (profileGuid == Guid.Empty) throw new ArgumentException("\"profile guid\" cannot be empty.", nameof(profileGuid));
            if (linkType < 1) throw new ArgumentOutOfRangeException(nameof(linkType), "\"link type\" must be positive.");
            if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("\"url\" is required.", nameof(url));
            if (url.Length > MaxUrlLength) throw new InvalidOperationException($"Maximum \"url\" Length is {MaxUrlLength} characters.");
            if (label is not null && label.Length > MaxLabelLength) throw new InvalidOperationException($"Maximum \"label\" Length is {MaxLabelLength} characters.");
            if (sortOrder < 0) throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative.");
            if (createdAt > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (deletedAt is not null && deletedAt > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(deletedAt), "\"deleted at\" cannot be in the future.");
            if (rowVersion is null) throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");

            _ID = id; _GUID = guid; _profile_id = profileId; _profile_guid = profileGuid; _link_type = linkType; _url = url.Trim(); _label = NormalizeNullableText(label); _sort_order = sortOrder; _is_primary = isPrimary; _created_at = createdAt; _updated_at = updatedAt; _deleted_at = deletedAt; _row_version = rowVersion;
        }

        private ProfileLink(long profileId, Guid profileGuid, long linkType, string url, string? label, decimal sortOrder, bool isPrimary, DateTime updateTime)
        {
            _profile_id = profileId; _profile_guid = profileGuid; _link_type = linkType; _url = url.Trim(); _label = NormalizeNullableText(label); _sort_order = sortOrder; _is_primary = isPrimary; _created_at = updateTime; _updated_at = updateTime;
        }

        public static ProfileLink Create(long profileId, Guid profileGuid, long linkType, string url, DateTime updateTime, string? label = null, decimal sortOrder = 0, bool isPrimary = false)
        {
            ValidateUtcNow(updateTime);
            if (profileId < 1) throw new ArgumentOutOfRangeException(nameof(profileId), "\"profile id\" must be positive.");
            if (profileGuid == Guid.Empty) throw new ArgumentException("\"profile guid\" cannot be empty.", nameof(profileGuid));
            if (linkType < 1) throw new ArgumentOutOfRangeException(nameof(linkType), "\"link type\" must be positive.");
            if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("\"url\" is required.", nameof(url));
            if (url.Length > MaxUrlLength) throw new InvalidOperationException($"Maximum \"url\" Length is {MaxUrlLength} characters.");
            if (label is not null && label.Length > MaxLabelLength) throw new InvalidOperationException($"Maximum \"label\" Length is {MaxLabelLength} characters.");
            if (sortOrder < 0) throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative.");
            return new ProfileLink(profileId, profileGuid, linkType, url, label, sortOrder, isPrimary, updateTime);
        }

        public static ProfileLink ReconstituteFromDB(long id, Guid guid, long profileId, Guid profileGuid, long linkType, string url, string? label, decimal sortOrder, bool isPrimary, DateTime createdAt, DateTime updatedAt, DateTime? deletedAt, byte[] rowVersion)
            => new ProfileLink(id, guid, profileId, profileGuid, linkType, url, label, sortOrder, isPrimary, createdAt, updatedAt, deletedAt, rowVersion);

        public ProfileLinkSnapshot ToSnapshot() => new ProfileLinkSnapshot(_ID, _GUID, _profile_id, _profile_guid, _link_type, _url, _label, _sort_order, _is_primary, _created_at, _updated_at, _deleted_at, _row_version);
        public ProfileLinkComparisonKey ToComparisonKey() => new ProfileLinkComparisonKey(_profile_id, _link_type, _url.ToLowerInvariant());
        public void ChangeUrl(string url, DateTime updateTime) { ValidateUtcNow(updateTime); if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("\"url\" is required.", nameof(url)); if (url.Length > MaxUrlLength) throw new InvalidOperationException($"Maximum \"url\" Length is {MaxUrlLength} characters."); url = url.Trim(); if (_url == url) return; _url = url; _updated_at = updateTime; }
        public void ChangeLabel(string? label, DateTime updateTime) { ValidateUtcNow(updateTime); label = NormalizeNullableText(label); if (label is not null && label.Length > MaxLabelLength) throw new InvalidOperationException($"Maximum \"label\" Length is {MaxLabelLength} characters."); if (_label == label) return; _label = label; _updated_at = updateTime; }
        public void ChangeSortOrder(decimal sortOrder, DateTime updateTime) { ValidateUtcNow(updateTime); if (sortOrder < 0) throw new ArgumentOutOfRangeException(nameof(sortOrder), "\"sort order\" must be non-negative."); if (_sort_order == sortOrder) return; _sort_order = sortOrder; _updated_at = updateTime; }
        public void Prime(DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_primary) return; _is_primary = true; _updated_at = updateTime; }
        public void Unprime(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_is_primary) return; _is_primary = false; _updated_at = updateTime; }
        public void Delete(DateTime updateTime) { ValidateUtcNow(updateTime); if (_deleted_at is not null) return; _deleted_at = updateTime; _updated_at = updateTime; }
        public void Restore(DateTime updateTime) { ValidateUtcNow(updateTime); if (_deleted_at is null) return; _deleted_at = null; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;
        private static string? NormalizeNullableText(string? value) { if (string.IsNullOrWhiteSpace(value)) return null; return value.Trim(); }
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is ProfileLink profileLink && Equals(profileLink);
        public bool Equals(ProfileLink? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _ID == other._ID && _GUID == other._GUID && _profile_id == other._profile_id && _profile_guid == other._profile_guid && _link_type == other._link_type && _url == other._url && _label == other._label && _sort_order == other._sort_order && _is_primary == other._is_primary && _created_at == other._created_at && _updated_at == other._updated_at && _deleted_at == other._deleted_at && SequenceEqual(_row_version, other._row_version); }
        public static bool Equals(ProfileLink? left, ProfileLink? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is ProfileLink profileLink && ComparisonKeyEquals(profileLink);
        public bool ComparisonKeyEquals(ProfileLink? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _profile_id == other._profile_id && _link_type == other._link_type && StringComparer.OrdinalIgnoreCase.Equals(_url, other._url); }
        public static bool ComparisonKeyEquals(ProfileLink? left, ProfileLink? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._profile_id == right._profile_id && left._link_type == right._link_type && StringComparer.OrdinalIgnoreCase.Equals(left._url, right._url); }
        public static bool operator ==(ProfileLink? left, ProfileLink? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(ProfileLink? left, ProfileLink? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_ID); hash.Add(_GUID); hash.Add(_profile_id); hash.Add(_profile_guid); hash.Add(_link_type); hash.Add(_url, StringComparer.OrdinalIgnoreCase); hash.Add(_label); hash.Add(_sort_order); hash.Add(_is_primary); hash.Add(_created_at); hash.Add(_updated_at); hash.Add(_deleted_at); hash.AddBytes(_row_version); return hash.ToHashCode(); }
        public static int GetHashCode(ProfileLink obj) => obj?.GetHashCode() ?? 0;
        public int GetHashCodeComparisonKey() => HashCode.Combine(_profile_id, _link_type, StringComparer.OrdinalIgnoreCase.GetHashCode(_url));
        public static int ComparisonKeyGetHashCode(ProfileLink obj) => HashCode.Combine(obj._profile_id, obj._link_type, StringComparer.OrdinalIgnoreCase.GetHashCode(obj._url));
        public static bool SequenceEqual(byte[]? x, byte[]? y) { if (ReferenceEquals(x, y)) return true; if (x is null || y is null) return false; return x.AsSpan().SequenceEqual(y); }
        public static readonly IEqualityComparer<ProfileLink> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<ProfileLink> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<ProfileLink> { public bool Equals(ProfileLink? left, ProfileLink? right) => ProfileLink.Equals(left, right); public int GetHashCode(ProfileLink obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<ProfileLink> { public bool Equals(ProfileLink? left, ProfileLink? right) => ProfileLink.ComparisonKeyEquals(left, right); public int GetHashCode(ProfileLink obj) => obj.GetHashCodeComparisonKey(); }
    }

    #endregion


}
