
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal readonly record struct GoogleDnsAuthorizationName : ICertificatesCloudResourceName
    {
        public string ProjectId { get; }
        public string LocationId { get; }
        public string DnsAuthorizationId { get; }
        public CloudProvider Provider => CloudProvider.Google;

        public GoogleDnsAuthorizationName(string projectId, string locationId, string dnsAuthorizationId)
        {
            ProjectId = CommonResourceNamesValidators.RequireNonBlank(projectId, nameof(projectId));
            LocationId = CommonResourceNamesValidators.RequireNonBlank(locationId, nameof(locationId));
            DnsAuthorizationId = CommonResourceNamesValidators.RequireNonBlank(dnsAuthorizationId, nameof(dnsAuthorizationId));
        }

        public string ToParentResourceName()
            => $"projects/{ProjectId}/locations/{LocationId}";

        public string ToResourceName()
            => $"projects/{ProjectId}/locations/{LocationId}/dnsAuthorizations/{DnsAuthorizationId}";
        public string ToFullyQualifiedName()
            => ToResourceName();

        public static GoogleDnsAuthorizationName Parse(string resourceName)
        {
            if (!TryParse(resourceName, out var value))
                throw new FormatException($"Invalid Google Certificate resource name: '{resourceName}'.");
            return value;
        }

        public static bool TryParse(string? resourceName, out GoogleDnsAuthorizationName value)
        {
            value = default;
            if (string.IsNullOrWhiteSpace(resourceName))
                return false;
            var p = resourceName.Split('/');
            if (p.Length == 6 &&
                p[0] == "projects" && p[2] == "locations" && p[4] == "dnsAuthorizations")
            {
                value = new GoogleDnsAuthorizationName(p[1], p[3], p[5]);
                return true;
            }
            return false;
        }

    }

}

