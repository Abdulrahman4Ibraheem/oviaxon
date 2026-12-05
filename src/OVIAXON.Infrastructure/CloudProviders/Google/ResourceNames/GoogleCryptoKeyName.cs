
namespace OVIAXON.Infrastructure.Cloud.Google
{
    
    // ─────────────────────────────────────────────────────────────
    // Google · Crypto Key
    // ─────────────────────────────────────────────────────────────
    internal readonly record struct GoogleCryptoKeyName : IKeysCloudResourceName
    {
        public string ProjectId { get; }
        public string LocationId { get; }
        public string KeyRingId { get; }
        public string CryptoKeyId { get; }

        public CloudProvider Provider => CloudProvider.Google;

        public GoogleCryptoKeyName(string projectId, string locationId, string keyRingId, string cryptoKeyId)
        {
            ProjectId = CommonResourceNamesValidators.RequireNonBlank(projectId, nameof(projectId));
            LocationId = CommonResourceNamesValidators.RequireNonBlank(locationId, nameof(locationId));
            KeyRingId = CommonResourceNamesValidators.RequireNonBlank(keyRingId, nameof(keyRingId));
            CryptoKeyId = CommonResourceNamesValidators.RequireNonBlank(cryptoKeyId, nameof(cryptoKeyId));

            if (!GoogleResourceNameValidators.IsValidProjectId(ProjectId))
                throw new ArgumentException($"ProjectId '{ProjectId}' is invalid.", nameof(projectId));
            if (!GoogleResourceNameValidators.IsValidLocationId(LocationId))
                throw new ArgumentException($"LocationId '{LocationId}' is invalid.", nameof(locationId));
            if (!GoogleResourceNameValidators.IsValidKeyId(KeyRingId))
                throw new ArgumentException($"KeyRingId '{KeyRingId}' is invalid.", nameof(keyRingId));
            if (!GoogleResourceNameValidators.IsValidKeyId(CryptoKeyId))
                throw new ArgumentException($"CryptoKeyId '{CryptoKeyId}' is invalid.", nameof(cryptoKeyId));
        }

        public string ToResourceName() =>
            $"projects/{ProjectId}/locations/{LocationId}/keyRings/{KeyRingId}/cryptoKeys/{CryptoKeyId}";

        public string ToFullyQualifiedName() 
            => ToResourceName();

        public GoogleCryptoKeyVersionName ToCryptoKeyVersionName(string versionId)
            => new(ProjectId, LocationId, KeyRingId, CryptoKeyId, versionId);

        public static GoogleCryptoKeyName Parse(string resourceName)
        {
            if (!TryParse(resourceName, out var v))
                throw new FormatException($"Invalid Google CryptoKey resource name: '{resourceName}'.");
            return v;
        }

        public static bool TryParse(string? resourceName, out GoogleCryptoKeyName value)
        {
            value = default;
            if (string.IsNullOrWhiteSpace(resourceName))
                return false;
            var p = resourceName.Split('/');
            try
            {
                if (p.Length == 8 && p[0] == "projects" && p[2] == "locations"
                    && p[4] == "keyRings" && p[6] == "cryptoKeys")
                {
                    value = new GoogleCryptoKeyName(p[1], p[3], p[5], p[7]);
                    return true;
                }

            }
            catch (ArgumentException)
            {

            }

            return false;
        }


    }


}

