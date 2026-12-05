
namespace OVIAXON.Infrastructure.Cloud.Google
{
    // ─── IAM Service Account ────────────────────────────────────────────────────────────

    internal readonly record struct GoogleServiceAccountName
    {
        public string ProjectId { get; }
        public string Email { get; }

        public static CloudProvider Provider { get; } = CloudProvider.Google;

        public GoogleServiceAccountName(string projectId, string email)
        {
            ProjectId = CommonResourceNamesValidators.RequireNonBlank(projectId, nameof(projectId));
            GoogleValidationHelpers.IsServiceAccountEmail(email);
            Email = email;
        }

        /// <summary>Uses the wildcard project ("-") as required by IAM Credentials API.</summary>
        public static GoogleServiceAccountName ForCredentialsApi(string email)
            => new("-", email);

        public string ToParentResourceName()
            => $"projects/{ProjectId}";

        public string ToResourceName()
            => $"projects/{ProjectId}/serviceAccounts/{Email}";

        public string ToFullyQualifiedName()
            => ToResourceName();

        public static GoogleServiceAccountName Parse(string resourceName)
        {
            if (!TryParse(resourceName, out var value))
                throw new FormatException($"Invalid Google Certificate resource name: '{resourceName}'.");
            return value;
        }

        public static bool TryParse(string? resourceName, out GoogleServiceAccountName value)
        {
            value = default;
            if (string.IsNullOrWhiteSpace(resourceName))
                return false;
            var p = resourceName.Split('/');
            if (p.Length == 4 &&
                p[0] == "projects" && p[2] == "serviceAccounts")
            {
                value = new GoogleServiceAccountName(p[1], p[3]);
                return true;
            }
            return false;
        }

    }

}



