namespace OVIAXON.Domain.Entities
{


    #region ================================= PROFILE SETTINGS =================================

    public sealed record ProfileSettingsComparisonKey(long ProfileId);

    public sealed record ProfileSettingsSnapshot(
        long ProfileId,
        Guid ProfileGuid,
        bool IsPublic,
        bool IsKidsProfile,
        long? MaturityRating,
        bool AllowComments,
        bool AllowMessages,
        bool ShowEmail,
        bool ShowPhone,
        bool ShowBirthDate,
        bool ShowLocation,
        bool PublicMetricsVisibility,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        byte[] RowVersion
    );

    public class ProfileSettings
    {
        private long _profile_id;
        private Guid _profile_guid;
        private bool _is_public;
        private bool _is_kids_profile;
        private long? _maturity_rating;
        private bool _allow_comments;
        private bool _allow_messages;
        private bool _show_email;
        private bool _show_phone;
        private bool _show_birth_date;
        private bool _show_location;
        private bool _public_metrics_visibility;
        private DateTime _created_at;
        private DateTime _updated_at;
        private byte[] _row_version;

        public long ProfileId { get => _profile_id; private set => _profile_id = value; }
        public Guid ProfileGuid { get => _profile_guid; private set => _profile_guid = value; }
        public bool IsPublic { get => _is_public; private set => _is_public = value; }
        public bool IsKidsProfile { get => _is_kids_profile; private set => _is_kids_profile = value; }
        public long? MaturityRating { get => _maturity_rating; private set => _maturity_rating = value; }
        public bool AllowComments { get => _allow_comments; private set => _allow_comments = value; }
        public bool AllowMessages { get => _allow_messages; private set => _allow_messages = value; }
        public bool ShowEmail { get => _show_email; private set => _show_email = value; }
        public bool ShowPhone { get => _show_phone; private set => _show_phone = value; }
        public bool ShowBirthDate { get => _show_birth_date; private set => _show_birth_date = value; }
        public bool ShowLocation { get => _show_location; private set => _show_location = value; }
        public bool PublicMetricsVisibility { get => _public_metrics_visibility; private set => _public_metrics_visibility = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public ProfileSettings(ProfileSettings other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other), "\"ProfileStoreChain Settings\" cannot be null.");
            _profile_id = other._profile_id; _profile_guid = other._profile_guid; _is_public = other._is_public; _is_kids_profile = other._is_kids_profile; _maturity_rating = other._maturity_rating; _allow_comments = other._allow_comments; _allow_messages = other._allow_messages; _show_email = other._show_email; _show_phone = other._show_phone; _show_birth_date = other._show_birth_date; _show_location = other._show_location; _public_metrics_visibility = other._public_metrics_visibility; _created_at = other._created_at; _updated_at = other._updated_at; _row_version = other._row_version;
        }

        private ProfileSettings(long profileId, Guid profileGuid, bool isPublic, bool isKidsProfile, long? maturityRating, bool allowComments, bool allowMessages, bool showEmail, bool showPhone, bool showBirthDate, bool showLocation, bool publicMetricsVisibility, DateTime createdAt, DateTime updatedAt, byte[] rowVersion)
        {
            if (profileId < 1)
                throw new ArgumentOutOfRangeException(nameof(profileId), "\"profile id\" must be positive.");
            if (profileGuid == Guid.Empty)
                throw new ArgumentException("\"profile guid\" cannot be empty.", nameof(profileGuid));
            if (maturityRating is not null && maturityRating < 0)
                throw new ArgumentOutOfRangeException(nameof(maturityRating), "\"maturity rating\" must be non-negative.");
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (rowVersion is null)
                throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");

            _profile_id = profileId;
            _profile_guid = profileGuid;
            _is_public = isPublic;
            _is_kids_profile = isKidsProfile;
            _maturity_rating = maturityRating;
            _allow_comments = allowComments;
            _allow_messages = allowMessages;
            _show_email = showEmail;
            _show_phone = showPhone;
            _show_birth_date = showBirthDate;
            _show_location = showLocation;
            _public_metrics_visibility = publicMetricsVisibility;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _row_version = rowVersion;
        }

