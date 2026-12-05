using Google.Api.Gax;
using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    // 2. ثانياً: البارسر المثالي الخارق
    /// <summary>
    /// Provides parsing functionality for Google Secret Manager resource names.
    /// </summary>
    internal static class GoogleSecretNameParser
    {

        public const int MaxSegments = 6;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsValidResourceName(ReadOnlySpan<char> resourceName)
            => TryParseCore(resourceName, out _, out _, out _, out _);

        public static bool TryParse(string? resourceName, [NotNullWhen(true)] out GoogleSecretName? value)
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
                out var secret))
            {
                return false;
            }


            // Zero double-validation allocation: internal constructor skips checks because TryParseCore already validated.
            value = hasLocation
                ? new GoogleSecretName(true, name[project], name[secret], name[location])
                : new GoogleSecretName(true, name[project], name[secret]);

            return true;
        }

        public static bool TryParse(ReadOnlySpan<char> resourceName, [NotNullWhen(true)] out GoogleSecretName? value)
        {
            value = null;

            if (resourceName.IsEmpty || resourceName.Length > GoogleResourceNameValidators.MaxResourceNameLength)
                return false;

            if (!TryParseCore(
                resourceName,
                out var project,
                out var hasLocation,
                out var location,
                out var secret))
            {
                return false;
            }


            // Zero double-validation allocation: internal constructor skips checks because TryParseCore already validated.
            value = hasLocation
                ? new GoogleSecretName(true, resourceName[project], resourceName[secret], resourceName[location])
                : new GoogleSecretName(true, resourceName[project], resourceName[secret]);

            return true;
        }

        
        public static bool TryParse(
            ReadOnlySpan<char> resourceName,
            ReadOnlySpan<char> defaultProjectId,
            ReadOnlySpan<char> defaultLocationId,
            [NotNullWhen(true)] out GoogleSecretName? secretName)
        {
            secretName = default;

            // 1. فحص سريع مبدئي للطول
            if (resourceName.IsEmpty || resourceName.Length > GoogleResourceNameValidators.MaxResourceNameLength)
                return false;

            // 2. المسار السريع (Fast Path): إذا كان مجرد SecretId بدون شرطات
            if (resourceName.IndexOf('/') < 0)
            {
                if (defaultProjectId.IsEmpty
                    || !GoogleResourceNameValidators.IsValidProjectId(defaultProjectId)
                    || !GoogleResourceNameValidators.IsValidSecretId(resourceName))
                {
                    return false;
                }
                if (!defaultLocationId.IsEmpty && !GoogleResourceNameValidators.IsValidLocationId(defaultLocationId))
                    return false;

                secretName = new GoogleSecretName(true, defaultProjectId, resourceName, defaultLocationId);
                return true;
            }

            // 3. المسار العادي: استخدام TryParseCore لاستخراج النطاقات (Ranges)
            if (!TryParseCore(
                resourceName, 
                out var project, 
                out var hasLocation, 
                out var location,
                out var secret))
            {
                return false;
            }

            // 4. إنشاء الكائن فقط بعد نجاح كل الفحوصات (Zero Double-Validation)
            secretName = hasLocation
                ? new GoogleSecretName(true, resourceName[project], resourceName[secret], resourceName[location])
                : new GoogleSecretName(true, resourceName[project], resourceName[secret], default);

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
            out Range secret)
        {
            project = default;
            hasLocation = false; 
            location = default;
            secret = default;

            Span<Range> segments = stackalloc Range[MaxSegments];
            int count = Split(resourceName, segments);

            if (count == -1) 
                return false; // شرطات كثيرة جداً

            // projects/{p}/secrets/{s}
            if (count == 4
                && Is(resourceName, segments[0], "projects")
                && Is(resourceName, segments[2], "secrets"))
            {
                project = segments[1];
                secret = segments[3];

                return GoogleResourceNameValidators.IsValidProjectId(resourceName[project])
                    && GoogleResourceNameValidators.IsValidSecretId(resourceName[secret]);
            }

            // projects/{p}/locations/{l}/secrets/{s}
            if (count == 6
                && Is(resourceName, segments[0], "projects")
                && Is(resourceName, segments[2], "locations")
                && Is(resourceName, segments[4], "secrets"))
            {
                project = segments[1];
                location = segments[3];
                secret = segments[5];
                hasLocation = true;

                return GoogleResourceNameValidators.IsValidProjectId(resourceName[project])
                    && GoogleResourceNameValidators.IsValidLocationId(resourceName[location])
                    && GoogleResourceNameValidators.IsValidSecretId(resourceName[secret]);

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
