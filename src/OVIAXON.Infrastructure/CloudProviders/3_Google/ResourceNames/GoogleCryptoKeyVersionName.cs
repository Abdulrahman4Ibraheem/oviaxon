
namespace OVIAXON.Infrastructure.Cloud.Google
{

    /// <summary>
    /// Google Cloud KMS crypto key version reference.
    /// The version ID is always numeric (Cloud KMS has no "latest" alias
    /// for crypto key versions; use the CryptoKey name to refer to the primary).
    /// </summary>
    internal readonly record struct GoogleCryptoKeyVersionName : IKeysCloudResourceName
    {
        public string ProjectId { get; }
        public string LocationId { get; }
        public string KeyRingId { get; }
        public string CryptoKeyId { get; }
        public string CryptoKeyVersionId { get; }

        public CloudProvider Provider => CloudProvider.Google;

        public GoogleCryptoKeyVersionName(
            string projectId,
            string locationId,
            string keyRingId,
            string cryptoKeyId,
            string cryptoKeyVersionId)
        {
            ProjectId = CommonResourceNamesValidators.RequireNonBlank(projectId, nameof(projectId));
            LocationId = CommonResourceNamesValidators.RequireNonBlank(locationId, nameof(locationId));
            KeyRingId = CommonResourceNamesValidators.RequireNonBlank(keyRingId, nameof(keyRingId));
            CryptoKeyId = CommonResourceNamesValidators.RequireNonBlank(cryptoKeyId, nameof(cryptoKeyId));
            CryptoKeyVersionId = CommonResourceNamesValidators.RequireNonBlank(
                cryptoKeyVersionId, nameof(cryptoKeyVersionId));

            if (!GoogleResourceNameValidators.IsValidProjectId(ProjectId))
                throw new ArgumentException(
                    $"ProjectId '{ProjectId}' is invalid.", nameof(projectId));
            if (!GoogleResourceNameValidators.IsValidLocationId(LocationId))
                throw new ArgumentException(
                    $"LocationId '{LocationId}' is invalid.", nameof(locationId));
            if (!GoogleResourceNameValidators.IsValidKeyId(KeyRingId))
                throw new ArgumentException(
                    $"KeyRingId '{KeyRingId}' is invalid.", nameof(keyRingId));
            if (!GoogleResourceNameValidators.IsValidKeyId(CryptoKeyId))
                throw new ArgumentException(
                    $"CryptoKeyId '{CryptoKeyId}' is invalid.", nameof(cryptoKeyId));
            if (!GoogleResourceNameValidators.IsValidCryptoKeyVersionId(CryptoKeyVersionId))
                throw new ArgumentException(
                    $"CryptoKeyVersionId '{CryptoKeyVersionId}' must be numeric (1-18 digits).",
                    nameof(cryptoKeyVersionId));
        }

        public string ToCryptoKeyResourceName() =>
            $"projects/{ProjectId}/locations/{LocationId}/keyRings/{KeyRingId}/cryptoKeys/{CryptoKeyId}";

        public string ToResourceName() 
            => $"{ToCryptoKeyResourceName()}/cryptoKeyVersions/{CryptoKeyVersionId}";

        public string ToFullyQualifiedName()
            => ToResourceName();

        public GoogleCryptoKeyName ToCryptoKeyName() =>
            new(ProjectId, LocationId, KeyRingId, CryptoKeyId);

        public static GoogleCryptoKeyVersionName Parse(string resourceName)
        {
            if (!TryParse(resourceName, out var v))
                throw new FormatException(
                    $"Invalid Google CryptoKeyVersion resource name: '{resourceName}'.");
            return v;
        }

        public static bool TryParse(string? resourceName, out GoogleCryptoKeyVersionName value)
        {
            value = default;
            if (string.IsNullOrWhiteSpace(resourceName)) 
                return false;

            var p = resourceName.Split('/');
            try
            {
                if (p.Length == 10
                    && p[0] == "projects" && p[2] == "locations"
                    && p[4] == "keyRings" && p[6] == "cryptoKeys"
                    && p[8] == "cryptoKeyVersions")
                {
                    value = new GoogleCryptoKeyVersionName(p[1], p[3], p[5], p[7], p[9]);
                    return true;
                }
            }
            catch (ArgumentException) { }

            return false;
        }
    }


}