        private ProfileSettings(long profileId, Guid profileGuid, DateTime updateTime)
        {
            _profile_id = profileId;
            _profile_guid = profileGuid;
            _is_public = true;
            _allow_comments = true;
            _allow_messages = true;
            _public_metrics_visibility = true;
            _created_at = updateTime;
            _updated_at = updateTime;
        }

        public static ProfileSettings Create(long profileId, Guid profileGuid, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            if (profileId < 1)
                throw new ArgumentOutOfRangeException(nameof(profileId), "\"profile id\" must be positive.");
            if (profileGuid == Guid.Empty)
                throw new ArgumentException("\"profile guid\" cannot be empty.", nameof(profileGuid));
            return new ProfileSettings(profileId, profileGuid, updateTime);
        }

        public static ProfileSettings ReconstituteFromDB(long profileId, Guid profileGuid, bool isPublic, bool isKidsProfile, long? maturityRating, bool allowComments, bool allowMessages, bool showEmail, bool showPhone, bool showBirthDate, bool showLocation, bool publicMetricsVisibility, DateTime createdAt, DateTime updatedAt, byte[] rowVersion)
            => new ProfileSettings(profileId, profileGuid, isPublic, isKidsProfile, maturityRating, allowComments, allowMessages, showEmail, showPhone, showBirthDate, showLocation, publicMetricsVisibility, createdAt, updatedAt, rowVersion);

