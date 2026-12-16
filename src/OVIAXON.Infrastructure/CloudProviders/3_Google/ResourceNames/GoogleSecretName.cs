
namespace OVIAXON.Infrastructure.Cloud.Google
{

    // ───---- Secret Manager ──────────────────────────────────────────────────────────────

    internal readonly record struct GoogleSecretName : ISecretsCloudResourceName
    {

        private static ReadOnlySpan<char> ProjectsPrefix => "projects/";
        private static ReadOnlySpan<char> LocationsPrefix => "/locations/";
        private static ReadOnlySpan<char> SecretsPrefix => "/secrets/";
        private static ReadOnlySpan<char> VersionsPrefix => "/versions/";
        private static ReadOnlySpan<char> LatestVersionSuffix => "/versions/latest";

        public string ProjectId { get; }
        public string SecretId { get; }
        public string? LocationId { get; }


        /// <summary>
        /// Type of Cloud Providers 'Google GCP' or 'Amazon AWS' or 'Azure'
        /// </summary>
        public static CloudProvider Provider { get; } = CloudProvider.Google;

        public GoogleSecretName(
            string projectId,
            string secretId,
            string? locationId = null)
        {

            ProjectId = CommonResourceNamesValidators.RequireNonBlank(projectId, nameof(projectId));
            SecretId = CommonResourceNamesValidators.RequireNonBlank(secretId, nameof(secretId));
            LocationId = string.IsNullOrWhiteSpace(locationId) ? null : locationId.Trim();

            if (!GoogleResourceNameValidators.IsValidProjectId(ProjectId))
                throw new ArgumentException($"ProjectId '{ProjectId}' is invalid.", nameof(projectId));
            if (!GoogleResourceNameValidators.IsValidSecretId(SecretId))
                throw new ArgumentException($"SecretId '{SecretId}' is invalid.", nameof(secretId));
            if (LocationId is not null && !GoogleResourceNameValidators.IsValidLocationId(LocationId))
                throw new ArgumentException($"LocationId '{LocationId}' is invalid.", nameof(locationId));

        }

        public GoogleSecretName(
            ReadOnlySpan<char> projectId,
            ReadOnlySpan<char> secretId,
            ReadOnlySpan<char> locationId = default)
        {

            // نستخدم Trim() على الـ Span لضمان النظافة قبل التحويل
            var projectSpan = projectId.Trim();
            var secretSpan = secretId.Trim();
            var locationSpan = locationId.Trim();

            if (projectSpan.IsEmpty)
                throw new ArgumentException("ProjectId cannot be empty.", nameof(projectId));
            if (secretSpan.IsEmpty)
                throw new ArgumentException("SecretId cannot be empty.", nameof(secretId));

            // تحويل وتخصيص (مرة واحدة فقط)
            ProjectId = projectSpan.ToString();
            SecretId = secretSpan.ToString();
            LocationId = locationSpan.IsEmpty ? null : locationSpan.ToString();

            if (!GoogleResourceNameValidators.IsValidProjectId(ProjectId))
                throw new ArgumentException($"ProjectId '{ProjectId}' is invalid.", nameof(projectId));
            if (!GoogleResourceNameValidators.IsValidSecretId(SecretId))
                throw new ArgumentException($"SecretId '{SecretId}' is invalid.", nameof(secretId));
            if (LocationId is not null && !GoogleResourceNameValidators.IsValidLocationId(LocationId))
                throw new ArgumentException($"LocationId '{LocationId}' is invalid.", nameof(locationId));

        }

        internal GoogleSecretName(
            bool skipValidation,
            ReadOnlySpan<char> validatedProject,
            ReadOnlySpan<char> validatedSecret,
            ReadOnlySpan<char> validatedLocation = default)
        {
            // ملاحظة: لا يوجد أي فحص هنا. الـ Parser قد فحصها بالفعل.
            // تخصيص واحد فقط، بأقصى سرعة ممكنة.
            ProjectId = validatedProject.ToString();
            SecretId = validatedSecret.ToString();
            LocationId = validatedLocation.IsEmpty ? null : validatedLocation.ToString();
        }


        // ============================== Converting =========================================
        public string ToParentResourceName()
        {
           
            if (ProjectId is null)
                throw new InvalidOperationException(
                    "Cannot use an uninitialized (default) GoogleSecretName struct");

            if (LocationId is null)
                return string.Create(9 + ProjectId.Length, this, static (span, state) =>
                {
                    ProjectsPrefix.CopyTo(span);
                    state.ProjectId.AsSpan().CopyTo(span[9..]);
                });

            return string.Create(20 + ProjectId.Length + LocationId.Length, this, static (span, state) =>
            {
                ProjectsPrefix.CopyTo(span);
                state.ProjectId.AsSpan().CopyTo(span[9..]);
                int pos = 9 + state.ProjectId.Length;
                LocationsPrefix.CopyTo(span[pos..]);
                state.LocationId.AsSpan().CopyTo(span[(pos + 11)..]);
            });
        }

        public string ToResourceName()
        {
            if (ProjectId is null || SecretId is null)
                throw new InvalidOperationException(
                    "Cannot use an uninitialized (default) GoogleSecretName struct.");

            int length = LocationId is null
                ? 18 + ProjectId.Length + SecretId.Length
                : 29 + ProjectId.Length + LocationId.Length + SecretId.Length;

            return string.Create(length, this, static (span, state) =>
            {
                state.TryFormatResourceName(span, out _);
            });
        }

        public string ToSecretVersionName(ReadOnlySpan<char> versionId)
        {
            if (!GoogleResourceNameValidators.IsValidSecretVersion(versionId))
                throw new ArgumentException("versionId is invalid.", nameof(versionId));

            if (ProjectId is null || SecretId is null)
                throw new InvalidOperationException(
                    "Cannot use an uninitialized (default) GoogleSecretName struct.");

            string version = versionId.ToString();

            int length = LocationId is null
                ? 28 + ProjectId.Length + SecretId.Length + version.Length
                : 39 + ProjectId.Length + LocationId.Length + SecretId.Length + version.Length;

            return string.Create(length, (this, version), static (span, state) =>
            {
                var (name, v) = state;

                ProjectsPrefix.CopyTo(span);
                name.ProjectId.AsSpan().CopyTo(span[9..]);
                int pos = 9 + name.ProjectId.Length;

                if (name.LocationId is not null)
                {
                    LocationsPrefix.CopyTo(span[pos..]); pos += 11;
                    name.LocationId.AsSpan().CopyTo(span[pos..]); pos += name.LocationId.Length;
                }

                SecretsPrefix.CopyTo(span[pos..]); pos += 9;
                name.SecretId.AsSpan().CopyTo(span[pos..]); pos += name.SecretId.Length;

                VersionsPrefix.CopyTo(span[pos..]); pos += 10;
                v.AsSpan().CopyTo(span[pos..]);
            });
        }

        public string ToLatestSecretVersionName()
        {
            if (ProjectId is null || SecretId is null)
                throw new InvalidOperationException(
                    "Cannot use an uninitialized (default) GoogleSecretName struct.");

            int length = LocationId is null
                ? 34 + ProjectId.Length + SecretId.Length
                : 45 + ProjectId.Length + LocationId.Length + SecretId.Length;

            return string.Create(length, this, static (span, state) =>
            {
                ProjectsPrefix.CopyTo(span);
                state.ProjectId.AsSpan().CopyTo(span[9..]);
                int pos = 9 + state.ProjectId.Length;

                if (state.LocationId is not null)
                {
                    LocationsPrefix.CopyTo(span[pos..]); pos += 11;
                    state.LocationId.AsSpan().CopyTo(span[pos..]); pos += state.LocationId.Length;
                }

                SecretsPrefix.CopyTo(span[pos..]); pos += 9;
                state.SecretId.AsSpan().CopyTo(span[pos..]); pos += state.SecretId.Length;

                LatestVersionSuffix.CopyTo(span[pos..]);
            });
        }

        public string ToFullyQualifiedName()
            => ToResourceName();

        /// <summary>
        /// يحوّل الكلاس المخصص إلى الكلاس الرسمي (Google.Cloud.SecretManager.V1.SecretName).
        /// </summary>
        public SecretName ToOfficialSecretName()
        {
            if (ProjectId is null || SecretId is null)
                throw new InvalidOperationException(
                    "Cannot use an uninitialized (default) GoogleSecretName struct. " +
                    "Please use the constructor or TryParse.");

            if (LocationId is not null)
                return SecretName.FromProjectLocationSecret(ProjectId, LocationId, SecretId);

            return SecretName.FromProjectSecret(ProjectId, SecretId);
        }

        /// <summary>
        /// يبني كائن SecretVersionName الرسمي بادئة من هذا الـ Secret.
        /// </summary>
        public SecretVersionName ToOfficialSecretVersionName(ReadOnlySpan<char> versionId)
        {
            if (!GoogleResourceNameValidators.IsValidSecretVersion(versionId))
                throw new ArgumentException("versionId is invalid.", nameof(versionId));

            if (ProjectId is null || SecretId is null)
                throw new InvalidOperationException(
                    "Cannot use an uninitialized (default) GoogleSecretName struct.");

            var version = versionId.ToString();

            if (LocationId is not null)
                return SecretVersionName.FromProjectLocationSecretSecretVersion(
                    ProjectId, LocationId, SecretId, version);

            return SecretVersionName.FromProjectSecretSecretVersion(
                ProjectId, SecretId, version);
        }

        /// <summary>
        /// يحوّل الكلاس الرسمي إلى الكلاس المخصص (لأغراض العرض أو التوافق).
        /// </summary>
        public static GoogleSecretName ToCustomSecretName(SecretName secretName)
        {
            ArgumentNullException.ThrowIfNull(secretName);

            return new GoogleSecretName(
                secretName.ProjectId,
                secretName.SecretId,
                secretName.LocationId);
        }

        public SecretReference ToSecretReference()
        {
            var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(LocationId))
                parameters["LocationId"] = LocationId;

            return new SecretReference(
                SecretReferenceSchemes.GoogleSecretManager,
                ToResourceName(),
                parameters);
        }

