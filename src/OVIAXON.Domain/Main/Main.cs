
namespace OVIAXON.Domain.Entities
{


    public sealed record UserSnapshot(
    long ID,
    Guid GUID,
    string FirstName,
    string LastName,
    string DisplayName,
    string? Bio,
    long Gender,
    DateOnly BirthDate,
    long Age,
    long Request,
    long Entity,
    int Timezone,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    long Status,
    long? UpdatedBy,
    Dictionary<AddressComparisonKey, Address> UserAddresses,
    Dictionary<PhoneComparisonKey, Phone> UserPhones,
    Dictionary<EmailComparisonKey, Email> UserEmails
);

    public class User : IAggregateRoot
    {
        // =============================== CONSTS | PREFIELDS ==============================
        private const int MaxAddresses = 7;
        private const int MaxPhones = 7;
        private const int MaxEmails = 7;
        private const int MaxPasswords = 7;

        // ================================== USER FIELDS ==================================
        private long _ID;
        private Guid _GUID;

        private string _first_name;
        private string _last_name;
        private string _display_name;
        private string? _bio;

        private long _gender;
        private DateOnly _birth_date;

        //======= PERSISTED ========//
        private long _age;
        //======= PERSISTED ========//

        private long _request;
        private long _entity;

        private int _timezone;
        private DateTime _created_at;
        private DateTime _updated_at;
        private long _status;
        private bool _is_primary;
        private long? _updated_by;


        // ====== SPECIAL FIELDS ========
        private struct IDs
        {
            public long _previous_ID;
            public long _new_ID;
        }
        private struct GUIDs
        {
            public Guid _previous_GUID;
            public Guid _new_GUID;
        }

        private IDs _IDs;
        private GUIDs _GUIDs;


        // ================================== USER CONTACTS ==================================


        private Dictionary<AddressComparisonKey, Address> _addressesDictionary = new();
        private KeyValuePair<AddressComparisonKey, Address> _currentPrimaryAddress;

        private Dictionary<PhoneComparisonKey, Phone> _phonesDictionary = new();
        private KeyValuePair<PhoneComparisonKey, Phone> _currentPrimaryPhone;

        private Dictionary<EmailComparisonKey, Email> _emailsDictionary = new();
        private KeyValuePair<EmailComparisonKey, Email> _currentPrimaryEmail;

        private Dictionary<PasswordComparisonKey, Password> _passwordsDictionary = new();
        private KeyValuePair<PasswordComparisonKey, Password> _currentPrimaryPassword;


        // ================================== PROPERTIES ==================================
        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }

        public string FirstName { get => _first_name; private set => _first_name = value; }
        public string LastName { get => _last_name; private set => _last_name = value; }
        public string DisplayName { get => _display_name; private set => _display_name = value; }
        public string? Bio { get => _bio; private set => _bio = value; }

        public long Gender { get => _gender; private set => _gender = value; }
        public DateOnly BirthDate { get => _birth_date; private set => _birth_date = value; }

        public long Age { get => _age; private set => _age = value; }

        public long Request { get => _request; private set => _request = value; }
        public long Entity { get => _entity; private set => _entity = value; }

        public int Timezone { get => _timezone; private set => _timezone = value; }
        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long Status { get => _status; private set => _status = value; }
        public bool IsPrimary_ { get => _is_primary; private set => _is_primary = value; }
        public long? UpdatedBy { get => _updated_by; private set => _updated_by = value; }




        // ================================== USER CONTACTS ==================================

        public Dictionary<AddressComparisonKey, Address> Addresses { get => _addressesDictionary; private set => _addressesDictionary = value; }

        public Dictionary<PhoneComparisonKey, Phone> Phones { get => _phonesDictionary; private set => _phonesDictionary = value; }

        public Dictionary<EmailComparisonKey, Email> Emails { get => _emailsDictionary; private set => _emailsDictionary = value; }

        public Dictionary<PasswordComparisonKey, Password> Passwords { get => _passwordsDictionary; private set => _passwordsDictionary = value; }

        public KeyValuePair<AddressComparisonKey, Address>? CurrentAddress { get => _currentPrimaryAddress; private set => _currentPrimaryAddress.Value = value; }

        public KeyValuePair<PhoneComparisonKey, Phone>? CurrentPhone { get => _currentPrimaryPhone; private set => _currentPrimaryPhone = value; }

        public KeyValuePair<EmailComparisonKey, Email>? CurrentEmail { get => _currentPrimaryEmail; private set => _currentPrimaryEmail = value; }


        // ================================== COSTRUCTORS ==================================