        public ProfileSettingsSnapshot ToSnapshot() => new ProfileSettingsSnapshot(_profile_id, _profile_guid, _is_public, _is_kids_profile, _maturity_rating, _allow_comments, _allow_messages, _show_email, _show_phone, _show_birth_date, _show_location, _public_metrics_visibility, _created_at, _updated_at, _row_version);
        public ProfileSettingsComparisonKey ToComparisonKey() => new ProfileSettingsComparisonKey(_profile_id);
        public void SetPublic(bool value, DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_public == value) return; _is_public = value; _updated_at = updateTime; }
        public void SetKidsProfile(bool value, DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_kids_profile == value) return; _is_kids_profile = value; _updated_at = updateTime; }
        public void ChangeMaturityRating(long? maturityRating, DateTime updateTime) { ValidateUtcNow(updateTime); if (maturityRating is not null && maturityRating < 0) throw new ArgumentOutOfRangeException(nameof(maturityRating), "\"maturity rating\" must be non-negative."); if (_maturity_rating == maturityRating) return; _maturity_rating = maturityRating; _updated_at = updateTime; }
        public void AllowComments_(DateTime updateTime) { ValidateUtcNow(updateTime); if (_allow_comments) return; _allow_comments = true; _updated_at = updateTime; }
        public void DisallowComments(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_allow_comments) return; _allow_comments = false; _updated_at = updateTime; }
        public void AllowMessages_(DateTime updateTime) { ValidateUtcNow(updateTime); if (_allow_messages) return; _allow_messages = true; _updated_at = updateTime; }
        public void DisallowMessages(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_allow_messages) return; _allow_messages = false; _updated_at = updateTime; }
        public void ShowEmailAddress(DateTime updateTime) { ValidateUtcNow(updateTime); if (_show_email) return; _show_email = true; _updated_at = updateTime; }
        public void HideEmailAddress(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_show_email) return; _show_email = false; _updated_at = updateTime; }
        public void ShowPhoneNumber(DateTime updateTime) { ValidateUtcNow(updateTime); if (_show_phone) return; _show_phone = true; _updated_at = updateTime; }
        public void HidePhoneNumber(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_show_phone) return; _show_phone = false; _updated_at = updateTime; }
        public void ShowBirthDate_(DateTime updateTime) { ValidateUtcNow(updateTime); if (_show_birth_date) return; _show_birth_date = true; _updated_at = updateTime; }
        public void HideBirthDate(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_show_birth_date) return; _show_birth_date = false; _updated_at = updateTime; }
        public void ShowLocation_(DateTime updateTime) { ValidateUtcNow(updateTime); if (_show_location) return; _show_location = true; _updated_at = updateTime; }
        public void HideLocation(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_show_location) return; _show_location = false; _updated_at = updateTime; }
        public void SetPublicMetricsVisibility(bool value, DateTime updateTime) { ValidateUtcNow(updateTime); if (_public_metrics_visibility == value) return; _public_metrics_visibility = value; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        public override bool Equals(object? obj) => obj is ProfileSettings profileSettings && Equals(profileSettings);
        public bool Equals(ProfileSettings? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _profile_id == other._profile_id && _profile_guid == other._profile_guid && _is_public == other._is_public && _is_kids_profile == other._is_kids_profile && _maturity_rating == other._maturity_rating && _allow_comments == other._allow_comments && _allow_messages == other._allow_messages && _show_email == other._show_email && _show_phone == other._show_phone && _show_birth_date == other._show_birth_date && _show_location == other._show_location && _public_metrics_visibility == other._public_metrics_visibility && _created_at == other._created_at && _updated_at == other._updated_at && SequenceEqual(_row_version, other._row_version); }
        public static bool Equals(ProfileSettings? left, ProfileSettings? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left.Equals(right); }
        public bool ComparisonKeyEquals(object? obj) => obj is ProfileSettings profileSettings && ComparisonKeyEquals(profileSettings);
        public bool ComparisonKeyEquals(ProfileSettings? other) { if (other is null) return false; if (ReferenceEquals(this, other)) return true; return _profile_id == other._profile_id; }
        public static bool ComparisonKeyEquals(ProfileSettings? left, ProfileSettings? right) { if (ReferenceEquals(left, right)) return true; if (left is null || right is null) return false; return left._profile_id == right._profile_id; }
        public static bool operator ==(ProfileSettings? left, ProfileSettings? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(ProfileSettings? left, ProfileSettings? right) => !(left == right);
        public override int GetHashCode() { var hash = new HashCode(); hash.Add(_profile_id); hash.Add(_profile_guid); hash.Add(_is_public); hash.Add(_is_kids_profile); hash.Add(_maturity_rating); hash.Add(_allow_comments); hash.Add(_allow_messages); hash.Add(_show_email); hash.Add(_show_phone); hash.Add(_show_birth_date); hash.Add(_show_location); hash.Add(_public_metrics_visibility); hash.Add(_created_at); hash.Add(_updated_at); hash.AddBytes(_row_version); return hash.ToHashCode(); }
        public static int GetHashCode(ProfileSettings obj) => obj?.GetHashCode() ?? 0;
        public int GetHashCodeComparisonKey() => _profile_id.GetHashCode();
        public static int ComparisonKeyGetHashCode(ProfileSettings obj) => obj._profile_id.GetHashCode();
        public static bool SequenceEqual(byte[]? x, byte[]? y) { if (ReferenceEquals(x, y)) return true; if (x is null || y is null) return false; return x.AsSpan().SequenceEqual(y); }
        public static readonly IEqualityComparer<ProfileSettings> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<ProfileSettings> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<ProfileSettings> { public bool Equals(ProfileSettings? left, ProfileSettings? right) => ProfileSettings.Equals(left, right); public int GetHashCode(ProfileSettings obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<ProfileSettings> { public bool Equals(ProfileSettings? left, ProfileSettings? right) => ProfileSettings.ComparisonKeyEquals(left, right); public int GetHashCode(ProfileSettings obj) => obj.GetHashCodeComparisonKey(); }
    }

    #endregion



}
