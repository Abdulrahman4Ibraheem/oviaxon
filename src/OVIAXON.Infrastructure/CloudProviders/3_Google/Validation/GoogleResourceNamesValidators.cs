using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Google
{


    internal static class GoogleResourceNameValidators
    {

        public const int MaxResourceNameLength = 512;

        // ─────────────────────────────────────────────────────────────
        // 1. القوائم البيضاء (SearchValues) - محسّنة بـ SIMD
        // ─────────────────────────────────────────────────────────────

        private static readonly SearchValues<char> SecretIdChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_");

        // للـ Segment: حروف كبيرة وصغيرة، أرقام، نقطة، شرطة، شرطة سفلية، تيلدا.
        private static readonly SearchValues<char> SegmentChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789._~-");

        // ─────────────────────────────────────────────────────────────
        // 1. القوائم البيضاء (SearchValues) - Hardware SIMD
        // ─────────────────────────────────────────────────────────────

        // للـ Project و Firestore: حروف صغيرة، أرقام، وشرطة فقط.
        private static readonly SearchValues<char> LowerAlnumDash = SearchValues.Create(
            "abcdefghijklmnopqrstuvwxyz0123456789-");

        private static readonly SearchValues<char> HexChars = SearchValues.Create(
            "0123456789abcdefABCDEF");

        // ─────────────────────────────────────────────────────────────
        // 2. دوال التحقق الخارقة (Zero-Allocation & SIMD)
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Project ID: 6-30 chars. Starts with lowercase. Ends with lowercase/digit.
        /// </summary>

        public static bool IsValidProjectId(ReadOnlySpan<char> value)
        {
            if (value.IsEmpty || value.Length > 30)
                return false;

            // Project number: all digits.
            if (value.IndexOfAnyExceptInRange('0', '9') < 0)
                return true;

            // 2. Project ID: 6-30 chars, starts with lowercase letter.
            if (value.Length < 6 || !char.IsAsciiLetterLower(value[0]))
                return false;

            var last = value[^1];
            if (!char.IsAsciiLetterLower(last) && !char.IsAsciiDigit(last))
                return false;

            return value[1..^1].IndexOfAnyExcept(LowerAlnumDash) < 0;

        }

        /// <summary>
        /// Location ID: 2-63 chars. Starts with lowercase. Ends with lowercase/digit.
        /// (تم إصلاح الخطأ: الحد الأقصى 63 وليس 64)
        /// </summary>
        public static bool IsValidLocationId(ReadOnlySpan<char> value)
        {
            if (value.Length is < 2 or > 63) 
                return false;

            if (!char.IsAsciiLetterLower(value[0])) 
                return false;
            var last = value[^1];
            if (!char.IsAsciiLetterLower(last) && !char.IsAsciiDigit(last))
                return false;

            return value[1..^1].IndexOfAnyExcept(LowerAlnumDash) < 0;
        }
        
        /// <summary>
        /// Secret ID: 1-255 chars. Letters, digits, hyphen, underscore.
        /// </summary>
        public static bool IsValidSecretId(ReadOnlySpan<char> value)
        {
            return value.Length is >= 1 and <= 255 && value.IndexOfAnyExcept(SecretIdChars) < 0;
        }

        /// <summary>Secret version number: 1-18 ASCII digits, no leading zero. "latest" is NOT accepted.</summary>
        public static bool IsValidSecretVersionNumber(ReadOnlySpan<char> value) =>
            value.Length is >= 1 and <= 18
            && value[0] != '0'
            && value.IndexOfAnyExceptInRange('0', '9') < 0;

        /// <summary>True only for the exact lowercase alias "latest" (ordinal, case-sensitive).</summary>
        public static bool IsLatestAlias(ReadOnlySpan<char> value) =>
            value.SequenceEqual(GoogleSecretVersionAliases.Latest);

        /// <summary>Version number OR the "latest" alias.</summary>
        public static bool IsValidSecretVersion(ReadOnlySpan<char> value) =>
            IsLatestAlias(value) || IsValidSecretVersionNumber(value);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        internal static bool IsValidSecretVersionOrLatest(ReadOnlySpan<char> value) =>
            IsLatestAlias(value) || IsValidSecretVersion(value);

        /// <summary>
        /// Segment: 1-255 chars. Letters, digits, dot, underscore, tilde, hyphen.
        /// </summary>
        public static bool IsValidSegment(ReadOnlySpan<char> value)
        {
            return value.Length is >= 1 and <= 255 && value.IndexOfAnyExcept(SegmentChars) < 0;
        }

        public static bool IsValidKeyId(ReadOnlySpan<char> value) 
            => IsValidSecretId(value); // نفس القواعد
        
        public static bool IsValidCertificateId(ReadOnlySpan<char> value)
            => IsValidSecretId(value);
        
        public static bool IsValidCryptoKeyVersionId(ReadOnlySpan<char> value) 
            => IsValidSecretVersion(value);

        /// <summary>
        /// Firestore Database ID: 4-63 chars (or "(default)"). 
        /// Must start with lowercase, not be a GUID, and end with lowercase/digit.
        /// </summary>
        public static bool IsValidFirestoreDatabaseId(ReadOnlySpan<char> value)
        {
            // فحص الحالة الخاصة "(default)" بدقة وسرعة
            if (value.SequenceEqual("(default)"))
                return true;

            // الحد الأدنى 4 والأقصى 63
            if (value.Length is < 4 or > 63)
                return false;

            if (!char.IsAsciiLetterLower(value[0]))
                return false;
            var last = value[^1];
            if (!char.IsAsciiLetterLower(last) && !char.IsAsciiDigit(last))
                return false;

            // التأكد من عدم وجود محارف غير مسموحة
            if (value[1..^1].IndexOfAnyExcept(LowerAlnumDash) >= 0)
                return false;

            // رفض ما يشبه الـ UUID
            return !IsLooksUuidLike(value);

        }

        /// <summary>
        /// Datastore Database ID: Segment and Length &lt;= 100.
        /// </summary>
        public static bool IsValidDatastoreDatabaseId(ReadOnlySpan<char> value) =>
            value.Length <= 100 && IsValidSegment(value);

        /// <summary>
        /// Service Account Resource ID: 
        /// [a-z0-9][a-z0-9-]{4,28}[a-z0-9]@(?:[a-z0-9-]+\.)*gserviceaccount\.com (IgnoreCase)
        /// </summary>
        public static bool IsValidServiceAccountResourceId(ReadOnlySpan<char> value)
        {
            int atIndex = value.IndexOf('@');

            // Local part must be 6 to 30 chars
            if (atIndex < 6 || atIndex > 30) 
                return false;

            var localPart = value[..atIndex];
            var domainPart = value[(atIndex + 1)..];

            // 1. فحص الجزء المحلي (Local Part)
            if (!char.IsAsciiLetterOrDigit(localPart[0]))
                return false;
            if (!char.IsAsciiLetterOrDigit(localPart[^1]))
                return false;
            if (localPart[1..^1].IndexOfAnyExcept(LowerAlnumDash) >= 0)
                return false;

            // 2. فحص النطاق (Domain Part)
            ReadOnlySpan<char> suffix = "gserviceaccount.com";

            if (domainPart.Length < suffix.Length || !domainPart.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                return false;

            // إذا كان النطاق أطول من "gserviceaccount.com"، يجب أن يسبقه نقطة (subdomain)
            if (domainPart.Length > suffix.Length)
            {
                int dotIndex = domainPart.Length - suffix.Length - 1;
                if (domainPart[dotIndex] != '.') 
                    return false;

                var subdomainPart = domainPart[..dotIndex];
                if (subdomainPart.IsEmpty)
                    return false;

                // التحقق من أن الـ subdomain يتكون من مقاطع صحيحة [a-z0-9-]+ مفصولة بنقاط
                int segmentStart = 0;
                for (int i = 0; i <= subdomainPart.Length; i++)
                {
                    if (i == subdomainPart.Length || subdomainPart[i] == '.')
                    {
                        var segment = subdomainPart[segmentStart..i];
                        if (segment.IsEmpty || !char.IsAsciiLetterOrDigit(segment[0]) || !char.IsAsciiLetterOrDigit(segment[^1]))
                            return false;

                        if (segment.IndexOfAnyExcept(LowerAlnumDash) >= 0)
                            return false;

                        segmentStart = i + 1;
                    }
                }

            }

            return true;
        }

        private static bool IsLooksUuidLike(ReadOnlySpan<char> value)
        {
            if (value.Length != 36) 
                return false;
            if (value[8] != '-' || value[13] != '-' || value[18] != '-' || value[23] != '-') 
                return false;

            return value[..8].IndexOfAnyExcept(HexChars) < 0
                && value[9..13].IndexOfAnyExcept(HexChars) < 0
                && value[14..18].IndexOfAnyExcept(HexChars) < 0
                && value[19..23].IndexOfAnyExcept(HexChars) < 0
                && value[24..].IndexOfAnyExcept(HexChars) < 0;
        }


    }


}
