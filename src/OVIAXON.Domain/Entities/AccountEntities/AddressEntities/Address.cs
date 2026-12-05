namespace OVIAXON.Domain.Entities
{


    #region ================================= ADDRESS =================================

    public sealed record AddressComparisonKey(
    long? CountryId,
    long? CityId,
    string? District,
    string? Street,
    string? Building,
    string? Apartment,
    string? PostalCode
);

    public sealed record AddressSnapshot(
        long ID,
        Guid GUID,
        long AccountId,
        Guid AccountGuid,
        long AddressType,
        string? Label,
        long? CountryId,
        long? CityId,
        string? District,
        string? Street,
        string? Building,
        string? Apartment,
        string? PostalCode,
        string? AddressLine1,
        string? AddressLine2,
        NetTopologySuite.Geometries.Point? Location,
        double? Latitude,
        double? Longitude,
        bool IsActive,
        bool IsPrimary,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        DateTime? DeletedAt,
        long Status,
        byte[] RowVersion
    );

    public sealed record AddressFingerprintRecord(
    string Version,
    string CanonicalValue,
    string Hash
);

    public sealed class AddressFingerprint
    {

        private AddressFingerprintRecord addressFingerprintRecord;


        public string Version { get => addressFingerprintRecord.Version; }
        public string CanonicalValue { get => addressFingerprintRecord.CanonicalValue; }
        public string Hash { get => addressFingerprintRecord.Hash; }


        public AddressFingerprint(
            Guid? accountGuid,
            long? countryId,
            long? cityId,
            string? district,
            string? street,
            string? building,
            string? apartment,
            string? postalCode)
        {

            addressFingerprintRecord = Build(accountGuid, countryId, cityId, district, street, building,
                apartment, postalCode);

        }


        private AddressFingerprintRecord Build(
            Guid? accountGuid,
            long? countryId,
            long? cityId,
            string? district,
            string? street,
            string? building,
            string? apartment,
            string? postalCode)
        {
            static string N(string? s)
                => string.IsNullOrWhiteSpace(s)
                    ? ""
                    : NormalizeToken(s);

            var canonical = string.Join("|", new[]
            {
            "v1",
            accountGuid?.ToString("N") ?? "",
            countryId?.ToString() ?? "",
            cityId?.ToString() ?? "",
            N(district),
            N(street),
            N(building),
            N(apartment),
            N(postalCode)
        });

            var hash = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(canonical)));

            return new AddressFingerprintRecord("v1", canonical, hash);

        }

        private static string NormalizeToken(string value)
        {
            value = value.Trim().ToLowerInvariant();
            value = System.Text.RegularExpressions.Regex.Replace(value, @"\s+", " ");
            value = value.Replace(".", "").Replace(",", "");
            return value;
        }





        //=============================== INHERITENCE ==============================\\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>


        public override bool Equals(object? obj)
        {
            return obj is AddressFingerprintRecord addressFingerprintRecord && Equals(addressFingerprintRecord);
        }

        public bool Equals(AddressFingerprint? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return string.Equals(addressFingerprintRecord.Version, other.Version, StringComparison.OrdinalIgnoreCase)
                && string.Equals(addressFingerprintRecord.CanonicalValue, other.CanonicalValue, StringComparison.OrdinalIgnoreCase)
                && string.Equals(addressFingerprintRecord.Hash, other.Hash, StringComparison.OrdinalIgnoreCase);

        }

        public static bool Equals(AddressFingerprint? left, AddressFingerprint? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return string.Equals(left.Version, right.Version, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left.CanonicalValue, right.CanonicalValue, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left.Hash, right.Hash, StringComparison.OrdinalIgnoreCase);

        }

        // ================= OPERATORS

        public static bool operator ==(AddressFingerprint? left, AddressFingerprint? right)
        {
            if (left is null && right is null)
                return true;

            if (left is null || right is null)
                return false;

            return Equals(left, right);
        }

        public static bool operator !=(AddressFingerprint? left, AddressFingerprint? right)
        {
            return !(left == right);
        }


        // ================= HASH CODE 
        public override int GetHashCode()
        {

            var hash = new HashCode();

            hash.Add(addressFingerprintRecord.Version, StringComparer.OrdinalIgnoreCase);
            hash.Add(addressFingerprintRecord.CanonicalValue, StringComparer.OrdinalIgnoreCase);
            hash.Add(addressFingerprintRecord.Hash, StringComparer.OrdinalIgnoreCase);

            return hash.ToHashCode();
        }

        public int GetHashCode(AddressFingerprint obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();

            hash.Add(obj.Version, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj.CanonicalValue, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj.Hash, StringComparer.OrdinalIgnoreCase);

            return hash.ToHashCode();

        }


    }

    public class Address
    {

        // =============================== CONSTS | LIMITS ===============================
        private const int MaxLabelLength = 100;
        private const int MaxDistrictLength = 255;
        private const int MaxStreetLength = 255;
        private const int MaxBuildingLength = 255;
        private const int MaxApartmentLength = 255;
        private const int MaxPostalCodeLength = 20;
        private const int MaxAddressLineLength = 255;



        // =============================== STATUS FLAGS ===============================
        // These mirror the intent of dbo.AccountFlags as bitkeys.

        public static long Active = 1;
        public static long Primary = 2;
        public static long Deleted = 4;
        public static long Suspended = 8;
        public static long Verified = 16;
        public static long Requested = 32;
        public static long Reversed = 64;
        public static long Temporary = 128;
        public static long Planet = 256;
        public static long HasEntity = 512;


        // =============================== ADDRESS FIELDS ===============================

        private long _ID;
        private Guid _GUID;

        private long _account_id;
        private Guid _account_guid;

        private long _address_type;

        private string? _label;

        private long? _country_id;
        private long? _city_id;

        private string? _district;
        private string? _street;
        private string? _building;
        private string? _apartment;
        private string? _postal_code;

        private string? _address_line1;
        private string? _address_line2;

        private NetTopologySuite.Geometries.Point? _location;
        //========================//
        private double? _latitude;
        private double? _longitude;
        //========================//

        private bool _is_active;
        private bool _is_primary;

        private DateTime _created_at;
        private DateTime _updated_at;
        private DateTime? _deleted_at;
        private long _status;
        private byte[] _row_version;



        // =================================== SPECIAL FIELDS =========================================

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


        // =============================== PROPERTIES ===============================

        public long ID { get => _ID; private set => _ID = value; }
        public Guid GUID { get => _GUID; private set => _GUID = value; }

        public long AccountId { get => _account_id; private set => _account_id = value; }
        public Guid AccountGuid { get => _account_guid; private set => _account_guid = value; }

        public long AddressType { get => _address_type; private set => _address_type = value; }

        public string? Label { get => _label; private set => _label = value; }

        public long? CountryId { get => _country_id; private set => _country_id = value; }
        public long? CityId { get => _city_id; private set => _city_id = value; }

        public string? District { get => _district; private set => _district = value; }
        public string? Street { get => _street; private set => _street = value; }
        public string? Building { get => _building; private set => _building = value; }
        public string? Apartment { get => _apartment; private set => _apartment = value; }
        public string? PostalCode { get => _postal_code; private set => _postal_code = value; }

        public string? AddressLine1 { get => _address_line1; private set => _address_line1 = value; }
        public string? AddressLine2 { get => _address_line2; private set => _address_line2 = value; }

        public NetTopologySuite.Geometries.Point? Location { get => _location; private set => _location = value; }

        public double? Latitude { get => _latitude; private set => _latitude = value; }
        public double? Longitude { get => _longitude; private set => _longitude = value; }

        public bool IsActive { get => _is_active; private set => _is_active = value; }
        public bool IsPrimary { get => _is_primary; private set => _is_primary = value; }

        public DateTime CreatedAt { get => _created_at; private set => _created_at = value; }
        public DateTime UpdatedAt { get => _updated_at; private set => _updated_at = value; }
        public DateTime? DeletedAt { get => _deleted_at; private set => _deleted_at = value; }
        public long Status { get => _status; private set => _status = value; }
        public byte[] RowVersion { get => _row_version; private set => _row_version = value; }




        // =============================== CONSTRUCTORS ===============================

        // =========== FULL COPY CONSTRUCTOR =================
        public Address(Address newAddress)
        {
            if (newAddress is null)
                throw new ArgumentNullException(nameof(newAddress), "\"Address\" cannot be null.");

            _ID = newAddress._ID;
            _GUID = newAddress._GUID;
            _account_id = newAddress._account_id;
            _account_guid = newAddress._account_guid;
            _address_type = newAddress._address_type;
            _label = newAddress._label;
            _country_id = newAddress._country_id;
            _city_id = newAddress._city_id;
            _district = newAddress._district;
            _street = newAddress._street;
            _building = newAddress._building;
            _apartment = newAddress._apartment;
            _postal_code = newAddress._postal_code;
            _address_line1 = newAddress._address_line1;
            _address_line2 = newAddress._address_line2;
            _location = newAddress._location;
            _latitude = newAddress._latitude;
            _longitude = newAddress._longitude;
            _is_active = newAddress._is_active;
            _is_primary = newAddress._is_primary;
            _created_at = newAddress._created_at;
            _updated_at = newAddress._updated_at;
            _deleted_at = newAddress._deleted_at;
            _status = newAddress._status;
            _row_version = newAddress._row_version;

        }

        // =========== DE/HYDRATION CONSTRUCTOR =================
        private Address(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long addressType,
            string? label,
            long? countryId,
            long? cityId,
            string? district,
            string? street,
            string? building,
            string? apartment,
            string? postalCode,
            string? addressLine1,
            string? addressLine2,
            NetTopologySuite.Geometries.Point? location,
            bool isActive,
            bool isPrimary,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status,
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

            if (addressType < 0)
                throw new ArgumentOutOfRangeException(nameof(addressType), "\"address type\" must be non-negative.");

            label = NormalizeNullableText(label);

            if (countryId is not null && countryId < 1)
                throw new ArgumentOutOfRangeException(nameof(countryId), "\"country id\" must be positive.");

            if (cityId is not null && cityId < 1)
                throw new ArgumentOutOfRangeException(nameof(cityId), "\"city id\" must be positive.");

            district = NormalizeNullableText(district);
            street = NormalizeNullableText(street);
            building = NormalizeNullableText(building);
            apartment = NormalizeNullableText(apartment);
            postalCode = NormalizeNullableText(postalCode);
            addressLine1 = NormalizeNullableText(addressLine1);
            addressLine2 = NormalizeNullableText(addressLine2);

            ValidateLength(label, MaxLabelLength, "label");
            ValidateLength(district, MaxDistrictLength, "district");
            ValidateLength(street, MaxStreetLength, "street");
            ValidateLength(building, MaxBuildingLength, "building");
            ValidateLength(apartment, MaxApartmentLength, "apartment");
            ValidateLength(postalCode, MaxPostalCodeLength, "postal code");
            ValidateLength(addressLine1, MaxAddressLineLength, "address line1");
            ValidateLength(addressLine2, MaxAddressLineLength, "address line2");

            if (createdAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(createdAt), "\"created at\" cannot be in the future.");

            if (updatedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(updatedAt), "\"updated at\" cannot be in the future.");

            if (deletedAt is not null && deletedAt > DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(deletedAt), "\"deleted at\" cannot be in the future.");


            _ID = id;
            _GUID = guid;
            _account_id = accountId;
            _account_guid = accountGuid;
            _address_type = addressType;
            _label = label;
            _country_id = countryId;
            _city_id = cityId;
            _district = district;
            _street = street;
            _building = building;
            _apartment = apartment;
            _postal_code = postalCode;
            _address_line1 = addressLine1;
            _address_line2 = addressLine2;
            _location = location;
            if (_location is not null)
            {
                _latitude = _location.Y;
                _longitude = _location.X;
            }
            else
            {
                _latitude = default(double);
                _longitude = default(double);
            }
            _is_active = isActive;
            _is_primary = isPrimary;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;
            _row_version = rowVersion;

        }



        // =========== CREATION FACTORY CONSTRUCTOR =================
        private Address(
            long accountId,
            Guid accountGuid,
            long addressType,
            string? label,
            long? countryId,
            long? cityId,
            string? district,
            string? street,
            string? building,
            string? apartment,
            string? postalCode,
            string? addressLine1,
            string? addressLine2,
            NetTopologySuite.Geometries.Point? location,
            bool isActive,
            bool isPrimary,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status)
        {

            _account_id = accountId;
            _account_guid = accountGuid;
            _address_type = addressType;
            _label = label;
            _country_id = countryId;
            _city_id = cityId;
            _district = district;
            _street = street;
            _building = building;
            _apartment = apartment;
            _postal_code = postalCode;
            _address_line1 = addressLine1;
            _address_line2 = addressLine2;
            _location = location;
            if (_location is not null)
            {
                _latitude = _location.Y;
                _longitude = _location.X;
            }
            else
            {
                _latitude = default(double);
                _longitude = default(double);
            }
            _is_active = isActive;
            _is_primary = isPrimary;
            _created_at = createdAt;
            _updated_at = updatedAt;
            _deleted_at = deletedAt;
            _status = status;

        }


        // =============================== CREATION FACTORY ===============================

        public static Address Create(
            long accountId,
            Guid accountGuid,
            long addressType,
            DateTime updateTime,
            string? label = null,
            long? countryId = null,
            long? cityId = null,
            string? district = null,
            string? street = null,
            string? building = null,
            string? apartment = null,
            string? postalCode = null,
            string? addressLine1 = null,
            string? addressLine2 = null,
            NetTopologySuite.Geometries.Point? location = null,
            bool isPrimary = false)
        {

            ValidateUtcNow(updateTime);

            if (accountId < 1)
                throw new ArgumentOutOfRangeException(nameof(accountId), "\"account id\" must be positive.");

            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));

            if (addressType < 0)
                throw new ArgumentOutOfRangeException(nameof(addressType), "\"address type\" must be non-negative.");


            label = NormalizeNullableText(label);

            if (countryId is not null && countryId < 1)
                throw new ArgumentOutOfRangeException(nameof(countryId), "\"country id\" must be positive.");

            if (cityId is not null && cityId < 1)
                throw new ArgumentOutOfRangeException(nameof(cityId), "\"city id\" must be positive.");

            district = NormalizeNullableText(district);
            street = NormalizeNullableText(street);
            building = NormalizeNullableText(building);
            apartment = NormalizeNullableText(apartment);
            postalCode = NormalizeNullableText(postalCode);
            addressLine1 = NormalizeNullableText(addressLine1);
            addressLine2 = NormalizeNullableText(addressLine2);

            ValidateLength(label, MaxLabelLength, "label");
            ValidateLength(district, MaxDistrictLength, "district");
            ValidateLength(street, MaxStreetLength, "street");
            ValidateLength(building, MaxBuildingLength, "building");
            ValidateLength(apartment, MaxApartmentLength, "apartment");
            ValidateLength(postalCode, MaxPostalCodeLength, "postal code");
            ValidateLength(addressLine1, MaxAddressLineLength, "address line1");
            ValidateLength(addressLine2, MaxAddressLineLength, "address line2");


            return new Address(
                accountId: accountId,
                accountGuid: accountGuid,
                addressType: addressType,
                label: label,
                countryId: countryId,
                cityId: cityId,
                district: district,
                street: street,
                building: building,
                apartment: apartment,
                postalCode: postalCode,
                addressLine1: addressLine1,
                addressLine2: addressLine2,
                location: location,
                isActive: true,
                isPrimary: isPrimary,
                createdAt: updateTime,
                updatedAt: updateTime,
                deletedAt: null,
                status: isPrimary ? (Active | Primary) : Active);

        }




        // =============================== FROM DATABASE FACTORY ===============================

        public static Address ReconstituteFromDB(
            long id,
            Guid guid,
            long accountId,
            Guid accountGuid,
            long addressType,
            string? label,
            long? countryId,
            long? cityId,
            string? district,
            string? street,
            string? building,
            string? apartment,
            string? postalCode,
            string? addressLine1,
            string? addressLine2,
            NetTopologySuite.Geometries.Point? location,
            bool isActive,
            bool isPrimary,
            DateTime createdAt,
            DateTime updatedAt,
            DateTime? deletedAt,
            long status,
            byte[] rowVersion)
        {

            return new Address(
                id,
                guid,
                accountId,
                accountGuid,
                addressType,
                label,
                countryId,
                cityId,
                district,
                street,
                building,
                apartment,
                postalCode,
                addressLine1,
                addressLine2,
                location,
                isActive,
                isPrimary,
                createdAt,
                updatedAt,
                deletedAt,
                status,
                rowVersion);
        }



        // =============================== SNAPSHOT ===============================

        public AddressSnapshot ToSnapshot()
        {
            return new AddressSnapshot(
                _ID, _GUID, _account_id, _account_guid, _address_type, _label, _country_id, _city_id,
                _district, _street, _building, _apartment, _postal_code, _address_line1, _address_line2,
                _location, _latitude, Longitude, _is_active, _is_primary, _created_at, _updated_at, _deleted_at, _status, _row_version);
        }


        // =============================== COMPARISON KEY ===============================

        public AddressComparisonKey ToComparisonKey()
        {

            return new AddressComparisonKey(
                _country_id,
                _city_id,
                _district,
                _street,
                _building,
                _apartment,
                _postal_code);
        }

        public AddressComparisonKey ToComparisonKey(
            long? countryId,
            long? cityId,
            string? district,
            string? street,
            string? building,
            string? apartment,
            string? postalCode)
        {

            if (countryId is not null && countryId < 1)
                throw new ArgumentOutOfRangeException(nameof(countryId), "\"country id\" must be positive.");

            if (cityId is not null && cityId < 1)
                throw new ArgumentOutOfRangeException(nameof(cityId), "\"city id\" must be positive.");

            district = NormalizeNullableText(district);
            street = NormalizeNullableText(street);
            building = NormalizeNullableText(building);
            apartment = NormalizeNullableText(apartment);
            postalCode = NormalizeNullableText(postalCode);

            ValidateLength(district, MaxDistrictLength, "district");
            ValidateLength(street, MaxStreetLength, "street");
            ValidateLength(building, MaxBuildingLength, "building");
            ValidateLength(apartment, MaxApartmentLength, "apartment");
            ValidateLength(postalCode, MaxPostalCodeLength, "postal code");

            return new AddressComparisonKey(
                countryId,
                cityId,
                district,
                street,
                building,
                apartment,
                postalCode);
        }



        // ============= FINGERPRINT KEY =================

        public AddressFingerprint ToFingerprint()
        {

            return new AddressFingerprint(
                accountGuid: _account_guid,
                countryId: _country_id,
                cityId: _city_id,
                district: _district,
                street: _street,
                building: _building,
                apartment: _apartment,
                postalCode: _postal_code);
        }

        public AddressFingerprint ToFingerprint(
            Guid accountGuid,
            long? countryId,
            long? cityId,
            string? district,
            string? street,
            string? building,
            string? apartment,
            string? postalCode)
        {

            if (accountGuid == Guid.Empty)
                throw new ArgumentException("\"account guid\" cannot be empty.", nameof(accountGuid));

            if (countryId is not null && countryId < 1)
                throw new ArgumentOutOfRangeException(nameof(countryId), "\"country id\" must be positive.");

            if (cityId is not null && cityId < 1)
                throw new ArgumentOutOfRangeException(nameof(cityId), "\"city id\" must be positive.");

            district = NormalizeNullableText(district);
            street = NormalizeNullableText(street);
            building = NormalizeNullableText(building);
            apartment = NormalizeNullableText(apartment);
            postalCode = NormalizeNullableText(postalCode);

            ValidateLength(district, MaxDistrictLength, "district");
            ValidateLength(street, MaxStreetLength, "street");
            ValidateLength(building, MaxBuildingLength, "building");
            ValidateLength(apartment, MaxApartmentLength, "apartment");
            ValidateLength(postalCode, MaxPostalCodeLength, "postal code");


            return new AddressFingerprint(
                accountGuid: accountGuid,
                countryId: countryId,
                cityId: cityId,
                district: district,
                street: street,
                building: building,
                apartment: apartment,
                postalCode: postalCode);
        }




        // =============================== ID | GUID MIGRATION SUPPORT ===============================

        public void GiveAlternativeID_DbImigrationCaseOnly(long id)
        {
            if (id < 1)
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




        // =============================== ADDRESS BUSINESS ===============================

        public void ChangeAddressType(long addressType, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (addressType < 0)
                throw new ArgumentOutOfRangeException(nameof(addressType), "\"address type\" must be non-negative.");

            if (_address_type == addressType)
                return;

            _address_type = addressType;
            _updated_at = updateTime;
        }

        public void ChangeLabel(string? label, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            label = NormalizeNullableText(label);
            ValidateLength(label, MaxLabelLength, "label");

            if (_label == label)
                return;

            _label = label;
            _updated_at = updateTime;
        }

        public void ChangeCountry(long? country, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (country is not null && country < 1)
                throw new ArgumentOutOfRangeException(nameof(country), "\"country\" must be positive.");

            if (_country_id == country)
                return;

            _city_id = null; // Clear city if country changes
            _district = null; // Clear district if country changes
            _street = null; // Clear street if country changes
            _building = null; // Clear building if country changes
            _apartment = null; // Clear apartment if country changes
            _postal_code = null; // Clear postal code if country changes
            _address_line1 = null; // Clear address line1 if country changes
            _address_line2 = null; // Clear address line2 if country changes
            _location = null;

            _country_id = country;
            _updated_at = updateTime;
        }

        public void ChangeCity(long? city, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (city is not null && city < 1)
                throw new ArgumentOutOfRangeException(nameof(city), "\"city\" must be positive.");

            if (_city_id == city)
                return;


            _district = null; // Clear district if country changes
            _street = null; // Clear street if country changes
            _building = null; // Clear building if country changes
            _apartment = null; // Clear apartment if country changes
            _postal_code = null; // Clear postal code if country changes
            _address_line1 = null; // Clear address line1 if country changes
            _address_line2 = null; // Clear address line2 if country changes
            _location = null;

            _city_id = city;
            _updated_at = updateTime;
        }

        public void ChangeDistrict(string? district, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            district = NormalizeNullableText(district);
            ValidateLength(district, MaxDistrictLength, "district");

            if (_district == district)
                return;


            _street = null; // Clear street if country changes
            _building = null; // Clear building if country changes
            _apartment = null; // Clear apartment if country changes
            _postal_code = null; // Clear postal code if country changes
            _address_line1 = null; // Clear address line1 if country changes
            _address_line2 = null; // Clear address line2 if country changes
            _location = null;

            _district = district;
            _updated_at = updateTime;
        }

        public void ChangeStreet(string? street, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            street = NormalizeNullableText(street);
            ValidateLength(street, MaxStreetLength, "street");

            if (_street == street)
                return;


            _building = null; // Clear building if country changes
            _apartment = null; // Clear apartment if country changes
            _postal_code = null; // Clear postal code if country changes
            _address_line1 = null; // Clear address line1 if country changes
            _address_line2 = null; // Clear address line2 if country changes
            _location = null;

            _street = street;
            _updated_at = updateTime;
        }

        public void ChangeBuilding(string? building, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            building = NormalizeNullableText(building);
            ValidateLength(building, MaxBuildingLength, "building");

            if (_building == building)
                return;


            _apartment = null; // Clear apartment if country changes
            _address_line1 = null; // Clear address line1 if country changes
            _address_line2 = null; // Clear address line2 if country changes

            _building = building;
            _updated_at = updateTime;
        }

        public void ChangeApartment(string? apartment, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            apartment = NormalizeNullableText(apartment);
            ValidateLength(apartment, MaxApartmentLength, "apartment");

            if (_apartment == apartment)
                return;


            _address_line1 = null; // Clear address line1 if country changes
            _address_line2 = null; // Clear address line2 if country changes

            _apartment = apartment;
            _updated_at = updateTime;
        }

        public void ChangePostalCode(string? postalCode, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            postalCode = NormalizeNullableText(postalCode);
            ValidateLength(postalCode, MaxPostalCodeLength, "postal code");

            if (_postal_code == postalCode)
                return;


            _building = null; // Clear building if country changes
            _apartment = null; // Clear apartment if country changes
            _address_line1 = null; // Clear address line1 if country changes
            _address_line2 = null; // Clear address line2 if country changes

            _postal_code = postalCode;
            _updated_at = updateTime;
        }

        public void ChangeAddressLine1(string? addressLine1, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            addressLine1 = NormalizeNullableText(addressLine1);
            ValidateLength(addressLine1, MaxAddressLineLength, "address line1");

            if (_address_line1 == addressLine1)
                return;


            _address_line2 = null; // Clear address line2 if country changes

            _address_line1 = addressLine1;
            _updated_at = updateTime;
        }

        public void ChangeAddressLine2(string? addressLine2, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            addressLine2 = NormalizeNullableText(addressLine2);
            ValidateLength(addressLine2, MaxAddressLineLength, "address line2");

            if (_address_line2 == addressLine2)
                return;


            _address_line1 = null; // Clear address line1 if country changes

            _address_line2 = addressLine2;
            _updated_at = updateTime;
        }

        public void ChangeLocation(NetTopologySuite.Geometries.Point? location, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (PointsEquals(_location, location, .000001))
                return;

            _country_id = null; // Clear country if location changes
            _city_id = null; // Clear city if country changes
            _district = null; // Clear district if country changes
            _street = null; // Clear street if country changes
            _building = null; // Clear building if country changes
            _apartment = null; // Clear apartment if country changes
            _postal_code = null; // Clear postal code if country changes
            _address_line1 = null; // Clear address line1 if country changes
            _address_line2 = null; // Clear address line2 if country changes

            _location = location;
            if (_location is not null)
            {
                _latitude = _location.Y;
                _longitude = _location.X;
            }
            else
            {
                _latitude = default(double);
                _longitude = default(double);
            }

            _updated_at = updateTime;

        }



        // ================================ UPDATED_AT BUSSINES ===============================

        public void UpdateTimestamp(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);
            _updated_at = updateTime;
        }

        public void UpdateTimestampUTC()
        {
            _updated_at = DateTime.UtcNow;
        }



        // ================================ STATUS BUSSINES ===============================

        public void ChangeStatus(long status, DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_status == status)
                return;

            _status = status;
            _updated_at = updateTime;
        }


        // ========== BITKEYS OPERATIONS 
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



        // ============= ACTIVATION OPERATIONS
        public void Activate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_is_active && (_status & Active) == Active)
                return;

            _is_active = true;
            _status |= Active;
            _updated_at = updateTime;
        }

        public void Deactivate(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_active && (_status & Active) == 0)
                return;

            _is_primary = false;
            _status &= ~Primary;

            _is_active = false;
            _status &= ~Active;
            _updated_at = updateTime;
        }

        public bool IsActive_()
        {
            return _is_active && (_status & Active) == Active;
        }


        // ========== PRIORITY OPERATIONS
        public void Prime(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_is_primary && (_status & Primary) == Primary)
                return;

            _is_active = true;
            _status |= Active;

            _deleted_at = null;
            _status &= ~Deleted;

            _is_primary = true;
            _status |= Primary;
            _updated_at = updateTime;
        }

        public void Unprime(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (!_is_primary && (_status & Primary) == 0)
                return;

            _is_primary = false;
            _status &= ~Primary;
            _updated_at = updateTime;
        }

        public bool IsPrimary_()
        {
            return _is_primary && (_status & Primary) == Primary;
        }


        // ========== DELETION OPERATIONS
        public void Delete(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at is not null && (_status & Deleted) == Deleted)
                return;

            _is_primary = false;
            _status &= ~Primary;

            _is_active = false;
            _status &= ~Active;

            _deleted_at = updateTime;
            _status |= Deleted;
            _updated_at = updateTime;
        }

        public void Restore(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if (_deleted_at is null && (_status & Deleted) == 0)
                return;

            _is_active = true;
            _status |= Active;

            _deleted_at = null;
            _status &= ~Deleted;
            _updated_at = updateTime;
        }

        public bool IsDeleted()
        {
            return _deleted_at is not null && (_status & Deleted) == Deleted;
        }


        // ========== SUSPEND OPERATIONS
        public void Suspend(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Suspended) == Suspended)
                return;

            _status |= Suspended;
            _updated_at = updateTime;
        }

        public void Unsuspend(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Suspended) == 0)
                return;

            _status &= ~Suspended;
            _updated_at = updateTime;
        }

        public bool IsSuspended()
        {
            return (_status & Suspended) == Suspended;
        }


        // ========== REQUEST OPERATIONS
        public void Request(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Requested) == Requested)
                return;

            _status |= Requested;
            _updated_at = updateTime;
        }

        public void Unrequest(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Requested) == 0)
                return;

            _status &= ~Requested;
            _updated_at = updateTime;
        }

        public bool IsRequested()
        {
            return (_status & Requested) == Requested;
        }


        // ========== REVERSE OPERATIONS
        public void Reverse(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Reversed) == Reversed)
                return;

            _status |= Reversed;
            _updated_at = updateTime;
        }

        public void Unreverse(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Reversed) == 0)
                return;

            _status &= ~Reversed;
            _updated_at = updateTime;
        }

        public bool IsReversed()
        {
            return (_status & Reversed) == Reversed;
        }


        // ========== MAKE TEMPORRY OPERATIONS
        public void MakeTemporary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Temporary) == Temporary)
                return;

            _status |= Temporary;
            _updated_at = updateTime;
        }

        public void RemoveTemporary(DateTime updateTime)
        {
            ValidateUtcNow(updateTime);

            if ((_status & Temporary) == 0)
                return;

            _status &= ~Temporary;
            _updated_at = updateTime;
        }

        public bool IsTemporaryStatus()
        {
            return (_status & Temporary) == Temporary;
        }



        // ====================================== HELPERS =========================================

        private void RebuildFlagsFromStatus()
        {
            _is_active = (_status & Active) == Active;
            _is_primary = (_status & Primary) == Primary;
        }

        private void RebuildStatusFromFlags()
        {
            _status = 0;

            if (_is_active)
                _status |= Active;
            if (_is_primary)
                _status |= Primary;
            if (_deleted_at is not null)
                _status |= Deleted;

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

        private static void ValidateLength(string? value, int maxLength, string fieldName)
        {
            if (value is not null && value.Length > maxLength)
                throw new InvalidOperationException($"Maximum \"{fieldName}\" Length is {maxLength} characters.");
        }

        public static bool PointsEquals(NetTopologySuite.Geometries.Point? left,
            NetTopologySuite.Geometries.Point? right, double tolerance = 0.0)
        {

            ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            bool zEqual =
                (double.IsNaN(left.Z) && double.IsNaN(right.Z))
                || Math.Abs(left.Z - right.Z) <= tolerance;

            return Math.Abs(left.X - right.X) <= tolerance
                && Math.Abs(left.Y - right.Y) <= tolerance
                && zEqual;

        }




        //=============================== INHERITENCE ==============================\\

        // =============== IEQUATABLE<> | IEQUALITY_COMPARER<>
        public override bool Equals(object? obj)
        {
            return obj is Address address && Equals(address);
        }

        public bool Equals(Address? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return this._ID == other._ID
                && this._GUID == other._GUID
                && this._account_id == other._account_id
                && this._account_guid == other._account_guid
                && this._address_type == other._address_type
                && this._label == other._label
                && this._country_id == other._country_id
                && this._city_id == other._city_id
                && string.Equals(this._district, other._district, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._street, other._street, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._building, other._building, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._apartment, other._apartment, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._postal_code, other._postal_code, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._address_line1, other._address_line1, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._address_line2, other._address_line2, StringComparison.OrdinalIgnoreCase)
                && PointsEquals(this._location, other._location)
                && this._is_active == other._is_active
                && this._is_primary == other._is_primary
                && this._created_at == other._created_at
                && this._updated_at == other._updated_at
                && this._deleted_at == other._deleted_at
                && this._status == other._status
                && SequenceEqual(this._row_version, other._row_version);

        }

        public static bool Equals(Address? left, Address? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._ID == right._ID
                && left._GUID == right._GUID
                && left._account_id == right._account_id
                && left._account_guid == right._account_guid
                && left._address_type == right._address_type
                && left._label == right._label
                && left._country_id == right._country_id
                && left._city_id == right._city_id
                && string.Equals(left._district, right._district, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._street, right._street, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._building, right._building, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._apartment, right._apartment, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._postal_code, right._postal_code, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._address_line1, right._address_line1, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._address_line2, right._address_line2, StringComparison.OrdinalIgnoreCase)
                && PointsEquals(left._location, right._location)
                && left._is_active == right._is_active
                && left._is_primary == right._is_primary
                && left._created_at == right._created_at
                && left._updated_at == right._updated_at
                && left._deleted_at == right._deleted_at
                && left._status == right._status
                && SequenceEqual(left._row_version, right._row_version);

        }



        public bool ComparisonKeyEquals(object? obj)
        {
            return obj is Address address && ComparisonKeyEquals(address);
        }

        public bool ComparisonKeyEquals(Address? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return this._country_id == other._country_id
                && this._city_id == other._city_id
                && string.Equals(this._district, other._district, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._street, other._street, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._building, other._building, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._apartment, other._apartment, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this._postal_code, other._postal_code, StringComparison.OrdinalIgnoreCase);

        }

        public static bool ComparisonKeyEquals(Address? left, Address? right)
        {

            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left._country_id == right._country_id
                && left._city_id == right._city_id
                && string.Equals(left._district, right._district, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._street, right._street, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._building, right._building, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._apartment, right._apartment, StringComparison.OrdinalIgnoreCase)
                && string.Equals(left._postal_code, right._postal_code, StringComparison.OrdinalIgnoreCase);

        }



        public bool FingerprintEquals(object? obj)
        {
            return obj is Address address && FingerprintEquals(address);
        }

        public bool FingerprintEquals(Address? other)
        {

            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return this.ToFingerprint() == other.ToFingerprint();
        }

        public static bool FingerprintEquals(Address? left, Address? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.ToFingerprint() == right.ToFingerprint();
        }



        // ================= OPERATORS
        public static bool operator ==(Address? left, Address? right)
        {
            if (left is null && right is null)
                return true;

            if (left is null || right is null)
                return false;

            return Equals(left, right);
        }

        public static bool operator !=(Address? left, Address? right)
        {
            return !(left == right);
        }



        // ================= HASH CODE 
        public override int GetHashCode()
        {

            var hash = new HashCode();

            hash.Add(_ID);
            hash.Add(_GUID);
            hash.Add(_account_id);
            hash.Add(_account_guid);
            hash.Add(_address_type);
            hash.Add(_country_id);
            hash.Add(_city_id);
            hash.Add(_district, StringComparer.OrdinalIgnoreCase);
            hash.Add(_street, StringComparer.OrdinalIgnoreCase);
            hash.Add(_building, StringComparer.OrdinalIgnoreCase);
            hash.Add(_apartment, StringComparer.OrdinalIgnoreCase);
            hash.Add(_postal_code, StringComparer.OrdinalIgnoreCase);
            hash.Add(_address_line1, StringComparer.OrdinalIgnoreCase);
            hash.Add(_address_line2, StringComparer.OrdinalIgnoreCase);
            hash.Add(_location);
            hash.Add(_is_active);
            hash.Add(_is_primary);
            hash.Add(_created_at);
            hash.Add(_updated_at);
            hash.Add(_deleted_at);
            hash.Add(_status);
            hash.AddBytes(_row_version);

            return hash.ToHashCode();

        }

        public static int GetHashCode(Address obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();

            hash.Add(obj._ID);
            hash.Add(obj._GUID);
            hash.Add(obj._account_id);
            hash.Add(obj._account_guid);
            hash.Add(obj._address_type);
            hash.Add(obj._country_id);
            hash.Add(obj._city_id);
            hash.Add(obj._district, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._street, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._building, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._apartment, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._postal_code, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._address_line1, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._address_line2, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._location);
            hash.Add(obj._is_active);
            hash.Add(obj._is_primary);
            hash.Add(obj._created_at);
            hash.Add(obj._updated_at);
            hash.Add(obj._deleted_at);
            hash.Add(obj._status);
            hash.AddBytes(obj._row_version);

            return hash.ToHashCode();

        }



        public int GetHashCodeComparisonKey()
        {

            var hash = new HashCode();
            hash.Add(_country_id);
            hash.Add(_city_id);
            hash.Add(_district, StringComparer.OrdinalIgnoreCase);
            hash.Add(_street, StringComparer.OrdinalIgnoreCase);
            hash.Add(_building, StringComparer.OrdinalIgnoreCase);
            hash.Add(_apartment, StringComparer.OrdinalIgnoreCase);
            hash.Add(_postal_code, StringComparer.OrdinalIgnoreCase);

            return hash.ToHashCode();

        }

        public static int GetHashCodeComparisonKey(Address obj)
        {
            if (obj is null)
                return 0;

            var hash = new HashCode();
            hash.Add(obj._country_id);
            hash.Add(obj._city_id);
            hash.Add(obj._district, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._street, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._building, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._apartment, StringComparer.OrdinalIgnoreCase);
            hash.Add(obj._postal_code, StringComparer.OrdinalIgnoreCase);

            return hash.ToHashCode();

        }



        public int GetHashCodeFingerprint()
        {
            return ToFingerprint().GetHashCode();
        }

        public static int GetHashCodeFingerprint(Address obj)
        {
            if (obj is null)
                return 0;

            return obj.ToFingerprint().GetHashCode();

        }


        // ============= byte[] SEQUENCE
        public static bool SequenceEqual(byte[]? x, byte[]? y)
        {

            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return x.AsSpan().SequenceEqual(y);

        }



        // ================================ 

        public static readonly IEqualityComparer<Address> FullComparer = new FullEqualityComparer();

        public static readonly IEqualityComparer<Address> ComparisonKeyComparer = new ComparisonKeyEqualityComparer();

        public static readonly IEqualityComparer<Address> FingerprintComparer = new FingerprintEqualityComparer();

        public static readonly IEqualityComparer<Address> GuidComparer = new GuidEqualityComparer();


        // ======================================================
        // NESTED COMPARER CLASSES
        // ======================================================

        private sealed class FullEqualityComparer : IEqualityComparer<Address>
        {

            public bool Equals(Address? left, Address? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left._ID == right._ID
                    && left._GUID == right._GUID
                    && left._account_id == right._account_id
                    && left._account_guid == right._account_guid
                    && left._address_type == right._address_type
                    && left._label == right._label
                    && left._country_id == right._country_id
                    && left._city_id == right._city_id
                    && string.Equals(left._district, right._district, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._street, right._street, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._building, right._building, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._apartment, right._apartment, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._postal_code, right._postal_code, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._address_line1, right._address_line1, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._address_line2, right._address_line2, StringComparison.OrdinalIgnoreCase)
                    && PointsEquals(left._location, right._location)
                    && left._is_active == right._is_active
                    && left._is_primary == right._is_primary
                    && left._created_at == right._created_at
                    && left._updated_at == right._updated_at
                    && left._deleted_at == right._deleted_at
                    && left._status == right._status
                    && SequenceEqual(left._row_version, right._row_version);

            }

            public int GetHashCode(Address obj)
            {
                if (obj is null)
                    return 0;

                var hash = new HashCode();

                hash.Add(obj._ID);
                hash.Add(obj._GUID);
                hash.Add(obj._account_id);
                hash.Add(obj._account_guid);
                hash.Add(obj._address_type);
                hash.Add(obj._country_id);
                hash.Add(obj._city_id);
                hash.Add(obj._district, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._street, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._building, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._apartment, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._postal_code, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._address_line1, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._address_line2, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._location);
                hash.Add(obj._is_active);
                hash.Add(obj._is_primary);
                hash.Add(obj._created_at);
                hash.Add(obj._updated_at);
                hash.Add(obj._deleted_at);
                hash.Add(obj._status);
                hash.AddBytes(obj._row_version);

                return hash.ToHashCode();

            }

        }

        private sealed class ComparisonKeyEqualityComparer : IEqualityComparer<Address>
        {

            public bool Equals(Address? left, Address? right)
            {

                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left._country_id == right._country_id
                    && left._city_id == right._city_id
                    && string.Equals(left._district, right._district, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._street, right._street, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._building, right._building, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._apartment, right._apartment, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(left._postal_code, right._postal_code, StringComparison.OrdinalIgnoreCase);

            }

            public int GetHashCode(Address obj)
            {
                if (obj is null)
                    return 0;

                var hash = new HashCode();
                hash.Add(obj._country_id);
                hash.Add(obj._city_id);
                hash.Add(obj._district, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._street, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._building, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._apartment, StringComparer.OrdinalIgnoreCase);
                hash.Add(obj._postal_code, StringComparer.OrdinalIgnoreCase);

                return hash.ToHashCode();

            }


        }

        private sealed class FingerprintEqualityComparer : IEqualityComparer<Address>
        {
            public bool Equals(Address? left, Address? right)
            {
                if (ReferenceEquals(left, right))
                    return true;

                if (left is null || right is null)
                    return false;

                return left.ToFingerprint() == right.ToFingerprint();
            }

            public int GetHashCode(Address obj)
            {
                if (obj is null)
                    return 0;

                return obj.ToFingerprint().GetHashCode();

            }

        }

        private sealed class GuidEqualityComparer : IEqualityComparer<Address>
        {
            public bool Equals(Address? x, Address? y)
            {
                if (ReferenceEquals(x, y))
                    return true;

                if (x is null || y is null)
                    return false;

                return x._GUID == y._GUID;
            }

            public int GetHashCode(Address obj)
            {
                return obj._GUID.GetHashCode();
            }
        }


    }

    #endregion


}
