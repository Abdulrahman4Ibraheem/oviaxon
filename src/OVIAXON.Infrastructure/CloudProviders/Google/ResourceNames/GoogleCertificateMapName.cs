
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal readonly record struct GoogleCertificateMapName : ICertificatesCloudResourceName
    {
        public string ProjectId { get; }
        public string LocationId { get; }
        public string CertificateMapId { get; }

        public static CloudProvider Provider => CloudProvider.Google;

        public GoogleCertificateMapName(string projectId, string locationId, string certificateMapId)
        {
            ProjectId = CommonResourceNamesValidators.RequireNonBlank(projectId, nameof(projectId));
            LocationId = CommonResourceNamesValidators.RequireNonBlank(locationId, nameof(locationId));
            CertificateMapId = CommonResourceNamesValidators.RequireNonBlank(certificateMapId, nameof(certificateMapId));
        }

        public string ToParentResourceName()
            => $"projects/{ProjectId}/locations/{LocationId}";

        public string ToResourceName()
            => $"projects/{ProjectId}/locations/{LocationId}/certificateMaps/{CertificateMapId}";

        public string ToFullyQualifiedName()
            => ToResourceName();

        public static GoogleCertificateMapName Parse(string resourceName)
        {
            if (!TryParse(resourceName, out var value))
                throw new FormatException($"Invalid Google Certificate resource name: '{resourceName}'.");
            return value;
        }

        public static bool TryParse(string? resourceName, out GoogleCertificateMapName value)
        {
            value = default;
            if (string.IsNullOrWhiteSpace(resourceName))
                return false;
            var p = resourceName.Split('/');
            if (p.Length == 6 &&
                p[0] == "projects" && p[2] == "locations" && p[4] == "certificateMaps")
            {
                value = new GoogleCertificateMapName(p[1], p[3], p[5]);
                return true;
            }
            return false;
        }

    }

}

