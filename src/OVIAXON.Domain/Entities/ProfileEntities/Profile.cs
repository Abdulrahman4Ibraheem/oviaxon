namespace OVIAXON.Domain.Entities
{


    #region ================================= PROFILE =================================

    public sealed record ProfileComparisonKey(string NormalizedFullName, long AccountId, bool IsPrimary);

    public sealed record ProfileSnapshot(
        long ID,
        Guid GUID,
        long AccountId,
        Guid AccountGuid,
        long? AvatarMediaId,
        Guid? AvatarMediaGuid,
        long? CoverMediaId,
        Guid? CoverMediaGuid,
        long? BannerMediaId,
        Guid? BannerMediaGuid,
        long ProfileType,
        string FirstName,
        string LastName,
        string DisplayName,
        string NormalizedFullName,
        string? ShortName,
        string? NickName,
        string? Headline,
        string? About,
        string? Bio,
        string? WebsiteUrl,
        string? ProfileUrl,
        string? BlogUrl,
        long Gender,
        DateOnly? BirthDate,
        long? AgeRange,
        string? Pronouns,
        long? RelationshipStatus,
        long? LocationRegion,
        long? LocationCountry,
        long? LocationCity,
        string? Hometown,
        short? Timezone,
        string? Locale,
        string? JobTitle,
        string? Department,
        string? CompanyName,
        string? OrganizationName,
        string? Occupation,
        string? WorkEmail,
        string? WorkPhone,
        string? OfficeLocation,
        string? EmployeeId,
        bool VerifiedBadge,
        bool ProfilePinEnabled,
        bool ProfileLocked,
        bool IsActive,
        bool IsPrimary,
        bool IsVerified,
        DateTime? VerifiedAt,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        DateTime? DeletedAt,
        long Status,
        long? UpdatedByAccountId,
        byte[] RowVersion
    );

    public class Profile
    {
        private const int MaxNameLength = 255;
        private const int MaxHeadlineLength = 512;
        private const int MaxAboutLength = 1024;
        private const int MaxBioLength = 4000;
        private const int MaxUrlLength = 2048;
        private const int MaxPronounsLength = 50;
        private const int MaxHometownLength = 255;
        private const int MaxLocaleLength = 50;
        private const int MaxWorkFieldLength = 255;
        private const int MaxWorkEmailLength = 320;
        private const int MaxWorkPhoneLength = 20;
        private const int MaxOfficeLocationLength = 255;
        private const int MaxEmployeeIdLength = 100;

        private long _ID;
        private Guid _GUID;
        private long _account_id;
        private Guid _account_guid;
        private long? _avatar_media_id;
        private Guid? _avatar_media_guid;
        private long? _cover_media_id;
        private Guid? _cover_media_guid;
        private long? _banner_media_id;
        private Guid? _banner_media_guid;
        private long _profile_type;
        private string _first_name;
        private string _last_name;
        private string _display_name;
        private string _normalized_full_name;
        private string? _short_name;
        private string? _nick_name;
        private string? _headline;
        private string? _about;
        private string? _bio;
        private string? _website_url;
        private string? _profile_url;
        private string? _blog_url;
        private long _gender;
        private DateOnly? _birth_date;
        private long? _age_range;
        private string? _pronouns;
        private long? _relationship_status;
        private long? _location_region;
        private long? _location_country;
        private long? _location_city;
        private string? _hometown;
        private short? _timezone;
        private string? _locale;
        private string? _job_title;
        private string? _department;
        private string? _company_name;
        private string? _organization_name;
        private string? _occupation;
        private string? _work_email;
        private string? _work_phone;
        private string? _office_location;
        private string? _employee_id;
        private bool _verified_badge;
        private bool _profile_pin_enabled;
        private bool _profile_locked;
        private bool _is_active;
        private bool _is_primary;
        private bool _is_verified;
        private DateTime? _verified_at;
        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private long _status;
        private long? _updated_by_account_id;
        private byte[] _row_version;

        private struct IDs { public long _previous_ID; public long _new_ID; }
        private struct GUIDs { public Guid _previous_GUID; public Guid _new_GUID; }
        private IDs _IDs;
        private GUIDs _GUIDs;

        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }
        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }
        public long? AvatarMediaId { get => _avatar_media_id; private set => _avatar_media_id = value; }
        public Guid? AvatarMediaGuid { get => _avatar_media_guid; private set => _avatar_media_guid = value; }
        public long? CoverMediaId { get => _cover_media_id; private set => _cover_media_id = value; }
        public Guid? CoverMediaGuid { get => _cover_media_guid; private set => _cover_media_guid = value; }
        public long? BannerMediaId { get => _banner_media_id; private set => _banner_media_id = value; }
        public Guid? BannerMediaGuid { get => _banner_media_guid; private set => _banner_media_guid = value; }
        public long ProfileType { get => _profile_type; private set => _profile_type = value; }
        public string FirstName { get => _first_name; private set => _first_name = value; }
        public string LastName { get => _last_name; private set => _last_name = value; }
        public string DisplayName { get => _display_name; private set => _display_name = value; }
        public string NormalizedFullName { get => _normalized_full_name; private set => _normalized_full_name = value; }
        public string? ShortName { get => _short_name; private set => _short_name = value; }
        public string? NickName { get => _nick_name; private set => _nick_name = value; }
        public string? Headline { get => _headline; private set => _headline = value; }
        public string? About { get => _about; private set => _about = value; }
        public string? Bio { get => _bio; private set => _bio = value; }
        public string? WebsiteUrl { get => _website_url; private set => _website_url = value; }
        public string? ProfileUrl { get => _profile_url; private set => _profile_url = value; }
        public string? BlogUrl { get => _blog_url; private set => _blog_url = value; }
        public long Gender { get => _gender; private set => _gender = value; }
        public DateOnly? BirthDate { get => _birth_date; private set => _birth_date = value; }
        public long? AgeRange { get => _age_range; private set => _age_range = value; }
        public string? Pronouns { get => _pronouns; private set => _pronouns = value; }
        public long? RelationshipStatus { get => _relationship_status; private set => _relationship_status = value; }
        public long? LocationRegion { get => _location_region; private set => _location_region = value; }
        public long? LocationCountry { get => _location_country; private set => _location_country = value; }
        public long? LocationCity { get => _location_city; private set => _location_city = value; }
        public string? Hometown { get => _hometown; private set => _hometown = value; }
        public short? Timezone { get => _timezone; private set => _timezone = value; }
        public string? Locale { get => _locale; private set => _locale = value; }
        public string? JobTitle { get => _job_title; private set => _job_title = value; }
        public string? Department { get => _department; private set => _department = value; }
        public string? CompanyName { get => _company_name; private set => _company_name = value; }
        public string? OrganizationName { get => _organization_name; private set => _organization_name = value; }
        public string? Occupation { get => _occupation; private set => _occupation = value; }
        public string? WorkEmail { get => _work_email; private set => _work_email = value; }
        public string? WorkPhone { get => _work_phone; private set => _work_phone = value; }
        public string? OfficeLocation { get => _office_location; private set => _office_location = value; }
        public string? EmployeeId { get => _employee_id; private set => _employee_id = value; }
        public bool VerifiedBadge { get => _verified_badge; private set => _verified_badge = value; }
        public bool ProfilePinEnabled { get => _profile_pin_enabled; private set => _profile_pin_enabled = value; }
        public bool ProfileLocked { get => _profile_locked; private set => _profile_locked = value; }
        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }
        public bool IsVerified { get => _is_verified; private set => _is_verified = value; }
        public DateTime? VerifiedAt { get => _verified_at; private set => _verified_at = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public long Status { get => _status; private set => _status = value; }
        public long? UpdatedByAccountId { get => _updated_by_account_id; private set => _updated_by_account_id = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }

        public Profile(Profile newProfile)
        {
            if (newProfile is null)
                throw new ArgumentNullException(nameof(newProfile), "\"ProfileStoreChain\" cannot be null.");

            _ID = newProfile._ID;
            _GUID = newProfile._GUID;
            _account_id = newProfile._account_id;
            _account_guid = newProfile._account_guid;
            _avatar_media_id = newProfile._avatar_media_id;
            _avatar_media_guid = newProfile._avatar_media_guid;
            _cover_media_id = newProfile._cover_media_id;
            _cover_media_guid = newProfile._cover_media_guid;
            _banner_media_id = newProfile._banner_media_id;
            _banner_media_guid = newProfile._banner_media_guid;
            _profile_type = newProfile._profile_type;
            _first_name = newProfile._first_name;
            _last_name = newProfile._last_name;
            _display_name = newProfile._display_name;
            _normalized_full_name = newProfile._normalized_full_name;
            _short_name = newProfile._short_name;
            _nick_name = newProfile._nick_name;
            _headline = newProfile._headline;
            _about = newProfile._about;
            _bio = newProfile._bio;
            _website_url = newProfile._website_url;
            _profile_url = newProfile._profile_url;
            _blog_url = newProfile._blog_url;
            _gender = newProfile._gender;
            _birth_date = newProfile._birth_date;
            _age_range = newProfile._age_range;
            _pronouns = newProfile._pronouns;
            _relationship_status = newProfile._relationship_status;
            _location_region = newProfile._location_region;
            _location_country = newProfile._location_country;
            _location_city = newProfile._location_city;
            _hometown = newProfile._hometown;
            _timezone = newProfile._timezone;
            _locale = newProfile._locale;
            _job_title = newProfile._job_title;
            _department = newProfile._department;
            _company_name = newProfile._company_name;
            _organization_name = newProfile._organization_name;
            _occupation = newProfile._occupation;
            _work_email = newProfile._work_email;
            _work_phone = newProfile._work_phone;
            _office_location = newProfile._office_location;
            _employee_id = newProfile._employee_id;
            _verified_badge = newProfile._verified_badge;
            _profile_pin_enabled = newProfile._profile_pin_enabled;
            _profile_locked = newProfile._profile_locked;
            _is_active = newProfile._is_active;
            _is_primary = newProfile._is_primary;
            _is_verified = newProfile._is_verified;
            _verified_at = newProfile._verified_at;
            _created_at = newProfile._created_at;
            _updated_at = newProfile._updated_at;
            _deleted_at = newProfile._deleted_at;
            _status = newProfile._status;
            _updated_by_account_id = newProfile._updated_by_account_id;
            _row_version = newProfile._row_version;
        }


        private Profile(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long? avatarMediaId,
            Guid? avatarMediaGuid,
            long? coverMediaId,
            Guid? coverMediaGuid,
            long? bannerMediaId,
            Guid? bannerMediaGuid,
            long profileType,
            string firstName,
            string lastName,
            string displayName,
            string normalizedFullName,
            string? shortName,
            string? nickName,
            string? headline,
            string? about,
            string? bio,
            string? websiteUrl,
            string? profileUrl,
            string? blogUrl,
            long gender,
            DateOnly? birthDate,
            long? ageRange,
            string? pronouns,
            long? relationshipStatus,
            long? locationRegion,
            long? locationCountry,
            long? locationCity,
            string? hometown,
            short? timezone,
            string? locale,
            string? jobTitle,
            string? department,
            string? companyName,
            string? organizationName,
            string? occupation,
            string? workEmail,
            string? workPhone,
            string? officeLocation,
            string? employeeId,
            bool verifiedBadge,
            bool profilePinEnabled,
            bool profileLocked,
            bool isActive,
            bool isPrimary,
            bool isVerified,
            DateTime? verifiedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status,
            long? updatedByAccountId,
            byte[] rowVersion)
        {
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (avatarMediaId is not null && avatarMediaId < 1)
                throw new ArgumentOutOfRangeException(nameof(avatarMediaId), "\"avatar media id\" must be positive.");
            if (avatarMediaGuid is not null && avatarMediaGuid == Guid.Empty)
                throw new ArgumentException("\"avatar media guid\" cannot be empty.", nameof(avatarMediaGuid));
            
            if (coverMediaId is not null && coverMediaId < 1)
                throw new ArgumentOutOfRangeException(nameof(coverMediaId), "\"cover media id\" must be positive.");
            
            if (coverMediaGuid is not null && coverMediaGuid == Guid.Empty)
                throw new ArgumentException("\"cover media guid\" cannot be empty.", nameof(coverMediaGuid));
            
            if (bannerMediaId is not null && bannerMediaId < 1)
                throw new ArgumentOutOfRangeException(nameof(bannerMediaId), "\"banner media id\" must be positive.");
            
            if (bannerMediaGuid is not null && bannerMediaGuid == Guid.Empty)
                throw new ArgumentException("\"banner media guid\" cannot be empty.", nameof(bannerMediaGuid));
            
            if (profileType < 1)
                throw new ArgumentOutOfRangeException(nameof(profileType), "\"profile type\" must be positive.");
            ValidateRequiredText(firstName, MaxNameLength, "first name");
            ValidateRequiredText(lastName, MaxNameLength, "last name");
            ValidateRequiredText(displayName, MaxNameLength, "display name");
            ValidateRequiredText(normalizedFullName, MaxNameLength, "normalized full name");
            ValidateOptionalText(shortName, MaxNameLength, "short name");
            ValidateOptionalText(nickName, MaxNameLength, "nick name");
            ValidateOptionalText(headline, MaxHeadlineLength, "headline");
            ValidateOptionalText(about, MaxAboutLength, "about");
            ValidateOptionalText(bio, MaxBioLength, "bio");
            ValidateOptionalText(websiteUrl, MaxUrlLength, "website url");
            ValidateOptionalText(profileUrl, MaxUrlLength, "profile url");
            ValidateOptionalText(blogUrl, MaxUrlLength, "blog url");
            if (gender < 0)
                throw new ArgumentOutOfRangeException(nameof(gender), "\"gender\" must be non-negative.");
            if (ageRange is not null && ageRange < 0)
                throw new ArgumentOutOfRangeException(nameof(ageRange), "\"age range\" must be non-negative.");
            ValidateOptionalText(pronouns, MaxPronounsLength, "pronouns");
            if (relationshipStatus is not null && relationshipStatus < 0)
                throw new ArgumentOutOfRangeException(nameof(relationshipStatus), "\"relationship status\" must be non-negative.");
            if (locationRegion is not null && locationRegion < 1)
                throw new ArgumentOutOfRangeException(nameof(locationRegion), "\"location region\" must be positive.");
            if (locationCountry is not null && locationCountry < 1)
                throw new ArgumentOutOfRangeException(nameof(locationCountry), "\"location country\" must be positive.");
            if (locationCity is not null && locationCity < 1)
                throw new ArgumentOutOfRangeException(nameof(locationCity), "\"location city\" must be positive.");
            ValidateOptionalText(hometown, MaxHometownLength, "hometown");
            if (timezone is not null && timezone < 0)
                throw new ArgumentOutOfRangeException(nameof(timezone), "\"timezone\" must be non-negative.");
            ValidateOptionalText(locale, MaxLocaleLength, "locale");
            ValidateOptionalText(jobTitle, MaxWorkFieldLength, "job title");
            ValidateOptionalText(department, MaxWorkFieldLength, "department");
            ValidateOptionalText(companyName, MaxWorkFieldLength, "company name");
            ValidateOptionalText(organizationName, MaxWorkFieldLength, "organization name");
            ValidateOptionalText(occupation, MaxWorkFieldLength, "occupation");
            ValidateOptionalText(workEmail, MaxWorkEmailLength, "work email");
            ValidateOptionalText(workPhone, MaxWorkPhoneLength, "work phone");
            ValidateOptionalText(officeLocation, MaxOfficeLocationLength, "office location");
            ValidateOptionalText(employeeId, MaxEmployeeIdLength, "employee id");
            if (verifiedAt is not null && verifiedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(verifiedAt), "\"verified at\" cannot be in the future.");
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");
            if (deletedAt is not null && deletedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(deletedAt), "\"deleted at\" cannot be in the future.");
            if (updatedByAccountId is not null && updatedByAccountId < 1)
                throw new ArgumentOutOfRangeException(nameof(updatedByAccountId), "\"updated by account id\" must be positive.");
            if (rowVersion is null)
                throw new ArgumentNullException(nameof(rowVersion), "\"row version\" cannot be null.");

            _ID = id;
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _avatar_media_id = avatarMediaId;
            _avatar_media_guid = avatarMediaGuid;
            _cover_media_id = coverMediaId;
            _cover_media_guid = coverMediaGuid;
            _banner_media_id = bannerMediaId;
            _banner_media_guid = bannerMediaGuid;
            _profile_type = profileType;
            _first_name = firstName.Trim();
            _last_name = lastName.Trim();
            _display_name = displayName.Trim();
            _normalized_full_name = NormalizeFullName(normalizedFullName);
            _short_name = NormalizeNullableText(shortName);
            _nick_name = NormalizeNullableText(nickName);
            _headline = NormalizeNullableText(headline);
            _about = NormalizeNullableText(about);
            _bio = NormalizeNullableText(bio);
            _website_url = NormalizeNullableText(websiteUrl);
            _profile_url = NormalizeNullableText(profileUrl);
            _blog_url = NormalizeNullableText(blogUrl);
            _gender = gender;
            _birth_date = birthDate;
            _age_range = ageRange;
            _pronouns = NormalizeNullableText(pronouns);
            _relationship_status = relationshipStatus;
            _location_region = locationRegion;
            _location_country = locationCountry;
            _location_city = locationCity;
            _hometown = NormalizeNullableText(hometown);
            _timezone = timezone;
            _locale = NormalizeNullableText(locale);
            _job_title = NormalizeNullableText(jobTitle);
            _department = NormalizeNullableText(department);
            _company_name = NormalizeNullableText(companyName);
            _organization_name = NormalizeNullableText(organizationName);
            _occupation = NormalizeNullableText(occupation);
            _work_email = NormalizeNullableText(workEmail);
            _work_phone = NormalizeNullableText(workPhone);
            _office_location = NormalizeNullableText(officeLocation);
            _employee_id = NormalizeNullableText(employeeId);
            _verified_badge = verifiedBadge;
            _profile_pin_enabled = profilePinEnabled;
            _profile_locked = profileLocked;
            _is_active = isActive;
            _is_primary = isPrimary;
            _is_verified = isVerified;
            _verified_at = verifiedAt;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;
            _updated_by_account_id = updatedByAccountId;
            _row_version = rowVersion;
        }

        private Profile(long accountId, Guid accountGuid, long profileType, string firstName, string lastName, string displayName, string normalizedFullName, DateTime updateTime, bool isActive, bool isPrimary, bool isVerified, long gender = 0)
        {
            _account_id = accountId;
            _account_guid = accountGuid;
            _profile_type = profileType;
            _first_name = firstName.Trim();
            _last_name = lastName.Trim();
            _display_name = displayName.Trim();
            _normalized_full_name = NormalizeFullName(normalizedFullName);
            _gender = gender;
            _verified_badge = false;
            _profile_pin_enabled = false;
            _profile_locked = false;
            _is_active = isActive;
            _is_primary = isPrimary;
            _is_verified = isVerified;
            _created_at = updateTime;
            _updated_at = updateTime;
            _status = isActive ? 1 : 0;
        }

        public static Profile Create(long accountId, Guid accountGuid, long profileType, string firstName, string lastName, string displayName, DateTime updateTime, long gender = 0, bool isPrimary = false)
        {
            ValidateUtcNow(updateTime);
            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");
            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));
            if (profileType < 1)
                throw new ArgumentOutOfRangeException(nameof(profileType), "\"profile type\" must be positive.");
            ValidateRequiredText(firstName, MaxNameLength, "first name");
            ValidateRequiredText(lastName, MaxNameLength, "last name");
            ValidateRequiredText(displayName, MaxNameLength, "display name");

            string normalizedFullName = NormalizeFullName($"{firstName} {lastName}");
            return new Profile(accountId, accountGuid, profileType, firstName, lastName, displayName, normalizedFullName, updateTime, true, isPrimary, false, gender);
        }

        public static Profile ReconstituteFromDB(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long? avatarMediaId,
            Guid? avatarMediaGuid,
            long? coverMediaId,
            Guid? coverMediaGuid,
            long? bannerMediaId,
            Guid? bannerMediaGuid,
            long profileType,
            string firstName,
            string lastName,
            string displayName,
            string normalizedFullName,
            string? shortName,
            string? nickName,
            string? headline,
            string? about,
            string? bio,
            string? websiteUrl,
            string? profileUrl,
            string? blogUrl,
            long gender,
            DateOnly? birthDate,
            long? ageRange,
            string? pronouns,
            long? relationshipStatus,
            long? locationRegion,
            long? locationCountry,
            long? locationCity,
            string? hometown,
            short? timezone,
            string? locale,
            string? jobTitle,
            string? department,
            string? companyName,
            string? organizationName,
            string? occupation,
            string? workEmail,
            string? workPhone,
            string? officeLocation,
            string? employeeId,
            bool verifiedBadge,
            bool profilePinEnabled,
            bool profileLocked,
            bool isActive,
            bool isPrimary,
            bool isVerified,
            DateTime? verifiedAt,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status,
            long? updatedByAccountId,
            byte[] rowVersion)
            => new Profile(id, guid, accountId, accountGuid, avatarMediaId, avatarMediaGuid, coverMediaId, coverMediaGuid, bannerMediaId, bannerMediaGuid, profileType, firstName, lastName, displayName, normalizedFullName, shortName, nickName, headline, about, bio, websiteUrl, profileUrl, blogUrl, gender, birthDate, ageRange, pronouns, relationshipStatus, locationRegion, locationCountry, locationCity, hometown, timezone, locale, jobTitle, department, companyName, organizationName, occupation, workEmail, workPhone, officeLocation, employeeId, verifiedBadge, profilePinEnabled, profileLocked, isActive, isPrimary, isVerified, verifiedAt, createdAt, updatedAt, deletedAt, status, updatedByAccountId, rowVersion);

        public ProfileSnapshot ToSnapshot() => new ProfileSnapshot(_ID, _GUID, _account_id, _account_guid, _avatar_media_id, _avatar_media_guid, _cover_media_id, _cover_media_guid, _banner_media_id, _banner_media_guid, _profile_type, _first_name, _last_name, _display_name, _normalized_full_name, _short_name, _nick_name, _headline, _about, _bio, _website_url, _profile_url, _blog_url, _gender, _birth_date, _age_range, _pronouns, _relationship_status, _location_region, _location_country, _location_city, _hometown, _timezone, _locale, _job_title, _department, _company_name, _organization_name, _occupation, _work_email, _work_phone, _office_location, _employee_id, _verified_badge, _profile_pin_enabled, _profile_locked, _is_active, _is_primary, _is_verified, _verified_at, _created_at, _updated_at, _deleted_at, _status, _updated_by_account_id, _row_version);
        public ProfileComparisonKey ToComparisonKey() => new ProfileComparisonKey(_normalized_full_name, _account_id, _is_primary);

        public void GiveAlternativeID_DbImigrationCaseOnly(long id)
        {
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");

            _IDs._previous_ID = _ID;
            _IDs._new_ID = id;
        }
        public bool ApplyNewID() { if (_IDs._new_ID > 0) { _ID = _IDs._new_ID; return true; } return false; }
        public bool ReturnOldID() { if (_IDs._previous_ID > 0) { _ID = _IDs._previous_ID; return true; } return false; }
        public void GiveAlternativeGUID_DbImigrationCaseOnly(Guid guid)
        {
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));
            _GUIDs._previous_GUID = _GUID;
            _GUIDs._new_GUID = guid;
        }
        public bool ApplyNewGUID() { if (_GUIDs._new_GUID != Guid.Empty) { _GUID = _GUIDs._new_GUID; return true; } return false; }
        public bool ReturnOldGUID() { if (_GUIDs._previous_GUID != Guid.Empty) { _GUID = _GUIDs._previous_GUID; return true; } return false; }

        public void ChangeNames(string firstName, string lastName, string displayName, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            ValidateRequiredText(firstName, MaxNameLength, "first name");
            ValidateRequiredText(lastName, MaxNameLength, "last name");
            ValidateRequiredText(displayName, MaxNameLength, "display name");

            var normalizedFullName = NormalizeFullName($"{firstName} {lastName}");
            if (_first_name == firstName.Trim() && _last_name == lastName.Trim() && _display_name == displayName.Trim() && _normalized_full_name == normalizedFullName)
                return;

            _first_name = firstName.Trim();
            _last_name = lastName.Trim();
            _display_name = displayName.Trim();
            _normalized_full_name = normalizedFullName;
            _updated_at = updateTime;
        }

        public void ChangeHeadline(string? headline, DateTime updateTime) { ValidateUtcNow(updateTime); headline = NormalizeNullableText(headline); ValidateOptionalText(headline, MaxHeadlineLength, "headline"); if (_headline == headline) return; _headline = headline; _updated_at = updateTime; }
        public void ChangeAbout(string? about, DateTime updateTime) { ValidateUtcNow(updateTime); about = NormalizeNullableText(about); ValidateOptionalText(about, MaxAboutLength, "about"); if (_about == about) return; _about = about; _updated_at = updateTime; }
        public void ChangeBio(string? bio, DateTime updateTime) { ValidateUtcNow(updateTime); bio = NormalizeNullableText(bio); ValidateOptionalText(bio, MaxBioLength, "bio"); if (_bio == bio) return; _bio = bio; _updated_at = updateTime; }
        public void ChangeVerifiedBadge(bool verifiedBadge, DateTime updateTime) { ValidateUtcNow(updateTime); if (_verified_badge == verifiedBadge) return; _verified_badge = verifiedBadge; _updated_at = updateTime; }
        public void ChangeProfilePinEnabled(bool enabled, DateTime updateTime) { ValidateUtcNow(updateTime); if (_profile_pin_enabled == enabled) return; _profile_pin_enabled = enabled; _updated_at = updateTime; }
        public void ChangeProfileLocked(bool locked, DateTime updateTime) { ValidateUtcNow(updateTime); if (_profile_locked == locked) return; _profile_locked = locked; _updated_at = updateTime; }
        public void Activate(DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_active) return; _is_active = true; _status |= 1; _updated_at = updateTime; }
        public void Deactivate(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_is_active) return; _is_active = false; _status &= ~1L; _updated_at = updateTime; }
        public void Prime(DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_primary) return; _is_primary = true; _status |= 2; _updated_at = updateTime; }
        public void Unprime(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_is_primary) return; _is_primary = false; _status &= ~2L; _updated_at = updateTime; }
        public void Verify(DateTime updateTime) { ValidateUtcNow(updateTime); if (_is_verified) return; _is_verified = true; _verified_at = updateTime; _updated_at = updateTime; }
        public void Unverify(DateTime updateTime) { ValidateUtcNow(updateTime); if (!_is_verified) return; _is_verified = false; _updated_at = updateTime; }
        public void ChangeStatus(long status, DateTime updateTime) { ValidateUtcNow(updateTime); if (_status == status) return; _status = status; _updated_at = updateTime; }
        public void AddStatusBitkey(long bitkey, DateTime updateTime) { ValidateUtcNow(updateTime); if ((_status & bitkey) == bitkey) return; _status |= bitkey; _updated_at = updateTime; }
        public void RemoveStatusBitkey(long bitkey, DateTime updateTime) { ValidateUtcNow(updateTime); if ((_status & bitkey) == 0) return; _status &= ~bitkey; _updated_at = updateTime; }
        public void UpdateTimestamp(DateTime updateTime) { ValidateUtcNow(updateTime); _updated_at = updateTime; }
        public void UpdateTimestampUTC() => _updated_at = DateTime.UtcNow;

        private static void ValidateRequiredText(string value, int maxLength, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"\"{fieldName}\" is required.", fieldName);
            if (value.Length > maxLength)
                throw new InvalidOperationException($"Maximum \"{fieldName}\" Length is {maxLength} characters.");
        }
        private static void ValidateOptionalText(string? value, int maxLength, string fieldName)
        {
            if (value is not null && value.Length > maxLength)
                throw new InvalidOperationException($"Maximum \"{fieldName}\" Length is {maxLength} characters.");
        }
        private static string? NormalizeNullableText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            return value.Trim();
        }
        private static string NormalizeFullName(string fullName) => fullName.Trim().ToLowerInvariant();
        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }

        public override bool Equals(object? obj) => obj is Profile profile && Equals(profile);
        public bool Equals(Profile? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;

            return _ID == other._ID
                && _GUID == other._GUID
                && _account_id == other._account_id
                && _account_guid == other._account_guid
                && _avatar_media_id == other._avatar_media_id
                && _avatar_media_guid == other._avatar_media_guid
                && _cover_media_id == other._cover_media_id
                && _cover_media_guid == other._cover_media_guid
                && _banner_media_id == other._banner_media_id
                && _banner_media_guid == other._banner_media_guid
                && _profile_type == other._profile_type
                && _first_name == other._first_name
                && _last_name == other._last_name
                && _display_name == other._display_name
                && _normalized_full_name == other._normalized_full_name
                && _short_name == other._short_name
                && _nick_name == other._nick_name
                && _headline == other._headline
                && _about == other._about
                && _bio == other._bio
                && _website_url == other._website_url
                && _profile_url == other._profile_url
                && _blog_url == other._blog_url
                && _gender == other._gender
                && _birth_date == other._birth_date
                && _age_range == other._age_range
                && _pronouns == other._pronouns
                && _relationship_status == other._relationship_status
                && _location_region == other._location_region
                && _location_country == other._location_country
                && _location_city == other._location_city
                && _hometown == other._hometown
                && _timezone == other._timezone
                && _locale == other._locale
                && _job_title == other._job_title
                && _department == other._department
                && _company_name == other._company_name
                && _organization_name == other._organization_name
                && _occupation == other._occupation
                && _work_email == other._work_email
                && _work_phone == other._work_phone
                && _office_location == other._office_location
                && _employee_id == other._employee_id
                && _verified_badge == other._verified_badge
                && _profile_pin_enabled == other._profile_pin_enabled
                && _profile_locked == other._profile_locked
                && _is_active == other._is_active
                && _is_primary == other._is_primary
                && _is_verified == other._is_verified
                && _verified_at == other._verified_at
                && _created_at == other._created_at
                && _updated_at == other._updated_at
                && _deleted_at == other._deleted_at
                && _status == other._status
                && _updated_by_account_id == other._updated_by_account_id
                && SequenceEqual(_row_version, other._row_version);
        }
        public static bool Equals(Profile? left, Profile? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }
        public bool ComparisonKeyEquals(object? obj) => obj is Profile profile && ComparisonKeyEquals(profile);
        public bool ComparisonKeyEquals(Profile? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;
            return string.Equals(_normalized_full_name, other._normalized_full_name, StringComparison.Ordinal)
                && _account_id == other._account_id
                && _is_primary == other._is_primary;
        }
        public static bool ComparisonKeyEquals(Profile? left, Profile? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return string.Equals(left._normalized_full_name, right._normalized_full_name, StringComparison.Ordinal)
                && left._account_id == right._account_id
                && left._is_primary == right._is_primary;
        }
        public static bool operator ==(Profile? left, Profile? right) { if (left is null && right is null) return true; if (left is null || right is null) return false; return Equals(left, right); }
        public static bool operator !=(Profile? left, Profile? right) => !(left == right);
        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_ID); hash.Add(_GUID); hash.Add(_account_id); hash.Add(_account_guid); hash.Add(_avatar_media_id); hash.Add(_avatar_media_guid); hash.Add(_cover_media_id); hash.Add(_cover_media_guid); hash.Add(_banner_media_id); hash.Add(_banner_media_guid); hash.Add(_profile_type); hash.Add(_first_name); hash.Add(_last_name); hash.Add(_display_name); hash.Add(_normalized_full_name, StringComparer.Ordinal); hash.Add(_short_name); hash.Add(_nick_name); hash.Add(_headline); hash.Add(_about); hash.Add(_bio); hash.Add(_website_url); hash.Add(_profile_url); hash.Add(_blog_url); hash.Add(_gender); hash.Add(_birth_date); hash.Add(_age_range); hash.Add(_pronouns); hash.Add(_relationship_status); hash.Add(_location_region); hash.Add(_location_country); hash.Add(_location_city); hash.Add(_hometown); hash.Add(_timezone); hash.Add(_locale); hash.Add(_job_title); hash.Add(_department); hash.Add(_company_name); hash.Add(_organization_name); hash.Add(_occupation); hash.Add(_work_email); hash.Add(_work_phone); hash.Add(_office_location); hash.Add(_employee_id); hash.Add(_verified_badge); hash.Add(_profile_pin_enabled); hash.Add(_profile_locked); hash.Add(_is_active); hash.Add(_is_primary); hash.Add(_is_verified); hash.Add(_verified_at); hash.Add(_created_at); hash.Add(_updated_at); hash.Add(_deleted_at); hash.Add(_status); hash.Add(_updated_by_account_id); hash.AddBytes(_row_version); return hash.ToHashCode();
        }
        public static int GetHashCode(Profile obj) => obj?.GetHashCode() ?? 0;
        public int GetHashCodeComparisonKey() => HashCode.Combine(StringComparer.Ordinal.GetHashCode(_normalized_full_name), _account_id, _is_primary);
        public static int ComparisonKeyGetHashCode(Profile obj) => HashCode.Combine(StringComparer.Ordinal.GetHashCode(obj._normalized_full_name), obj._account_id, obj._is_primary);
        public static bool SequenceEqual(byte[]? x, byte[]? y) { if (ReferenceEquals(x, y)) return true; if (x is null || y is null) return false; return x.AsSpan().SequenceEqual(y); }
        public static readonly IEqualityComparer<Profile> FullComparer = new FullEqualityComparer();
        public static readonly IEqualityComparer<Profile> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();
        private sealed class FullEqualityComparer : IEqualityComparer<Profile> { public bool Equals(Profile? left, Profile? right) => Profile.Equals(left, right); public int GetHashCode(Profile obj) => obj?.GetHashCode() ?? 0; }
        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Profile> { public bool Equals(Profile? left, Profile? right) => Profile.ComparisonKeyEquals(left, right); public int GetHashCode(Profile obj) => obj.GetHashCodeComparisonKey(); }
    }

    #endregion


}
