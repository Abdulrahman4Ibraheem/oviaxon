

namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal readonly record struct GoogleSecretVersionName : ISecretsCloudResourceName
    {

        // بادئات ثابتة — تُستدعى في الـ hot path، لذا نستخدم ReadOnlySpan<char>
        // لتجنب أي تخصيص. الـ JIT يحوّلها إلى مرجع مباشر للسلسلة المُدمجة (interned).
        private static ReadOnlySpan<char> ProjectsPrefix => "projects/";
        private static ReadOnlySpan<char> LocationsPrefix => "/locations/";
        private static ReadOnlySpan<char> SecretsPrefix => "/secrets/";
        private static ReadOnlySpan<char> VersionsPrefix => "/versions/";

        public string ProjectId { get; }
        public string SecretId { get; }
        public string VersionId { get; }
        public string? LocationId { get; }


        public static CloudProvider Provider { get; } = CloudProvider.Google;

        public GoogleSecretVersionName(
            string projectId, 
            string secretId,
            string versionId,
            string? locationId = null)
        {

            ProjectId = CommonResourceNamesValidators.RequireNonBlank(projectId, nameof(projectId));
            SecretId = CommonResourceNamesValidators.RequireNonBlank(secretId, nameof(secretId));
            VersionId = CommonResourceNamesValidators.RequireNonBlank(versionId, nameof(versionId));
            LocationId = string.IsNullOrWhiteSpace(locationId) ? null : locationId.Trim();

            if (!GoogleResourceNameValidators.IsValidProjectId(ProjectId))
                throw new ArgumentException($"ProjectId '{ProjectId}' is invalid.", nameof(projectId));
            if (!GoogleResourceNameValidators.IsValidSecretId(SecretId))
                throw new ArgumentException($"SecretId '{SecretId}' is invalid.", nameof(secretId));
            if (!GoogleResourceNameValidators.IsValidSecretVersion(VersionId))
                throw new ArgumentException($"VersionId '{VersionId}' is invalid.", nameof(versionId));
            if (LocationId is not null && !GoogleResourceNameValidators.IsValidLocationId(LocationId))
                throw new ArgumentException($"LocationId '{LocationId}' is invalid.", nameof(locationId));

        }

        public GoogleSecretVersionName(
            ReadOnlySpan<char> projectId,
            ReadOnlySpan<char> secretId,
            ReadOnlySpan<char> versionId,
            ReadOnlySpan<char> locationId = default)
        {

            // نستخدم Trim() على الـ Span لضمان النظافة قبل التحويل
            var projectSpan = projectId.Trim();
            var secretSpan = secretId.Trim();
            var versionSpan = versionId.Trim();
            var locationSpan = locationId.Trim();

            if (projectSpan.IsEmpty)
                throw new ArgumentException("ProjectId cannot be empty.", nameof(projectId));
            if (secretSpan.IsEmpty)
                throw new ArgumentException("SecretId cannot be empty.", nameof(secretId));
            if (versionSpan.IsEmpty)
                throw new ArgumentException("VersionId cannot be empty.", nameof(versionId));

            // تحويل وتخصيص (مرة واحدة فقط)
            ProjectId = projectSpan.ToString();
            SecretId = secretSpan.ToString();
            VersionId = versionSpan.ToString();
            LocationId = locationSpan.IsEmpty ? null : locationSpan.ToString();

            if (!GoogleResourceNameValidators.IsValidProjectId(ProjectId))
                throw new ArgumentException($"ProjectId '{ProjectId}' is invalid.", nameof(projectId));
            if (!GoogleResourceNameValidators.IsValidSecretId(SecretId))
                throw new ArgumentException($"SecretId '{SecretId}' is invalid.", nameof(secretId));
            if (!GoogleResourceNameValidators.IsValidSecretVersion(VersionId))
                throw new ArgumentException($"VersionId '{VersionId}' is invalid.", nameof(versionId));
            if (LocationId is not null && !GoogleResourceNameValidators.IsValidLocationId(LocationId))
                throw new ArgumentException($"LocationId '{LocationId}' is invalid.", nameof(locationId));

        }


        internal GoogleSecretVersionName(
            bool skipValidation,
            ReadOnlySpan<char> validatedProject,
            ReadOnlySpan<char> validatedSecret,
            ReadOnlySpan<char> validatedVersion,
            ReadOnlySpan<char> validatedLocation = default)
        {
            // ملاحظة: لا يوجد أي فحص هنا. الـ Parser قد فحصها بالفعل.
            // تخصيص واحد فقط، بأقصى سرعة ممكنة.
            ProjectId = validatedProject.ToString();
            SecretId = validatedSecret.ToString();
            VersionId = validatedVersion.ToString();
            LocationId = validatedLocation.IsEmpty ? null : validatedLocation.ToString();
        }
        
        // ============================== Converting =========================================

        public string ToParentResourceName()
        {
            if (ProjectId is null)
                throw new InvalidOperationException("Cannot use an uninitialized (default) GoogleSecretName " +
                    "struct. Please use the constructor or TryParse.");
            
            if (LocationId is null)
                return string.Create(9 + ProjectId.Length, this, static (span, state) =>
                {
                    ProjectsPrefix.CopyTo(span);
                    state.ProjectId.AsSpan().CopyTo(span[9..]);
                });

            return string.Create(9 + ProjectId.Length + 11 + LocationId.Length, this, static (span, state) =>
            {
                ProjectsPrefix.CopyTo(span);
                state.ProjectId.AsSpan().CopyTo(span[9..]);
                LocationsPrefix.CopyTo(span[(9 + state.ProjectId.Length)..]);
                state.LocationId.AsSpan().CopyTo(span[(9 + state.ProjectId.Length + 11)..]);
            });
        }

        public string ToResourceName()
        {
            if (ProjectId is null || SecretId is null || VersionId is null)
                throw new InvalidOperationException(
                    "Cannot use an uninitialized (default) GoogleSecretVersionName struct.");

            // نستخدم TryFormatResourceName لكتابة النص في تخصيص واحد فقط!
            int length = LocationId is null
                ? 28 + ProjectId.Length + SecretId.Length + VersionId.Length
                : 39 + ProjectId.Length + LocationId.Length + SecretId.Length + VersionId.Length;

            return string.Create(length, this, static (span, state) =>
            {
                state.TryFormatResourceName(span, out _);
            });
        }

        public string ToSecretName()
        {
            if (ProjectId is null || SecretId is null)
                throw new InvalidOperationException("Cannot use an uninitialized GoogleSecretVersionName struct.");

            // حساب الطول: projects/ (9) + P + /locations/ (11) + L + /secrets/ (9) + S
            int length = LocationId is null
                ? 18 + ProjectId.Length + SecretId.Length
                : 29 + ProjectId.Length + LocationId.Length + SecretId.Length;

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
                state.SecretId.AsSpan().CopyTo(span[pos..]);
            });
        
        }

        public string ToFullyQualifiedName()
            => ToResourceName();

        public SecretVersionName ToOfficialSecretVersionName()
        {
            if (ProjectId is null || SecretId is null || VersionId is null)
                throw new InvalidOperationException("Cannot use an uninitialized (default) GoogleSecretName " +
                    "struct. Please use the constructor or TryParse.");
            
            if (LocationId is not null)
            {
                return SecretVersionName.FromProjectLocationSecretSecretVersion(
                    ProjectId, LocationId, SecretId, VersionId);
            }

            return SecretVersionName.FromProjectSecretSecretVersion(
                ProjectId, SecretId, VersionId);
        }

        public SecretName ToOfficialSecretName()
        {
            if (ProjectId is null || SecretId is null)
                throw new InvalidOperationException("Cannot use an uninitialized (default) GoogleSecretName " +
                    "struct. Please use the constructor or TryParse.");

            if (LocationId is not null)
            {
                return SecretName.FromProjectLocationSecret(
                    ProjectId, LocationId, SecretId);
            }

            return SecretName.FromProjectSecret(
                ProjectId, SecretId);
        }

        /// <summary>
        /// يحول الكلاس الرسمي إلى الكلاس المخصص (لأغراض العرض أو التوافق).
        /// </summary>
        public static GoogleSecretVersionName ToCustomSecretVersionName(SecretVersionName secretVersionName)
        {
            ArgumentNullException.ThrowIfNull(secretVersionName);

            return new GoogleSecretVersionName(
                secretVersionName.ProjectId,
                secretVersionName.SecretId,
                secretVersionName.SecretVersionId,
                secretVersionName.LocationId // سيكون null إذا كان النمط عالميًا
            );
        }

        public SecretReference ToSecretReference()
        {
            var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(LocationId))
            {
                parameters["LocationId"] = LocationId;
            }

            return new SecretReference(
                SecretReferenceSchemes.GoogleSecretManager,
                ToResourceName(),
                parameters);

        }

        public override string ToString()
            => ToResourceName();


        // ============================== Parsing =========================================

        public static GoogleSecretVersionName Parse(string resourceName)
        {
            if (GoogleSecretVersionNameParser.TryParse(resourceName, out var value)) // بدون HasValue
                return value.Value;

            throw new FormatException($"Invalid Google Secret version resource name: '{resourceName}'.");

        }

        public static GoogleSecretVersionName Parse(ReadOnlySpan<char> resourceName)
        {
            if (GoogleSecretVersionNameParser.TryParse(resourceName, out var value)) // بدون HasValue
                return value.Value;

            throw new FormatException($"Invalid Google Secret version resource name: '{resourceName.ToString()}'.");

        }
        
        
        // ===================== SecretReference إلى GoogleSecretVersionName
        public static GoogleSecretVersionName ParseFromSecretReference(SecretReference reference)
        {
            if (!string.Equals(reference.Scheme, SecretReferenceSchemes.GoogleSecretManager, StringComparison.OrdinalIgnoreCase))
                throw new SecretReferenceFormatException($"Expected scheme '{SecretReferenceSchemes.GoogleSecretManager}' but got '{reference.Scheme}'.");

            return GoogleSecretVersionNameParser.TryParse(reference.Resource, out var v) // بدون HasValue
                ? v.Value
                : throw new SecretReferenceFormatException(
                    $"Invalid Google Secret Manager resource name: '{reference.Resource}'.");

        }

        public static bool TryParseFromSecretReference(SecretReference reference,
            [NotNullWhen(true)] out GoogleSecretVersionName? value)
        {
            value = null;
            if (!string.Equals(reference.Scheme,
                SecretReferenceSchemes.GoogleSecretManager,
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (GoogleSecretVersionNameParser.TryParse(reference.Resource, out var v))
            {
                value = v.Value;
                return true;
            }
            return false;
        }

        

        /// <summary>
        /// يحاول كتابة اسم المورد الكامل في <paramref name="destination"/> دون أي تخصيص.
        /// </summary>
        /// <param name="destination">المخزن المؤقت الهدف.</param>
        /// <param name="written">عدد الأحرف المكتوبة فعلياً عند النجاح، أو 0 عند الفشل.</param>
        /// <returns><c>true</c> عند النجاح، <c>false</c> إذا كان المخزن أصغر من المطلوب.</returns>
        /// <remarks>
        /// <para><b>الأمان ضد الذاكرة:</b> كل الكتابات تمر عبر <see cref="Span{T}"/> الذي يضمن
        /// bounds checking. لا يوجد أي <c>unsafe</c> أو <c>fixed</c> أو pointers. الفحص المسبق
        /// للطول يضمن عدم حدوث كتابة جزئية.</para>
        /// <para><b>الأمان ضد الـ threads:</b> النوع <c>readonly record struct</c> بكل خصائصه
        /// <c>get</c>-only والسلاسل immutable. لا توجد حالة قابلة للتغيير، لذلك الدالة آمنة
        /// تماماً للاستدعاء المتزامن من أي عدد من الـ threads دون أي مزامنة.</para>
        /// <para><b>الأداء:</b> صفر allocations. الوقت المتوقع ~10–20 ns على CPU حديث
        /// (معظمه في <c>Buffer.Memmove</c> الذي يعتمد SIMD).</para>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryFormatResourceName(Span<char> destination, out int written)
        {
            
            if (ProjectId is null || SecretId is null || VersionId is null)
            {
                written = 0;
                return false;
            }

            written = 0;

            // تخزين الأطوال في locals — يمنع إعادة قراءة الخصائص (حتى لو كان JIT
            // يعمل CSE، فإن التصريح الصريح يوضح النية ويضمن عدم التكرار).
            int projectLength = ProjectId.Length;
            int secretLength = SecretId.Length;
            int versionLength = VersionId.Length;
            string? locationId = LocationId;

            // الطول الدقيق:
            //   بدون location: "projects/" (9) + P + "/secrets/" (9) + S + "/versions/" (10) + V = 28 + P + S + V
            //   مع location:    "projects/" (9) + P + "/locations/" (11) + L + "/secrets/" (9) + S + "/versions/" (10) + V = 39 + P + L + S + V
            int required = locationId is null
                ? 28 + projectLength + secretLength + versionLength
                : 39 + projectLength + locationId.Length + secretLength + versionLength;

            // فحص واحد بطريقة BCL: (uint) cast يجعل الفحص comparison واحداً غير موقّع
            // بدلاً من فحصين (سلبي + طول). إذا كان required سالباً نظرياً (overflow)，
            // فإن الـ uint سيكشفه.
            if ((uint)destination.Length < (uint)required)
            {
                return false;
            }

            int pos = 0;

            ProjectsPrefix.CopyTo(destination[pos..]);
            pos += 9;

            ProjectId.AsSpan().CopyTo(destination[pos..]);
            pos += projectLength;

            if (locationId is not null)
            {
                LocationsPrefix.CopyTo(destination[pos..]);
                pos += 11;

                locationId.AsSpan().CopyTo(destination[pos..]);
                pos += locationId.Length;
            }

            SecretsPrefix.CopyTo(destination[pos..]);
            pos += 9;

            SecretId.AsSpan().CopyTo(destination[pos..]);
            pos += secretLength;

            VersionsPrefix.CopyTo(destination[pos..]);
            pos += 10;

            VersionId.AsSpan().CopyTo(destination[pos..]);
            pos += versionLength;

            written = pos;
            return true;

        }

    }

}