        public override string ToString()
            => ToResourceName();


        // ============================== Parsing =========================================

        public static GoogleSecretName Parse(string resourceName)
        {
            if (GoogleSecretNameParser.TryParse(resourceName, out var value))
                return value.Value;

            throw new FormatException($"Invalid Google Secret resource name: '{resourceName}'.");
        }


        public static GoogleSecretName Parse(ReadOnlySpan<char> resourceName)
        {
            if (GoogleSecretNameParser.TryParse(resourceName, out var value))
                return value.Value;

            throw new FormatException($"Invalid Google Secret resource name: '{resourceName.ToString()}'.");
        }


        public static GoogleSecretName ParseFromSecretReference(SecretReference reference)
        {
            if (!string.Equals(
                    reference.Scheme,
                    SecretReferenceSchemes.GoogleSecretManager,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new SecretReferenceFormatException(
                    $"Expected scheme '{SecretReferenceSchemes.GoogleSecretManager}' but got '{reference.Scheme}'.");
            }

            return GoogleSecretNameParser.TryParse(reference.Resource, out var v)
                ? v.Value
                : throw new SecretReferenceFormatException(
                    $"Invalid Google Secret Manager resource name: '{reference.Resource}'.");
        }


        public static bool TryParseFromSecretReference(
            SecretReference reference,
            [NotNullWhen(true)] out GoogleSecretName? value)
        {
            value = null;

            if (!string.Equals(
                    reference.Scheme,
                    SecretReferenceSchemes.GoogleSecretManager,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (GoogleSecretNameParser.TryParse(reference.Resource, out var v))
            {
                value = v.Value;
                return true;
            }

            return false;
        }

        
        /// <summary>
        /// يكتب اسم المورد الكامل في <paramref name="destination"/> دون أي تخصيص.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryFormatResourceName(Span<char> destination, out int written)
        {
            
            if (ProjectId is null || SecretId is null)
            {
                written = 0;
                return false;
            }

            written = 0;

            int projectLength = ProjectId.Length;
            int secretLength = SecretId.Length;
            string? locationId = LocationId;

            // projects/ (9) + P + /secrets/ (9) + S = 18 + P + S
            // مع location: + /locations/ (11) + L = 29 + P + L + S
            int required = locationId is null
                ? 18 + projectLength + secretLength
                : 29 + projectLength + locationId.Length + secretLength;

            if ((uint)destination.Length < (uint)required)
                return false;

            int pos = 0;

            ProjectsPrefix.CopyTo(destination[pos..]); pos += 9;
            ProjectId.AsSpan().CopyTo(destination[pos..]); pos += projectLength;

            if (locationId is not null)
            {
                LocationsPrefix.CopyTo(destination[pos..]); pos += 11;
                locationId.AsSpan().CopyTo(destination[pos..]); pos += locationId.Length;
            }

            SecretsPrefix.CopyTo(destination[pos..]); pos += 9;
            SecretId.AsSpan().CopyTo(destination[pos..]); pos += secretLength;

            written = pos;
            return true;

        }

    }

}