        // =========== DE/HYDRATION CONSTRUCTOR =================
        private User(
long id, Guid guid, string firstName, string lastName, string displayName, string? bio, long gender,
DateOnly birthDate, long request, long entity, int timezone, DateTime createdAt, DateTime updatedAt,
long status, long? updatedBy)
        {
            // ID
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");

            // GUID
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));

            // First Name
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("\"first name\" is required.", nameof(firstName));
            if (firstName.Length > 255)
                throw new InvalidOperationException("Maximum \"first name\" Length is 255 characters.");

            // Last Name
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("\"last name\" is required.", nameof(lastName));
            if (lastName.Length > 255)
                throw new InvalidOperationException("Maximum \"last name\" Length is 255 characters.");

            // Display Name
            if (string.IsNullOrWhiteSpace(displayName))
                throw new ArgumentException("\"display name\" is required.", nameof(displayName));
            if (displayName.Length > 255)
                throw new InvalidOperationException("Maximum \"display name\" Length is 255 characters.");

            // Bio
            if (bio is not null && bio.Length > 4000)
                throw new InvalidOperationException("Maximum \"bio\" Length is 4000 characters.");

            // Birth Date
            if (entity == 0)
                if (birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
                    throw new ArgumentOutOfRangeException(nameof(birthDate), "\"birth date\" cannot be in the future.");

            // Time Zone
            if (timezone < 1)
                throw new ArgumentOutOfRangeException(nameof(timezone), "\"timezone\" must be positive.");
            if (timezone > 418)
                throw new ArgumentOutOfRangeException(nameof(timezone), "Maximum size of \"timezone\" is \"418\".");

            // Created At
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");

            // Updated At
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            // Updated By
            if (updatedBy != null && updatedBy < 1)
                throw new ArgumentOutOfRangeException(nameof(updatedBy), "\"updated by\" must be positive.");

            // ---------- USER ----------
            _ID = id;
            _GUID = guid;

            _first_name = firstName;
            _last_name = lastName;
            _display_name = displayName;
            _bio = bio;

            _gender = gender;
            _birth_date = birthDate;

            _request = request;
            _entity = entity;

            _timezone = timezone;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _status = status;

            _updated_by = updatedBy;

        }


        // =========== CREATION FACTORY COSTRUCTOR =================
        private User(string FirstName, string LastName, string DisplayName, long Gender,
DateOnly BirthDate, int Timezone, DateTime CreatedAt, DateTime UpdatedAt, long Status)
        {

            _first_name = FirstName;
            _last_name = LastName;
            _display_name = DisplayName;

            _gender = Gender;
            _birth_date = BirthDate;

            _timezone = Timezone;
            _created_at = CreatedAt;
            _updated_at = UpdatedAt;
            _status = Status;

        }


        // =========== CREATION FACTORY =================

        public User Create(string firstName, string lastName, long gender, DateOnly birthDate,
            int timezone, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            // First Name
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("\"first name\" is required.", nameof(firstName));
            if (firstName.Length > 255)
                throw new InvalidOperationException("Maximum \"first name\" Length is 255 characters.");

            // Last Name
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("\"last name\" is required.", nameof(lastName));
            if (lastName.Length > 255)
                throw new InvalidOperationException("Maximum \"last name\" Length is 255 characters.");

            // Birth Date
            if (birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
                throw new ArgumentOutOfRangeException(nameof(birthDate), "\"birth date\" cannot be in the future.");

            // Time Zone
            if (timezone < 1)
                throw new ArgumentOutOfRangeException(nameof(timezone), "\"timezone\" must be positive.");
            if (timezone > 418)
                throw new ArgumentOutOfRangeException(nameof(timezone), "Maximum size of \"timezone\" is \"418\".");


            return new User(
                FirstName: firstName,
                LastName: lastName,
                DisplayName: firstName,

                Gender: gender,
                BirthDate: birthDate,

                Timezone: timezone,
                CreatedAt: updateTime,
                UpdatedAt: updateTime,
                Status: UserStatus.Active | UserStatus.Primary

                );

        }


        // =========== FROM DATABASE FACTORY =================

        public static User ReconstituteFromDB(long id, Guid guid, string firstName, string lastName, string displayName, string? bio, long gender,
DateOnly birthDate, long request, long entity, int timezone, DateTime createdAt, DateTime updatedAt, long status,
long? updatedBy)
        {
            return new User(
                id,
                guid,
                firstName,
                lastName,
                displayName,
                bio,
                gender,
                birthDate,
                request,
                entity,
                timezone,
                createdAt,
                updatedAt,
                status,
                updatedBy
            );
        }


        // =========== SNAPSHOT =================
        public UserSnapshot ToSnapshot()
        {
            return new UserSnapshot(_ID, _GUID, _first_name, _last_name, _display_name, _bio,
                _gender, _birth_date, CalculateFullAge(DateOnly.FromDateTime(DateTime.UtcNow)),
                _request, _entity, _timezone, _created_at, _updated_at, _status, _updated_by,
                _addressesDictionary, _phonesDictionary, _emailsDictionary
            );
        }



        // ================================== BUSSINES RULES ==================================



        // ========== ID BUSSINES ========================================================
        public void GiveAlternativeID_DbImigrationCaseOnly(long id)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");

            _IDs._previous_ID = _ID;
            _IDs._new_ID = id;
        }
        public bool ApplyNewID()
        {
            if (_IDs._new_ID > 0)
            {
                _ID = _IDs._new_ID;
                return true;
            }
            return false;
        }
        public bool ReturnOldID()
        {
            if (_IDs._previous_ID > 0)
            {
                _ID = _IDs._previous_ID;
                return true;
            }
            return false;
        }



        // ========== GUID BUSSINES ========================================================
        public void GiveAlternativeGUID_DbImigrationCaseOnly(Guid guid)
        {
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));

            _GUIDs._previous_GUID = _GUID;
            _GUIDs._new_GUID = guid;
        }
        public bool ApplyNewGUID()
        {
            if (_GUIDs._new_GUID != Guid.Empty)
            {
                _GUID = _GUIDs._new_GUID;
                return true;
            }
            return false;

        }
        public bool ReturnOldGUID()
        {
            if (_GUIDs._previous_GUID != Guid.Empty)
            {
                _GUID = _GUIDs._previous_GUID;
                return true;
            }
            return false;

        }


        // ========== NAMES BUSSINESS ========================================================
        public void ChangeFirstName(string firstName, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("\"first name\" is required.", nameof(firstName));

            if (firstName.Length > 255)
                throw new InvalidOperationException("Maximum \"first name\" Length is 255 characters.");


            firstName = firstName.Trim();
            if (_first_name == firstName)
                return;

            _first_name = firstName;
            _updated_at = updateTime;

        }

        public void ChangeLastName(string lastName, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("\"last name\" is required.", nameof(lastName));

            if (lastName.Length > 255)
                throw new InvalidOperationException("Maximum \"last name\" Length is 255 characters.");

            lastName = lastName.Trim();
            if (_last_name == lastName)
                return;

            _last_name = lastName;
            _updated_at = updateTime;
        }

        public void ChangeDisplayName(string displayName, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(displayName))
                throw new ArgumentException("\"display name\" is required.", nameof(displayName));

            if (displayName.Length > 255)
                throw new InvalidOperationException("Maximum \"display name\" Length is 255 characters.");

            displayName = displayName.Trim();
            if (_display_name == displayName)
                return;

            _display_name = displayName;
            _updated_at = updateTime;
        }


        // ========== BIO BUSSINESS ========================================================
        public void ChangeBio(string bio, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (string.IsNullOrWhiteSpace(bio))
                throw new ArgumentException("\"bio\" is required.", nameof(bio));

            if (bio.Length > 4000)
                throw new InvalidOperationException("Maximum \"bio\" Length is 4000 characters.");


            bio = bio.Trim();
            if (_bio == bio)
                return;

            _bio = bio;
            _updated_at = updateTime;
        }

        public void RemoveBio(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_bio is not null)
            {
                _bio = null;
                _updated_at = updateTime;
            }

        }



        // ========== GENGER BUSSINES ========================================================
        public void ChangeGender(long gender, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (gender == _gender)
                return;

            _gender = gender;
            _updated_at = updateTime;
        }


        // ========== BIRTHDATE BUSSINES ========================================================
        public void ChangeBirthDate(DateOnly birthDate, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            // I intentionally allow birth dates in the future to accommodate testing and special cases, but you can uncomment the following lines to enforce the rule if needed.
            //if (birthDate >= DateTime.UtcNow)
            //    throw new ArgumentOutOfRangeException(nameof(birthDate), "\"birth date\" cannot be in the future.");
            _birth_date = birthDate;
            _updated_at = updateTime;

        }


        // ========== AGE BUSSINES ========================================================
        public long CalculateAgeUTC()
        {
            //I intentionally allow birth dates in the future to accommodate testing and special cases, but you can uncomment the following lines to enforce the rule if needed.
            //DateTime today = DateTime.UtcNow;
            //int age = today.Year - _birth_date.Year;
            //if (_birth_date > today.AddYears(-age)) age--;
            //int age = DateTime.UtcNow.Year - _birth_date.Year;
            //_age = Math.Clamp(age, 0, 255);
            return DateTime.UtcNow.Year - _birth_date.Year;
        }

        private long CalculateAge(DateOnly today)
        {
            var age = today.Year - _birth_date.Year;

            if (_birth_date > today.AddYears(-age))
                age--;

            return age < 0 ? 0 : age;

        }

        public static long CalculateAge(DateOnly birthDate, DateOnly today)
        {
            var age = today.Year - birthDate.Year;

            if (birthDate > today.AddYears(-age))
                age--;

            return age < 0 ? 0 : age;
        }

        public long CalculateFullAge(DateOnly today)
        {
            return today.Year - _birth_date.Year;
        }

        public static long CalculateEternalAge(DateOnly birthDate, DateOnly today)
        {
            return today.Year - birthDate.Year;
        }



        // ========== REQUEST BUSSINES ========================================================
        public void ChangeRequest(long request, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (request == _request)
                return;

            _request = request;
            _updated_at = updateTime;

        }

        public void AddRequestBitkey(long bitkey, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if ((_request & bitkey) == bitkey)
                return;

            _request |= bitkey;
            _updated_at = updateTime;
        }

        public void RemoveRequestBitkey(long bitkey, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_request & bitkey) == 0)
                return;

            _request &= ~bitkey;
            _updated_at = updateTime;
        }

        public bool IsRequestBitkeyApplied(long bitkey)
        {
            return (_request & bitkey) == bitkey;
        }



        // ========== ENTITY BUSSINES ========================================================
        public void ChangeEntity(long entity, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (entity == _entity)
                return;

            _entity = entity;
            _updated_at = updateTime;
        }

        public void AddEnitiyBitkey(long bitkey, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_entity & bitkey) == bitkey)
                return;

            _entity |= bitkey;
            _updated_at = updateTime;
        }

        public void RemoveEnitiyBitkey(long bitkey, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_entity & bitkey) == 0)
                return;

            _entity &= ~bitkey;
            _updated_at = updateTime;
        }

        public bool IsEnitiyBitkeyApplied(long bitkey)
        {
            return (_entity & bitkey) == bitkey;
        }



        // ========== TIMEZONE BUSSINES ========================================================
        public void ChangeTimeZone(int timezone, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (timezone < 1)
                throw new ArgumentOutOfRangeException(nameof(timezone), "\"timezone\" must be positive.");

            if (timezone > 418)
                throw new ArgumentOutOfRangeException(nameof(timezone), "Maximum size of \"timezone\" is \"418\".");

            if (timezone == _timezone)
                return;

            _timezone = timezone;
            _updated_at = updateTime;

        }



        // ========== STATUS BUSSINES ========================================================
        public void ChangeStatus(long status, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_status == status)
                return;

            _status = status;
            _updated_at = updateTime;
        }

        public void AddStatusBitkey(long bitkey, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & bitkey) == bitkey)
                return;

            _status |= bitkey;
            _updated_at = updateTime;
        }

        public void RemoveStatusBitkey(long bitkey, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & bitkey) == 0)
                return;

            _status &= ~bitkey;
            _updated_at = updateTime;
        }

        public bool IsStatusBitkeyApplied(long bitkey)
        {
            return (_status & bitkey) == bitkey;
        }



        // ========== STATUSES BUSSINESS =============

        // ========== ACTIVATION OPERATIONS
        public void Activate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & UserStatus.Active) == UserStatus.Active)
                return;

            _status |= UserStatus.Active;
            _updated_at = updateTime;
        }

        public void Deactivate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & UserStatus.Active) == 0)
                return;

            _status &= ~UserStatus.Active;
            _updated_at = updateTime;
        }

        public bool IsActive()
        {
            return (_status & UserStatus.Active) == UserStatus.Active;
        }


        // ========== VERIFICATION OPERATIONS
        public void Verify(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & UserStatus.Verified) == UserStatus.Verified)
                return;

            _status |= UserStatus.Verified;
            _updated_at = updateTime;
        }

        public void Unverify(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & UserStatus.Verified) == 0)
                return;

            _status &= ~UserStatus.Verified;
            _updated_at = updateTime;
        }

        public bool IsVerified()
        {
            return (_status & UserStatus.Verified) == UserStatus.Verified;
        }


        // ========== PRIORITY OPERATIONS
        public void Prime(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & UserStatus.Primary) == UserStatus.Primary)
                return;

            _status |= UserStatus.Primary;
            _updated_at = updateTime;
        }

        public void Unprime(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & UserStatus.Primary) == 0)
                return;

            _status &= ~UserStatus.Primary;
            _updated_at = updateTime;
        }

        public bool IsPrimary()
        {
            return (_status & UserStatus.Primary) == UserStatus.Primary;
        }

        // ========== TIME BUSSINESS

        public void UpdateTimestampUTC()
        {
            _updated_at = DateTime.UtcNow;
        }
        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            _updated_at = updateTime;
        }


        // ========== UPDATED BY BUSSINESS
        public void ChangeUpdatedBy(long? updatedBy, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (updatedBy is null)
                throw new ArgumentNullException("\"updated by\" cannot be null.", nameof(updatedBy));

            if (updatedBy < 1)
                throw new InvalidOperationException("\"updated by\" must be positive.");

            if (updatedBy == _updated_by)
                return;

            _updated_by = updatedBy;
            _updated_at = updateTime;

        }

        public void RemoveUpdatedBy(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_updated_by is not null)
            {
                _updated_by = null;
                _updated_at = updateTime;
            }

        }


        /// <summary>
        /// ////////////////////
        /// </summary>
        /// <param name="emails"></param>
        /// <param name="updateTime"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        /// 


        // ===========================    EMAILS GETTERS & CHECKERS    ===========================
        public KeyValuePair<EmailComparisonKey, Email>? GetEmailKVPair(KeyValuePair<EmailComparisonKey, Email> emailKVPair)
        {
            if (emailKVPair.Key is null)
                throw new ArgumentNullException(nameof(emailKVPair), "\"emailKVPair\" cannot be null.");

            return _emailsDictionary.TryGetValue(emailKVPair.Key, out var e) ?
                new KeyValuePair<EmailComparisonKey, Email>(emailKVPair.Key, e) : null;
        }

        public KeyValuePair<EmailComparisonKey, Email>? GetEmailKVPair(Email email)
        {
            if (email is null)
                throw new ArgumentNullException(nameof(email), "\"email\" cannot be null.");

            EmailComparisonKey emailKey = email.ToComparisonKey();
            return _emailsDictionary.TryGetValue(emailKey, out var e) ?
                new KeyValuePair<EmailComparisonKey, Email>(emailKey, e) : null;
        }

        public Email? GetEmail(KeyValuePair<EmailComparisonKey, Email> emailKVPair)
        {
            if (emailKVPair.Key is null)
                throw new ArgumentNullException(nameof(emailKVPair), "\"emailKVPair\" cannot be null.");

            return _emailsDictionary.TryGetValue(emailKVPair.Key, out var e) ? e : null;
        }

        public Email? GetEmail(Email email)
        {
            if (email is null)
                throw new ArgumentNullException(nameof(email), "\"email\" cannot be null.");

            return _emailsDictionary.TryGetValue(email.ToComparisonKey(), out var e) ? e : null;
        }

        public Dictionary<EmailComparisonKey, Email> GetAllEmailsDictionary()
        {
            return _emailsDictionary;
        }

        public List<Email> GetAllEmailsList()
        {
            return _emailsDictionary.Values.ToList();
        }

        public IReadOnlyCollection<Email> GetAllEmails()
        {
            return _emailsDictionary.Values;
        }


        // ============================= PRIMARY EMAIL GETTERS & CHECKERS    =============================

        public KeyValuePair<EmailComparisonKey, Email>? GetPrimaryEmailKVPair()
        {
            return _currentPrimaryEmail;
        }

        public Email? GetPrimaryEmail()
        {
            return _currentPrimaryEmail.Value ?? null;
        }


        // =============================   EMAIL CRUDS OPEATIONS  =============================


        // =============================        load emails       =============================

        public bool LoadEmails(List<Email> emailsList, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            ValidateEmailsConsistency();

            if (_emailsDictionary.Count == MaxEmails)
            {
                throw new InvalidOperationException("Maximum " + MaxEmails + " \"email\"s allowed.");
            }

            if (emailsList is null || emailsList.Count == 0)
                throw new InvalidOperationException("\"emails list\" cannot be null or empty.");

            bool changed = false;
            int count = emailsList.Count;

            Email? incomingPrimary = null;
            EmailComparisonKey? incomingPrimaryKey = default;
            DateTime incomingPrimaryStamp = default;
            bool hasIncomingPrimary = false;

            List<Email> uniqueEmails = new();

            for (int i = 0; i < count; i++)
            {
                Email e = emailsList[i];
                var key = e.ToComparisonKey();

                if (!_emailsDictionary.ContainsKey(key))
                {
                    uniqueEmails.Add(e);
                }
            }

            int uniquesCount = uniqueEmails.Count;

            // 1) GetParameterDbType the single incoming primary, if any.
            for (int i = 0; i < uniquesCount; i++)
            {
                Email email = uniqueEmails[i];

                if (!email.IsPrimary_())
                    continue;

                DateTime stamp = email.UpdatedAt > email.CreatedAt
                    ? email.UpdatedAt
                    : email.CreatedAt;

                if (!hasIncomingPrimary)
                {
                    incomingPrimary = email;
                    incomingPrimaryKey = email.ToComparisonKey();
                    incomingPrimaryStamp = stamp;
                    hasIncomingPrimary = true;
                    continue;
                }

                if (stamp > incomingPrimaryStamp)
                {
                    incomingPrimary!.Unprime(updateTime);
                    changed = true;

                    incomingPrimary = email;
                    incomingPrimaryKey = email.ToComparisonKey();
                    incomingPrimaryStamp = stamp;
                }
                else
                {
                    email.Unprime(updateTime);
                    changed = true;
                }
            }

            // 2) If there is an existing primary and a new incoming primary with a different SecretIdOrNameOrArn,
            //    unprime the old one now. Final canonical assignment happens after dictionary insertion.
            if (_currentPrimaryEmail.Value is not null && hasIncomingPrimary)
            {
                EmailComparisonKey currentPrimaryKey = _currentPrimaryEmail.Key;

                if (!currentPrimaryKey.Equals(incomingPrimaryKey))
                {
                    _currentPrimaryEmail.Value.Unprime(updateTime);
                    changed = true;
                }
            }

            // 3) Add all emails to the dictionary, without duplicates.
            for (int i = 0; i < uniquesCount; i++)
            {
                Email email = uniqueEmails[i];

                if (_emailsDictionary.TryAdd(email.ToComparisonKey(), email))
                    changed = true;
            }

            // 4) Finalize primary selection using canonical dictionary instances.
            if (hasIncomingPrimary)
            {
                if (_emailsDictionary.TryGetValue(incomingPrimaryKey!, out Email? canonicalPrimary))
                {
                    Email canonicalPrimaryEmail = canonicalPrimary;
                    EmailComparisonKey canonicalKey = canonicalPrimaryEmail.ToComparisonKey();
                    if (!canonicalPrimary.IsPrimary_())
                    {
                        canonicalPrimaryEmail.Prime(updateTime);
                        changed = true;
                    }

                    if (_currentPrimaryEmail.Value is not null && !_currentPrimaryEmail.Key.Equals(canonicalKey))
                    {
                        _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(canonicalKey, canonicalPrimaryEmail);
                        changed = true;
                    }
                }
                else
                {
                    throw new InvalidOperationException("\"candidate primary email\" must be in the dictionary");
                }
            }
            else if (_currentPrimaryEmail.Value is null && _emailsDictionary.Count > 0)
            {
                // No incoming primary and no current primary: choose one from the canonical dictionary.
                Email? fallback = null;
                DateTime bestStamp = default;

                foreach (KeyValuePair<EmailComparisonKey, Email> kvp in _emailsDictionary)
                {
                    Email candidate = kvp.Value;

                    DateTime stamp = candidate.UpdatedAt > candidate.CreatedAt
                        ? candidate.UpdatedAt
                        : candidate.CreatedAt;

                    if (fallback is null || stamp > bestStamp)
                    {
                        fallback = candidate;
                        bestStamp = stamp;
                    }
                }

                if (fallback is not null)
                {
                    // Repair the invariant: exactly one primary.
                    foreach (KeyValuePair<EmailComparisonKey, Email> kvp in _emailsDictionary)
                    {
                        Email candidate = kvp.Value;

                        if (!candidate.Equals(fallback) && candidate.IsPrimary_())
                        {
                            candidate.Unprime(updateTime);
                            changed = true;
                        }
                    }

                    if (!fallback.IsPrimary_())
                    {
                        fallback.Prime(updateTime);
                        changed = true;
                    }

                    _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(fallback.ToComparisonKey(), fallback);
                    changed = true;
                }
            }

            return changed;
        }

        public bool LoadEmails(Dictionary<EmailComparisonKey, Email> emailsDictionary, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            ValidateEmailsConsistency();

            if (_emailsDictionary.Count == MaxEmails)
            {
                throw new InvalidOperationException("Maximum " + MaxEmails + " \"email\"s allowed.");
            }

            if (emailsDictionary is null || emailsDictionary.Count == 0)
                throw new InvalidOperationException("\"emails dictionary\" cannot be null or empty.");

            bool changed = false;
            int count = emailsDictionary.Count;

            Email? incomingPrimary = null;
            EmailComparisonKey? incomingPrimaryKey = default;
            DateTime incomingPrimaryStamp = default;
            bool hasIncomingPrimary = false;

            Dictionary<EmailComparisonKey, Email> uniqueEmails = new();


            foreach (KeyValuePair<EmailComparisonKey, Email> KVPair in emailsDictionary)
            {
                Email e = KVPair.Value;
                var key = KVPair.Key;

                if (!_emailsDictionary.ContainsKey(key))
                {
                    uniqueEmails.Add(key, e);
                }
            }

            int uniquesCount = uniqueEmails.Count;

            // 1) GetParameterDbType the single incoming primary, if any.
            foreach (KeyValuePair<EmailComparisonKey, Email> KVPair in uniqueEmails)
            {
                Email email = KVPair.Value;

                if (!KVPair.Value.IsPrimary_())
                    continue;

                DateTime stamp = KVPair.Value.UpdatedAt > KVPair.Value.CreatedAt
                    ? KVPair.Value.UpdatedAt
                    : KVPair.Value.CreatedAt;

                if (!hasIncomingPrimary)
                {
                    incomingPrimary = KVPair.Value;
                    incomingPrimaryKey = KVPair.Key;
                    incomingPrimaryStamp = stamp;
                    hasIncomingPrimary = true;
                    continue;
                }

                if (stamp > incomingPrimaryStamp)
                {
                    incomingPrimary!.Unprime(updateTime);
                    changed = true;

                    incomingPrimary = KVPair.Value;
                    incomingPrimaryKey = KVPair.Key;
                    incomingPrimaryStamp = stamp;
                }
                else
                {
                    KVPair.Value.Unprime(updateTime);
                    changed = true;
                }
            }

            // 2) If there is an existing primary and a new incoming primary with a different SecretIdOrNameOrArn,
            //    unprime the old one now. Final canonical assignment happens after dictionary insertion.
            if (_currentPrimaryEmail.Value is not null && hasIncomingPrimary)
            {
                EmailComparisonKey currentPrimaryKey = _currentPrimaryEmail.Key;

                if (!currentPrimaryKey.Equals(incomingPrimaryKey))
                {
                    _currentPrimaryEmail.Value.Unprime(updateTime);
                    changed = true;
                }
            }

            // 3) Add all emails to the dictionary, without duplicates.
            foreach (KeyValuePair<EmailComparisonKey, Email> KVPair in uniqueEmails)
            {
                if (_emailsDictionary.TryAdd(KVPair.Key, KVPair.Value))
                    changed = true;
            }

            // 4) Finalize primary selection using canonical dictionary instances.
            if (hasIncomingPrimary)
            {
                if (_emailsDictionary.TryGetValue(incomingPrimaryKey!, out Email? canonicalPrimary))
                {
                    Email canonicalPrimaryEmail = canonicalPrimary;
                    EmailComparisonKey canonicalKey = canonicalPrimaryEmail.ToComparisonKey();
                    if (!canonicalPrimary.IsPrimary_())
                    {
                        canonicalPrimaryEmail.Prime(updateTime);
                        changed = true;
                    }

                    if (_currentPrimaryEmail.Value is not null && !_currentPrimaryEmail.Key.Equals(canonicalKey))
                    {
                        _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(canonicalKey, canonicalPrimaryEmail);
                        changed = true;
                    }
                }
                else
                {
                    throw new InvalidOperationException("\"candidate primary email\" must be in the dictionary");
                }
            }
            else if (_currentPrimaryEmail.Value is null && _emailsDictionary.Count > 0)
            {
                // No incoming primary and no current primary: choose one from the canonical dictionary.
                Email? fallback = null;
                DateTime bestStamp = default;

                foreach (KeyValuePair<EmailComparisonKey, Email> kvp in _emailsDictionary)
                {
                    Email candidate = kvp.Value;

                    DateTime stamp = candidate.UpdatedAt > candidate.CreatedAt
                        ? candidate.UpdatedAt
                        : candidate.CreatedAt;

                    if (fallback is null || stamp > bestStamp)
                    {
                        fallback = candidate;
                        bestStamp = stamp;
                    }
                }

                if (fallback is not null)
                {
                    // Repair the invariant: exactly one primary.
                    foreach (KeyValuePair<EmailComparisonKey, Email> kvp in _emailsDictionary)
                    {
                        Email candidate = kvp.Value;

                        if (!candidate.Equals(fallback) && candidate.IsPrimary_())
                        {
                            candidate.Unprime(updateTime);
                            changed = true;
                        }
                    }

                    if (!fallback.IsPrimary_())
                    {
                        fallback.Prime(updateTime);
                        changed = true;
                    }

                    _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(fallback.ToComparisonKey(), fallback);
                    changed = true;
                }
            }

            return changed;
        }


        // =============================         add emails       ==============================



        // =============================       update emails       ==============================

        public void UpdateEmail(Email newEmail, Email oldEmail, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            ValidateEmailsConsistency();

            EmailComparisonKey newEmailKey = newEmail.ToComparisonKey();
            EmailComparisonKey oldEmailKey = oldEmail.ToComparisonKey();

            if (newEmail is null)
                throw new ArgumentNullException(nameof(newEmail), "\"new email\" cannot be null.");

            if (oldEmail is null)
                throw new ArgumentNullException(nameof(oldEmail), "\"old email\" cannot be null.");

            if (!_emailsDictionary.ContainsKey(oldEmailKey))
                throw new InvalidOperationException("\"old email\" does not exist.");

            if (newEmail.Equals(oldEmail))
                return;

            if (!newEmailKey.Equals(oldEmailKey))
                throw new InvalidOperationException("inconsistentcy : \"normalized email\" must not be changed or the emails are different.");

            _emailsDictionary.Remove(oldEmailKey);
            _emailsDictionary.Add(newEmailKey, newEmail);

            if (_currentPrimaryEmail.Key is not null && _currentPrimaryEmail.Key.Equals(oldEmailKey))
            {
                newEmail.Prime(updateTime);
                _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(newEmailKey, newEmail);
            }
            else if (_currentPrimaryEmail.Key is null)
            {
                newEmail.Prime(updateTime);
                _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(newEmailKey, newEmail);
            }
            else
            {
                newEmail.Unprime(updateTime);
            }


        }

        public void UpdateEmail(KeyValuePair<EmailComparisonKey, Email> newEmailKVPair,
            KeyValuePair<EmailComparisonKey, Email> oldEmailKVPair, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            ValidateEmailsConsistency();

            if (newEmailKVPair.Key is null)
                throw new ArgumentNullException(nameof(newEmailKVPair), "\"new email\" cannot be null.");

            if (oldEmailKVPair.Key is null)
                throw new ArgumentNullException(nameof(oldEmailKVPair), "\"old email\" cannot be null.");

            if (!_emailsDictionary.ContainsKey(oldEmailKVPair.Key))
                throw new InvalidOperationException("\"old email\" does not exist.");

            if (newEmailKVPair.Equals(oldEmailKVPair))
                return;

            if (!newEmailKVPair.Key.Equals(oldEmailKVPair.Key))
                throw new InvalidOperationException("inconsistentcy : \"normalized email\" must not be changed or the emails are different.");

            _emailsDictionary.Remove(oldEmailKVPair.Key);
            _emailsDictionary.Add(newEmailKVPair.Key, newEmailKVPair.Value);

            if (_currentPrimaryEmail.Key is not null && _currentPrimaryEmail.Key.Equals(oldEmailKVPair.Key))
            {
                newEmailKVPair.Value.Prime(updateTime);
                _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(newEmailKVPair.Key, newEmailKVPair.Value);
            }
            else if (_currentPrimaryEmail.Key is null)
            {
                newEmailKVPair.Value.Prime(updateTime);
                _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(newEmailKVPair.Key, newEmailKVPair.Value);
            }
            else
            {
                newEmailKVPair.Value.Unprime(updateTime);
            }


        }


        // =============================       remove emails       ==============================

        public void RemoveEmail(Email value, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            ValidateEmailsConsistency();

            if (value == null)
                throw new ArgumentNullException(nameof(value), "\"email\" cannot be null or empty.");

            if (!_emailsDictionary.TryGetValue(value.ToComparisonKey(), out var emailValue))
            {
                throw new InvalidOperationException("\"email\" does not exist.");
            }
            else
            {
                if (!emailValue.IsPrimary_())
                {
                    _emailsDictionary.Remove(value.ToComparisonKey());
                }
                else
                {
                    if (_emailsDictionary.Count == 1)
                        throw new InvalidOperationException("At least one email must be present.");

                    _emailsDictionary.Remove(value.ToComparisonKey());

                    var newPrimary = GetCandidatePrimaryOrderByUpdatedAt();
                    if (newPrimary != null)
                    {
                        _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(newPrimary.Value.Key, newPrimary.Value.Value);
                        _currentPrimaryEmail.Value.Prime(updateTime);
                    }
                    else
                    {
                        throw new InvalidOperationException("No candidate for primary email found.");
                    }
                }

            }

        }

        public void RemoveEmail(KeyValuePair<EmailComparisonKey, Email> value, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            ValidateEmailsConsistency();

            if (value.Value == null)
                throw new ArgumentNullException(nameof(value), "\"email\" cannot be null or empty.");

            if (!_emailsDictionary.TryGetValue(value.Key, out var emailValue))
            {
                throw new InvalidOperationException("\"email\" does not exist.");
            }
            else
            {
                if (!emailValue.IsPrimary_())
                {
                    _emailsDictionary.Remove(value.Key);
                }
                else
                {
                    if (_emailsDictionary.Count == 1)
                        throw new InvalidOperationException("At least one email must be present.");

                    _emailsDictionary.Remove(value.Key);

                    var newPrimary = GetCandidatePrimaryOrderByUpdatedAt();
                    if (newPrimary != null)
                    {
                        _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(newPrimary.Value.Key, newPrimary.Value.Value);
                        _currentPrimaryEmail.Value.Prime(updateTime);
                    }
                    else
                    {
                        throw new InvalidOperationException("No candidate for primary email found.");
                    }
                }

            }

        }

        public void ClearEmails(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_emailsDictionary.Count > 0)
            {
                _emailsDictionary.Clear();
                _updated_at = updateTime;
            }

        }




        public bool IsEmailExist(EmailComparisonKey emailKey)
        {
            return _emailsDictionary.ContainsKey(emailKey);
        }



        private bool HasNoOrMultiplePrimaryEmails()
        {
            if (_emailsDictionary is null || _emailsDictionary.Count == 0)
                return false;

            int primariesCount = 0;

            foreach (KeyValuePair<EmailComparisonKey, Email> keyValuePair in _emailsDictionary)
            {
                if (keyValuePair.Value.IsPrimary_())
                {
                    primariesCount++;
                    if (primariesCount > 1)
                        return true;
                }

            }
            return primariesCount == 0 ? true : false;
        }

        private void EnsureSinglePrimaryEmail(DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (_emailsDictionary is null || _emailsDictionary.Count == 0)
                return;

            if (HasNoOrMultiplePrimaryEmails())
            {
                KeyValuePair<EmailComparisonKey, Email>? candidatePrimary = GetCandidatePrimaryOrderByUpdatedAt();

                if (candidatePrimary.HasValue && _emailsDictionary.TryGetValue(candidatePrimary.Value.Key, out Email? email))
                {
                    email.Prime(updateTime);
                    _currentPrimaryEmail = candidatePrimary.Value;
                }
                else
                {
                    throw new InvalidOperationException("Cannot determine candidate primary email.");
                }

                foreach (KeyValuePair<EmailComparisonKey, Email> keyValuePair in _emailsDictionary)
                {
                    if (!keyValuePair.Equals(candidatePrimary.Value))
                    {
                        keyValuePair.Value.Unprime(updateTime);
                    }
                }
            }

        }

        private static void ValidateUtcNow(DateTime updateTime)
        {
            if (updateTime.Kind != DateTimeKind.Utc)
                throw new ArgumentException("DateTime must be UTC.", nameof(updateTime));
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");
        }
        private void ValidateEmailsConsistency()
        {
            if (HasNoOrMultiplePrimaryEmails())
                throw new InvalidOperationException("Inconsistent state: there must be exactly one primary email.");

            if (_emailsDictionary.Count > 0 && (_currentPrimaryEmail.Key is null || !_currentPrimaryEmail.Value.IsPrimary_()))
                throw new InvalidOperationException("Inconsistent state: there must be a primary email if emails are present.");
        }

        private static void ValidateRawEmail(string rawEmail)
        {
            if (string.IsNullOrWhiteSpace(rawEmail))
                throw new ArgumentException("\"email\" cannot be null or empty.", nameof(rawEmail));

            if (rawEmail.Length > 255)
                throw new ArgumentException("Maximum \"email\" Length is \"255\".", nameof(rawEmail));

            if (!rawEmail.Contains('@'))
                throw new InvalidOperationException("Invalid \"email\".");
        }




        public bool SetEmailAsPrimary(Email email, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            ValidateEmailsConsistency();

            EmailComparisonKey emailKey = email.ToComparisonKey();

            if (email is null)
                throw new InvalidOperationException("\"email\" cannot be null.");

            if (!_emailsDictionary.ContainsKey(emailKey))
                throw new InvalidOperationException("\"email\" does not exist.");

            if (_currentPrimaryEmail.Key is not null && _currentPrimaryEmail.Key.Equals(emailKey))
            {
                return true;
            }
            else if (_currentPrimaryEmail.Key is not null && !_currentPrimaryEmail.Key.Equals(emailKey))
            {
                _currentPrimaryEmail.Value.Unprime(updateTime);
                email.Prime(updateTime);
                _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(email.ToComparisonKey(), email);
                return true;
            }

            return false;

        }

        public bool SetEmailAsPrimary(KeyValuePair<EmailComparisonKey, Email> emailKVPair, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            ValidateEmailsConsistency();

            if (emailKVPair.Key is null)
                throw new InvalidOperationException("\"emailKVPair\" cannot be null.");

            if (!_emailsDictionary.ContainsKey(emailKVPair.Key))
                throw new InvalidOperationException("\"email\" does not exist.");

            if (_currentPrimaryEmail.Key is not null && _currentPrimaryEmail.Key.Equals(emailKVPair.Key))
            {
                return true;
            }
            else if (_currentPrimaryEmail.Key is not null && !_currentPrimaryEmail.Key.Equals(emailKVPair.Key))
            {
                _currentPrimaryEmail.Value.Unprime(updateTime);
                emailKVPair.Value.Prime(updateTime);
                _currentPrimaryEmail = new KeyValuePair<EmailComparisonKey, Email>(emailKVPair.Key, emailKVPair.Value);
                return true;
            }

            return false;

        }




        // ============================= get primary email sorted by created by =====================================

        private static KeyValuePair<EmailComparisonKey, Email>? GetCandidatePrimaryOrderByCreatedAt(
            Dictionary<EmailComparisonKey, Email> emailsDictionary)
        {
            if (emailsDictionary is null || emailsDictionary.Count == 0)
                throw new ArgumentException("\"emails dictionary\" cannot be null or empty.");

            var primaryCandidate = emailsDictionary.Where(e => e.Value.IsPrimary_())
                .MaxBy(e => e.Value.CreatedAt);



            return emailsDictionary.MaxBy(e => e.Value.CreatedAt);
        }

        private KeyValuePair<EmailComparisonKey, Email>? GetCandidatePrimaryOrderByCreatedAt()
        {
            if (_emailsDictionary is null || _emailsDictionary.Count == 0)
                throw new ArgumentException("\"emails dictionary\" cannot be null or empty.");

            var primaryCandidate = _emailsDictionary.Where(e => e.Value.IsPrimary_())
                .MaxBy(e => e.Value.CreatedAt);

            if (primaryCandidate.Key != null)
                return primaryCandidate;

            return _emailsDictionary.MaxBy(e => e.Value.CreatedAt);
        }

        private static Email? GetCandidatePrimaryOrderByCreatedAt(List<Email> emailsList)
        {
            if (emailsList is null || emailsList.Count == 0)
                throw new ArgumentException("\"emails list\" cannot be null or empty.");

            var primaryCandidate = emailsList.Where(e => e.IsPrimary_())
                .MaxBy(e => e.CreatedAt);

            if (primaryCandidate != null)
                return primaryCandidate;

            return emailsList.MaxBy(e => e.CreatedAt);
        }

        // ============================= get primary email sorted by updated by =====================================

        private static KeyValuePair<EmailComparisonKey, Email>? GetCandidatePrimaryOrderByUpdatedAt(Dictionary<EmailComparisonKey, Email> emailsDictionary)
        {
            if (emailsDictionary is null || emailsDictionary.Count == 0)
                throw new ArgumentException("\"emails dictionary\" cannot be null or empty.");

            var primaryCandidate = emailsDictionary.Where(e => e.Value.IsPrimary_())
                .MaxBy(e => e.Value.UpdatedAt);

            return primaryCandidate.Key != null
                ? primaryCandidate : emailsDictionary.MaxBy(e => e.Value.UpdatedAt);
        }

        private KeyValuePair<EmailComparisonKey, Email>? GetCandidatePrimaryOrderByUpdatedAt()
        {
            if (_emailsDictionary is null || _emailsDictionary.Count == 0)
                throw new ArgumentException("\"emails dictionary\" cannot be null or empty.");

            var primaryCandidate = _emailsDictionary.Where(e => e.Value.IsPrimary_())
                .MaxBy(e => e.Value.UpdatedAt);

            if (primaryCandidate.Key != null)
                return primaryCandidate;

            return _emailsDictionary.MaxBy(e => e.Value.UpdatedAt);
        }

        private static Email? GetCandidatePrimaryOrderByUpdatedAt(List<Email> emailsList)
        {
            if (emailsList is null || emailsList.Count == 0)
                throw new ArgumentException("\"emails list\" cannot be null or empty.");

            var primaryCandidate = emailsList.Where(e => e.IsPrimary_())
                .MaxBy(e => e.UpdatedAt);

            if (primaryCandidate != null)
                return primaryCandidate;

            return emailsList.MaxBy(e => e.UpdatedAt);
        }



        /// ==============================                ========================== \\\

        // ============================= EMAIL BUSSINESS =============================



        public void AddExistedEmail(Email email, DateTime updateTime)
        {
            if (email is null)
                throw new ArgumentNullException(nameof(email), "\"email\" cannot be null.");

            if (string.IsNullOrWhiteSpace(email.NormalizedEmail))
                throw new ArgumentException("\"email\" cannot be null or empty.", nameof(email));

            if (SetEmailAsPrimary(email, updateTime))
            {
                _emailsDictionary.Add(email.ToComparisonKey(), email);
            }

        }

        public Email? AddNewEmail(string email, DateTime updateTime)
        {

            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");

            // Emails
            if (_emailsDictionary.Count >= 7)
                throw new InvalidOperationException("Maximum 7 \"email\"s allowed.");

            // Email
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("\"email\" cannot be null or empty.", nameof(email));

            if (email.Length > 255)
                throw new ArgumentException("Maximum \"email\" Length is \"255\".", nameof(email));

            if (!email.Contains("@"))
                throw new InvalidOperationException("Invalid \"email\"");

            Email newEmail = Email.Create(_ID, _GUID, 6, email, updateTime);

            if (IsEmailExist(newEmail.ToComparisonKey()))
                throw new InvalidOperationException("\"email\" already exists.");

            if (AddEmailToHashSet(newEmail))
            {
                _emails.Add(newEmail);
                _primaryEmail = newEmail;
                _updated_at = updateTime;

                return newEmail;
            }

            return null;

        }

        public bool AddEmailToHashSet(Email email)
        {
            return _emailsDictionary.Add(email.ToComparisonKey());
        }



        // ============================= EMAIL BUSSINESS =============================

        public bool IsAddressExist(AddressComparisonKey address)
        {
            return _addressesDictionary?.Contains(address) ?? false;
        }

        public bool IsPhoneExist(PhoneComparisonKey phone)
        {
            return _phonesDictionary?.Contains(phone) ?? false;
        }

        public bool IsPasswordExist(PasswordComparisonKey password)
        {
            return _passwordsDictionary?.Contains(password) ?? false;
        }



        // 
        public Address AddAddress(long country, long city, string district, string street,
            string building, string apartment, NetTopologySuite.Geometries.Point location, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_addresses.Count >= 7)
                throw new InvalidOperationException("Maximum 7 \"address\"es allowed.");

            if (string.IsNullOrWhiteSpace(district))
                throw new ArgumentException("\"district\" cannot be null or empty.", nameof(district));


            Address newAddress = Address.Create(_ID, _GUID, country, city, district, street,
                building, updateTime);

            _addresses.Add(newAddress);
            _updated_at = updateTime;

            return newAddress;

        }

        public Phone AddPhone(string phoneNumber, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (_phones.Count >= 7)
                throw new InvalidOperationException("Maximum 7 \"phone\"s allowed.");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentNullException("\"phone number\" cannot be null or empty.", nameof(phoneNumber));

            if (phoneNumber.Length > 20)
                throw new ArgumentException("Maximum \"phone number\" Length is \"20\".", nameof(phoneNumber));

            if (_phones.Any(e => e.PhoneNumber == phoneNumber.Trim()))
                throw new InvalidOperationException("\"phone number\" already exists.");

            Phone newPhone = Phone.Create(_ID, _GUID, phoneNumber, updateTime);

            _phones.Add(newPhone);
            _updated_at = updateTime;

            return newPhone;

        }

        private bool HasNoOrMultiplePrimaryPhones()
        {
            if (_phonesDictionary is null || _phonesDictionary.Count == 0)
                return false;


            int primariesCount = 0;

            foreach (KeyValuePair<PhoneComparisonKey, Phone> keyValuePair in _phonesDictionary)
            {
                if (keyValuePair.Value.IsPrimary_())
                {
                    primariesCount++;
                    if (primariesCount > 1)
                        return true;
                }

            }
            return primariesCount == 0 ? true : false;
        }

        public Password AddPassword(byte[] hashedPassword, byte[] passwordSalt, int iterations,
            int memoryKb, int parallelism, byte encryptionVersion, DateTime updateTime)
        {

            ValidateUtcNow(updateTime);

            if (_passwords.Count >= 7)
                throw new InvalidOperationException("Maximum 7 \"password\"s allowed.");

            if (hashedPassword == null)
                throw new ArgumentNullException("\"password\" cannot be null or empty.", nameof(hashedPassword));

            if (passwordSalt == null)
                throw new ArgumentNullException("\"salt\" cannot be null or empty.", nameof(passwordSalt));

            if (iterations < 0 || iterations > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(iterations), "\"iterations\" is out of range.");

            if (memoryKb < 0 || memoryKb > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(memoryKb), "\"memory kb\" is out of range.");

            if (parallelism < 0 || parallelism > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(parallelism), "\"parallelism\" is out of range.");

            if (string.IsNullOrWhiteSpace(encryptionVersion))
                throw new ArgumentException("\"encryption version\" cannot be null or empty.", nameof(encryptionVersion));

            if (_passwords.Any(e => e.HashedPassword == hashedPassword))
                throw new InvalidOperationException("\"password\" already exists.");


            Password newPassword = Password.Create(_ID, _GUID, hashedPassword, passwordSalt, iterations,
                memoryKb, parallelism, updateTime);

            _passwords.Add(newPassword);
            _updated_at = updateTime;

            return newPassword;

        }



        public bool RemoveAddress(Address address, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (address == null)
                throw new ArgumentNullException("\"address\" cannot be null or empty.", nameof(address));

            if (!_addresses.Contains(address))
                throw new InvalidOperationException("Address not found.");

            _addresses.Remove(address);
            _updated_at = updateTime;
            return true;
        }

        public void RemovePhone(string value, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            var phone = _phones.FirstOrDefault(p => p.PhoneNumber == value.Trim());
            if (phone == null) throw new InvalidOperationException("Phone not found.");
            _phones.Remove(phone);
            _updated_at = updateTime;
        }

        public void RemovePassword(string value, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            var password = _passwords.FirstOrDefault(p => p.HashedPassword.ToString() == value.ToLowerInvariant());
            if (password == null) throw new InvalidOperationException("PasswordSecretReference not found.");
            _passwords.Remove(password);
            _updated_at = updateTime;
        }




        public DateTimeOffset GetUserPostTime(Post post, int offsetMinutes)
        {
            var offset = TimeSpan.FromMinutes(offsetMinutes);

            return TimeService.ToUserTime(post.CreatedAt, offset);
        }

        public static DateTime ConvertUtcToUserTime(DateTime utcTime, string timezoneId)
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime, tz);
        }



        public struct UtcDateTime
        {
            public DateTime Value { get; }

            public UtcDateTime(DateTime value)
            {
                if (value.Kind != DateTimeKind.Utc)
                    throw new Exception("Must be UTC");

                Value = value;
            }
        }
        //هذا ما تفعله بعض الأنظمة الكبيرة لمنع الأخطاء 100%


        Dictionary<short, string> TimeZones = new Dictionary<short, string>
        {
            { 1, "Africa/Cairo" },
            { 2, "Africa/Acra" },
            { 3, "Europe/paris"}
            // ... add more updateTime zones as needed
        };



    }

    public class Ayddress
    {
        // ========== FIELDS ==========
        private long _ID;
        private Guid _GUID;

        private long _user_id;
        private Guid _user_guid;

        private long _country;
        private long _city;

        private string? _district;
        private string? _street;
        private string? _building;
        private string? _apartment;
        private string? _postal_code;

        private NetTopologySuite.Geometries.Point? _location;
        private double? _latitude;
        private double? _longitude;

        private DateTime _created_at;
        private DateTime _updated_at;
        private long _status;

        private bool _is_primary;



        // ====== SPECIAL FIELDS ========
        private struct IDs
        {
            public long _previous_ID;
            public long _new_ID;
        }
        private struct GUIDs
        {
            public Guid _previous_GUID;
            public Guid _new_GUID;
        }

        private IDs _IDs;
        private GUIDs _GUIDs;



        // ========== PROPERTIES ==========
        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }

        public long UserId { get => _user_id; private set => _user_id = value; }
        public Guid UserGuid { get => _user_guid; private set => _user_guid = value; }

        public long Country { get => _country; private set => _country = value; }
        public long City { get => _city; private set => _city = value; }

        public string? District { get => _district; private set => _district = value; }
        public string? Street { get => _street; private set => _street = value; }
        public string? Building { get => _building; private set => _building = value; }
        public string? Apartment { get => _apartment; private set => _apartment = value; }
        public string? PostalCode { get => _postal_code; private set => _postal_code = value; }

        public NetTopologySuite.Geometries.Point? Location { get => _location; private set => _location = value; }
        public double? Latitude { get => _latitude; private set => _latitude = value; }
        public double? Longitude { get => _longitude; private set => _longitude = value; }

        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public long Status { get => _status; private set => _status = value; }

        public bool IsPrimary_ { get => _is_primary; private set => _is_primary = value; }


        // ================================== COSTRUCTORS ==================================

        // =========== DE/HYDRATION CONSTRUCTOR =================
        private Address(
long id, Guid guid, long userId, Guid userGuid, long country, long city, string? district,
string? street, string? building, string? apartment, string? postalCode,
NetTopologySuite.Geometries.Point location, DateTime createdAt, DateTime updatedAt, long status, bool isPrimary)
        {

            // ID
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" is out of range.");

            // GUID
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));

            // User ID
            if (userId <= 0 || userId > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(userId), "\"user id\" must be positive.");

            // User GUID
            if (userGuid == Guid.Empty)
                throw new ArgumentException("\"user guid\" cannot be empty.", nameof(userGuid));

            // Country
            if (country < long.MinValue || country > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(country), "\"country\" is out of range.");

            // City
            if (city < long.MinValue || city > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(city), "\"city\" is out of range.");

            // District
            if (district is not null && district.Length > 255)
                throw new InvalidOperationException("Maximum \"district\" Length is 255 characters.");

            // Street
            if (street is not null && street.Length > 255)
                throw new InvalidOperationException("Maximum \"street\" Length is 255 characters.");

            // Building
            if (building is not null && building.Length > 255)
                throw new InvalidOperationException("Maximum \"building\" Length is 255 characters.");

            // Apartment
            if (apartment is not null && apartment.Length > 255)
                throw new InvalidOperationException("Maximum \"apartment\" Length is 255 characters.");

            // Postal Code
            if (postalCode is not null && postalCode.Length > 255)
                throw new InvalidOperationException("Maximum \"postal code\" Length is 255 characters.");

            // ManagerLocation
            if (location.IsEmpty)
                throw new ArgumentException(nameof(location), "The \"location\" spatial point cannot be empty.");

            if (location.Coordinate is null)
                throw new ArgumentNullException("The \"location\" spatial point does not contain a coordinate.");

            if (!location.IsValid || !location.Coordinate.IsValid)
            {
                throw new InvalidOperationException(
                    $"The spatial point contains invalid coordinates. X={location.X}, Y={location.Y}. " +
                    "Coordinates must be finite numbers.");
            }

            if (location.SRID != 4326)
            {
                throw new InvalidOperationException(
                    $"Unexpected SRID. Expected {4326}, but the point has SRID {location.SRID}.");
            }

            if (location.Y < -90 || location.Y > 90)
                throw new InvalidOperationException(
                    $"Invalid latitude value {location.Y}. Latitude must be in the range [-90, 90].");

            if (location.X <= -180 || location.X > 180)
                throw new InvalidOperationException(
                    $"Invalid longitude value {location.X}. Longitude must be in the range (-180, 180].");

            // Created At
            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");

            // Updated At
            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            // Status
            if (status < long.MinValue || status > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(status), "\"status\" is out of range.");


            _ID = id;
            _GUID = guid;

            _user_id = userId;
            _user_guid = userGuid;

            _country = country;
            _city = city;

            _district = district;
            _street = street;
            _building = building;
            _apartment = apartment;
            _postal_code = postalCode;

            _location = location;
            _latitude = location.Y;
            _longitude = location.X;

            _created_at = createdAt;
            _updated_at = updatedAt;
            _status = status;
            _is_primary = isPrimary;

        }


        // =========== CREATION FACTORY COSTRUCTOR =================
        private Address(long UserId, Guid UserGuid, long Country, long City,
            DateTime CreatedAt, DateTime UpdatedAt, long Status, bool IsPrimary)
        {

            _user_id = UserId;
            _user_guid = UserGuid;

            _country = Country;
            _city = City;

            _created_at = CreatedAt;
            _updated_at = UpdatedAt;
            _status = Status;
            _is_primary = IsPrimary;

        }


        // =========== CREATION FACTORY =================

        public Address Create(long userId, Guid userGuid, long country, long city,
            DateTime updateTime)
        {

            // User ID
            if (userId <= 0 || userId > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(userId), "\"user id\" must be positive.");

            // User GUID
            if (userGuid == Guid.Empty)
                throw new ArgumentException("\"user guid\" cannot be empty.", nameof(userGuid));

            // Country
            if (country < long.MinValue || country > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(country), "\"country\" is out of range.");

            // City
            if (city < long.MinValue || city > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(city), "\"city\" is out of range.");

            // UpdateAt/CreatedAt
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "\"created at\" cannot be in the future.");


            return new Address(
                UserId: userId,
                UserGuid: userGuid,

                Country: country,
                City: city,

                CreatedAt: updateTime,
                UpdatedAt: updateTime,
                Status: AddressStatus.Active | AddressStatus.Primary
            );

        }


        // =========== FROM DATABASE FACTORY =================

        public static Address ReconstituteFromDB(
            long id, Guid guid, long userId, Guid userGuid, long country, long city, string? district,
string? street, string? building, string? apartment, string? postalCode,
NetTopologySuite.Geometries.Point location, DateTime createdAt, DateTime updatedAt, long status, bool isPrimary)
        {
            return new Address(
                id,
                guid,

                userId,
                userGuid,

                country,
                city,

                district,
                street,
                building,
                apartment,
                postalCode,

                location,

                createdAt,
                updatedAt,
                status,
                isPrimary
            );
        }


        // =========== SNAPSHOT =================
        public AddressSnapshot ToSnapshot()
        {
            return new AddressSnapshot(_ID, _GUID, _user_id, _user_guid, _country, _city,
                _district, _street, _building, _apartment, _postal_code, _location, _latitude,
                _longitude, _created_at, _updated_at, _status, _is_primary
            );
        }


        // ================================== BUSSINES RULES ==================================



        // ========== ID BUSSINES ========================================================
        public void GiveAlternativeID_DbImigrationCaseOnly(long id)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "\"ID\" must be positive.");

            _IDs._previous_ID = _ID;
            _IDs._new_ID = id;
        }
        public bool ApplyNewID()
        {
            if (_IDs._new_ID > 0)
            {
                _ID = _IDs._new_ID;
                return true;
            }
            return false;
        }
        public bool ReturnOldID()
        {
            if (_IDs._previous_ID > 0)
            {
                _ID = _IDs._previous_ID;
                return true;
            }
            return false;
        }



        // ========== GUID BUSSINES ========================================================
        public void GiveAlternativeGUID_DbImigrationCaseOnly(Guid guid)
        {
            if (guid == Guid.Empty)
                throw new ArgumentException("\"GUID\" cannot be empty.", nameof(guid));

            _GUIDs._previous_GUID = _GUID;
            _GUIDs._new_GUID = guid;
        }
        public bool ApplyNewGUID()
        {
            if (_GUIDs._new_GUID != Guid.Empty)
            {
                _GUID = _GUIDs._new_GUID;
                return true;
            }
            return false;

        }
        public bool ReturnOldGUID()
        {
            if (_GUIDs._previous_GUID != Guid.Empty)
            {
                _GUID = _GUIDs._previous_GUID;
                return true;
            }
            return false;

        }


        // ========== NAMES BUSSINESS ========================================================


        public void ChangeCountryAndCity(long country, long city, DateTime updateTime)
        {
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");

            if (country < long.MinValue || country > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(country), "\"country\" is out of range.");

            if (city < long.MinValue || city > long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(city), "\"city\" is out of range.");


            if (_country == country || _city == city)
                return;


            _country = country;
            _city = city;
            _updated_at = updateTime;

        }


        public bool IsAddressExist(long country, long city, string district, string street,
            string building, string apartment, NetTopologySuite.Geometries.Point location)
        {
            return _addressesHashSet?.Contains(address) ?? false;
        }


        // 
        public Address AddAddress(long country, long city, string district, string street,
            string building, string apartment, NetTopologySuite.Geometries.Point location, DateTime updateTime)
        {
            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");

            if (_addresses.Count >= 7)
                throw new InvalidOperationException("Maximum 7 \"address\"es allowed.");

            if (string.IsNullOrWhiteSpace(district))
                throw new ArgumentException("\"district\" cannot be null or empty.", nameof(district));


            Address newAddress = Address.Create(_ID, _GUID, country, city, district, street,
                building, updateTime);

            _addresses.Add(newAddress);
            _updated_at = updateTime;

            return newAddress;

        }

        public Phone AddPhone(string phoneNumber, DateTime updateTime)
        {

            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");

            if (_phones.Count >= 7)
                throw new InvalidOperationException("Maximum 7 \"phone\"s allowed.");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentNullException("\"phone number\" cannot be null or empty.", nameof(phoneNumber));

            if (phoneNumber.Length > 20)
                throw new ArgumentException("Maximum \"phone number\" Length is \"20\".", nameof(phoneNumber));

            if (_phones.Any(e => e.PhoneNumber == phoneNumber.Trim()))
                throw new InvalidOperationException("\"phone number\" already exists.");

            Phone newPhone = Phone.Create(_ID, _GUID, phoneNumber, updateTime);

            _phones.Add(newPhone);
            _updated_at = updateTime;

            return newPhone;

        }

        public Password AddPassword(byte[] hashedPassword, byte[] passwordSalt, int iterations,
            int memoryKb, int parallelism, string encryptionVersion, DateTime updateTime)
        {

            if (updateTime > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updateTime), "Time cannot be in the future.");

            if (_passwords.Count >= 7)
                throw new InvalidOperationException("Maximum 7 \"password\"s allowed.");

            if (hashedPassword == null)
                throw new ArgumentNullException("\"password\" cannot be null or empty.", nameof(hashedPassword));

            if (passwordSalt == null)
                throw new ArgumentNullException("\"salt\" cannot be null or empty.", nameof(passwordSalt));

            if (iterations < 0 || iterations > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(iterations), "\"iterations\" is out of range.");

            if (memoryKb < 0 || memoryKb > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(memoryKb), "\"memory kb\" is out of range.");

            if (parallelism < 0 || parallelism > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(parallelism), "\"parallelism\" is out of range.");

            if (string.IsNullOrWhiteSpace(encryptionVersion))
                throw new ArgumentException("\"encryption version\" cannot be null or empty.", nameof(encryptionVersion));

            if (_passwords.Any(e => e.HashedPassword == hashedPassword))
                throw new InvalidOperationException("\"password\" already exists.");


            Password newPassword = Password.Create(_ID, _GUID, hashedPassword, passwordSalt, iterations,
                memoryKb, parallelism, updateTime);

            _passwords.Add(newPassword);
            _updated_at = updateTime;

            return newPassword;

        }

        // ================================ COMPARISON OBJECT ==================================


        private static string? NormalizeString(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim().ToLowerInvariant();
        }

        public static AddressComparisonKey ToComparisonKey(long country, long city, string? district,
            string? street, string? building, string? apartment, string? postalCode)
        {
            return new AddressComparisonKey(
                country,
                city,
                NormalizeString(district),
                NormalizeString(street),
                NormalizeString(building),
                NormalizeString(apartment),
                NormalizeString(postalCode)
            );
        }

        public AddressComparisonKey ToComparisonKey()
        {
            return new AddressComparisonKey(
                _country,
                _city,
                NormalizeString(_district),
                NormalizeString(_street),
                NormalizeString(_building),
                NormalizeString(_apartment),
                NormalizeString(_postal_code)
            );
        }



    }


}









