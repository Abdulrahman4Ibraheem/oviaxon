
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal static class GoogleSecretVersionNameParser
    {

        public const int MaxAliasLength = 63;
        public const int MaxSegments = 8;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsValidResourceName(ReadOnlySpan<char> resourceName)
            => TryParseCore(resourceName, out _, out _, out _, out _, out _);

        public static bool IsValidAlias(ReadOnlySpan<char> value)
        {
            if (value.Length is < 1 or > MaxAliasLength)
                return false;

            // نستدعي فحص المحارف من كلاس الـ Validators (DRY)
            // بافتراض أنك جعلت SecretIdChars internal أو أضفت دالة مساعدة
            return GoogleResourceNameValidators.IsValidSecretId(value);
            // ملاحظة: IsValidSecretId تقبل حتى 255 حرفاً، لكننا قمنا بقصها إلى 63
            // فحصنا هنا. هذا مثالي لأنه يعيد استخدام منطق الفحص (SIMD) دون تكرار.
        }

        public static bool TryParse(string? resourceName, [NotNullWhen(true)] out GoogleSecretVersionName? value)
        {
            value = null;

            if (string.IsNullOrWhiteSpace(resourceName) || resourceName.Length > GoogleResourceNameValidators.MaxResourceNameLength)
                return false;

            var name = resourceName.AsSpan();

            if (!TryParseCore(
                name,
                out var project,
                out var hasLocation, 
                out var location,
                out var secret, 
                out var version))
            {
                return false;
            }
            

            // Zero double-validation allocation: internal constructor skips checks because TryParseCore already validated.
            value = hasLocation
                ? new GoogleSecretVersionName(true, name[project], name[secret], name[version], name[location])
                : new GoogleSecretVersionName(true, name[project], name[secret], name[version]);

            return true;
        }

        public static bool TryParse(ReadOnlySpan<char> resourceName, [NotNullWhen(true)] out GoogleSecretVersionName? value)
        {
            value = null;

            if (resourceName.IsEmpty || resourceName.Length > GoogleResourceNameValidators.MaxResourceNameLength)
                return false;

            if (!TryParseCore(
                resourceName,
                out var project,
                out var hasLocation,
                out var location,
                out var secret,
                out var version))
            {
                return false;
            }


            // Zero double-validation allocation: internal constructor skips checks because TryParseCore already validated.
            value = hasLocation
                ? new GoogleSecretVersionName(true, resourceName[project], resourceName[secret], resourceName[version], resourceName[location])
                : new GoogleSecretVersionName(true, resourceName[project], resourceName[secret], resourceName[version]);

            return true;
        }

        public static bool TryParse(
            ReadOnlySpan<char> resourceName,
            ReadOnlySpan<char> defaultProjectId,
            ReadOnlySpan<char> defaultLocationId,
            ReadOnlySpan<char> defaultVersionId,
            [NotNullWhen(true)] out GoogleSecretVersionName? secretVersionName)
        {

            secretVersionName = default;

            // 1. فحص سريع مبدئي للطول
            if (resourceName.IsEmpty || resourceName.Length > GoogleResourceNameValidators.MaxResourceNameLength)
                return false;

            // 2. المسار السريع (Fast Path): إذا كان مجرد SecretId بدون شرطات
            if (resourceName.IndexOf('/') < 0)
            {
                if (defaultProjectId.IsEmpty
                    || !GoogleResourceNameValidators.IsValidProjectId(defaultProjectId)
                    || !GoogleResourceNameValidators.IsValidSecretId(resourceName)
                    || !GoogleResourceNameValidators.IsValidSecretVersion(defaultVersionId))
                {
                    return false;
                }

                if (!defaultLocationId.IsEmpty && !GoogleResourceNameValidators.IsValidLocationId(defaultLocationId))
                    return false;

                secretVersionName = new GoogleSecretVersionName(true, defaultProjectId, resourceName, defaultVersionId, defaultLocationId);
                return true;
            }

            // 3. المسار العادي: استخدام TryParseCore لاستخراج النطاقات (Ranges)
            if (!TryParseCore(
                resourceName, 
                out var project,
                out var hasLocation, 
                out var location, 
                out var secret,
                out var version))
            {
                return false;
            }
                

            // 4. إنشاء الكائن فقط بعد نجاح كل الفحوصات (Zero Double-Validation)
            secretVersionName = hasLocation
                ? new GoogleSecretVersionName(true, resourceName[project], resourceName[secret], resourceName[version], resourceName[location])
                : new GoogleSecretVersionName(true, resourceName[project], resourceName[secret], resourceName[version]);

            return true;
        }

        public static bool TryParseParent(
            ReadOnlySpan<char> resourceName,
            out string projectId,
            out string? locationId)
        {
            projectId = string.Empty;
            locationId = null;

            if (resourceName.IsEmpty || resourceName.Length > GoogleResourceNameValidators.MaxResourceNameLength)
                return false;

            Span<Range> segments = stackalloc Range[MaxSegments];

            int count = Split(resourceName, segments);
            if (count == -1)
                return false; // تجنب الاستثناء

            // projects/{p}
            if (count == 2
                && Is(resourceName, segments[0], "projects")
                && GoogleResourceNameValidators.IsValidProjectId(resourceName[segments[1]]))
            {
                projectId = resourceName[segments[1]].ToString();
                return true;
            }

            // projects/{p}/locations/{l}
            if (count == 4
                && Is(resourceName, segments[0], "projects")
                && Is(resourceName, segments[2], "locations")
                && GoogleResourceNameValidators.IsValidProjectId(resourceName[segments[1]])
                && GoogleResourceNameValidators.IsValidLocationId(resourceName[segments[3]]))
            {
                projectId = resourceName[segments[1]].ToString();
                locationId = resourceName[segments[3]].ToString();
                return true;
            }

            return false;
        }


        private static bool TryParseCore(
            ReadOnlySpan<char> resourceName,
            out Range project,
            out bool hasLocation,
            out Range location,
            out Range secret,
            out Range version)
        {
            project = default; 
            hasLocation = false; 
            location = default;
            secret = default; 
            version = default;

            Span<Range> segments = stackalloc Range[MaxSegments];
            var count = Split(resourceName, segments);

            if (count == -1) 
                return false; // شرطات كثيرة جداً

            if (count == 6 && 
                Is(resourceName, segments[0], "projects") &&
                Is(resourceName, segments[2], "secrets") &&
                Is(resourceName, segments[4], "versions"))
            {
                project = segments[1];
                secret = segments[3];
                version = segments[5];

                // Using the central Validators class now!
                return GoogleResourceNameValidators.IsValidProjectId(resourceName[project])
                    && GoogleResourceNameValidators.IsValidSecretId(resourceName[secret])
                    && GoogleResourceNameValidators.IsValidSecretVersion(resourceName[version]);
            }

            if (count == 8 && 
                Is(resourceName, segments[0], "projects") && 
                Is(resourceName, segments[2], "locations") && 
                Is(resourceName, segments[4], "secrets") && 
                Is(resourceName, segments[6], "versions"))
            {
                project = segments[1];
                location = segments[3];
                secret = segments[5];
                version = segments[7];
                hasLocation = true;

                return GoogleResourceNameValidators.IsValidProjectId(resourceName[project])
                    && GoogleResourceNameValidators.IsValidLocationId(resourceName[location])
                    && GoogleResourceNameValidators.IsValidSecretId(resourceName[secret])
                    && GoogleResourceNameValidators.IsValidSecretVersion(resourceName[version]);
            }

            return false;
        }

        private static int Split(ReadOnlySpan<char> text, Span<Range> segments)
        {
            var count = 0;
            var start = 0;

            while (true)
            {
                if (count == segments.Length)
                    return -1;

                var index = text[start..].IndexOf('/');
                if (index < 0)
                {
                    segments[count++] = new Range(start, text.Length);
                    return count;
                }
                segments[count++] = new Range(start, start + index);
                start += index + 1;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool Is(ReadOnlySpan<char> text, Range segment, ReadOnlySpan<char> expected)
            => text[segment].SequenceEqual(expected);

    }

}

