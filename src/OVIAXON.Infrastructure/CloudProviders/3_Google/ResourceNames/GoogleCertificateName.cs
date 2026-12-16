
namespace OVIAXON.Infrastructure.Cloud.Google
{

    /// <summary>
    /// Google Cloud Certificate Manager certificate reference (resource level).
    /// </summary>
    internal readonly record struct GoogleCertificateName : ICertificatesCloudResourceName
    {
        public string ProjectId { get; }
        public string LocationId { get; }
        public string CertificateId { get; }

        public CloudProvider Provider => CloudProvider.Google;

        public GoogleCertificateName(
            string projectId,
            string locationId,
            string certificateId)
        {
            ProjectId = CommonResourceNamesValidators.RequireNonBlank(projectId, nameof(projectId));
            LocationId = CommonResourceNamesValidators.RequireNonBlank(locationId, nameof(locationId));
            CertificateId = CommonResourceNamesValidators.RequireNonBlank(certificateId, nameof(certificateId));

            if (!GoogleResourceNameValidators.IsValidProjectId(ProjectId))
                throw new ArgumentException(
                    $"ProjectId '{ProjectId}' is invalid.", nameof(projectId));
            if (!GoogleResourceNameValidators.IsValidLocationId(LocationId))
                throw new ArgumentException(
                    $"LocationId '{LocationId}' is invalid.", nameof(locationId));
            if (!GoogleResourceNameValidators.IsValidCertificateId(CertificateId))
                throw new ArgumentException(
                    $"CertificateIdOrGuidOrArn '{CertificateId}' is invalid (1-63 chars of A-Z, a-z, 0-9, _, -).",
                    nameof(certificateId));
        }

        public string ToParentResourceName() =>
            $"projects/{ProjectId}/locations/{LocationId}";

        public string ToResourceName() 
            => $"{ToParentResourceName()}/certificates/{CertificateId}";

        public string ToFullyQualifiedName()
            => ToResourceName();

        public static GoogleCertificateName Parse(string resourceName)
        {
            if (!TryParse(resourceName, out var v))
                throw new FormatException(
                    $"Invalid Google Certificate resource name: '{resourceName}'.");
            return v;
        }

        public static bool TryParse(string? resourceName, out GoogleCertificateName value)
        {
            value = default;
            if (string.IsNullOrWhiteSpace(resourceName)) 
                return false;

            var p = resourceName.Split('/');
            try
            {
                if (p.Length == 6
                    && p[0] == "projects" && p[2] == "locations" && p[4] == "certificates")
                {
                    value = new GoogleCertificateName(p[1], p[3], p[5]);
                    return true;
                }
            }
            catch (ArgumentException) { }

            return false;
        }
    
    }
    
}
