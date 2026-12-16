
namespace OVIAXON.Infrastructure.Cloud.Amazon
{

    /// <summary>
    /// Validates AWS identifiers used in resource names.
    /// Every regex is compiled at build time via [GeneratedRegex].
    /// </summary>
    
    internal static class AwsResourceNameValidators
    {
        private const int MaxArnLength = 2048;

        // ─────────────────────────────────────────────────────────────
        // 1. القوائم البيضاء (SearchValues) - Hardware SIMD
        // ─────────────────────────────────────────────────────────────
        private static readonly SearchValues<char> SecretNameChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789/_+=.@-");

        private static readonly SearchValues<char> VersionStageChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_/+=.@-");

        private static readonly SearchValues<char> ArnResourceChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_/:+=.@-");

        private static readonly SearchValues<char> KmsAliasChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_-/");

        // ─────────────────────────────────────────────────────────────
        // 2. Core Validators (Zero-Allocation & SIMD)
        // ─────────────────────────────────────────────────────────────

        public static bool IsValidRegion(ReadOnlySpan<char> value)
        {
            // \A[a-z]{2}(-gov|-iso|-iso-b|-iso-e|-iso-f)?-[a-z]+-\d\z
            // مثال: us-east-1, us-gov-west-1
            if (value.Length < 6 || value.Length > 20) 
                return false;
            if (!char.IsAsciiLetterLower(value[0]) || !char.IsAsciiLetterLower(value[1]))
                return false;

            int dashIndex = value[2..].IndexOf('-');
            if (dashIndex < 0) return false;

            // التحقق من الجزء الأوسط (gov, iso, إلخ)
            int regionStart = 3;
            if (dashIndex > 0)
            {
                var partition = value[3..(3 + dashIndex)];
                if (!partition.SequenceEqual("gov") && !partition.SequenceEqual("iso") &&
                    !partition.SequenceEqual("iso-b") && !partition.SequenceEqual("iso-e") && !partition.SequenceEqual("iso-f"))
                    return false;
                regionStart += dashIndex + 1;
            }

            var rest = value[regionStart..];
            int lastDash = rest.LastIndexOf('-');
            if (lastDash <= 0) return false;

            // التأكد من أن الجزء الأخير رقم واحد فقط
            var az = rest[(lastDash + 1)..];
            return az.Length == 1 && az[0] >= '0' && az[0] <= '9';
        }

        public static bool IsValidAccountId(ReadOnlySpan<char> value) =>
            value.Length == 12 && value.IndexOfAnyExceptInRange('0', '9') < 0;

        public static bool IsValidSecretName(ReadOnlySpan<char> value) =>
            value.Length is >= 1 and <= 512 && value.IndexOfAnyExcept(SecretNameChars) < 0;

        public static bool IsValidVersionStage(ReadOnlySpan<char> value) =>
            value.Length is >= 1 and <= 256
            && char.IsAsciiLetter(value[0])
            && value.IndexOfAnyExcept(VersionStageChars) < 0;

        public static bool IsValidKmsKeyId(ReadOnlySpan<char> value) =>
            Guid.TryParseExact(value, "D", out _);

        public static bool IsValidCertificateId(ReadOnlySpan<char> value) =>
            Guid.TryParseExact(value, "D", out _);

        public static bool IsValidVersionId(ReadOnlySpan<char> value) =>
            Guid.TryParseExact(value, "D", out _);

        // ─────────────────────────────────────────────────────────────
        // 3. ARN Validators & Parsers (Zero-Allocation)
        // ─────────────────────────────────────────────────────────────

        public static bool IsValidArn(ReadOnlySpan<char> value)
        {
            if (value.Length is < 10 or > MaxArnLength) return false;

            // استخراج المكونات بدون تخصيص ذاكرة (Zero-Allocation)
            if (!TryParseArnCore(value, out var arn)) return false;

            // التحقق من القواعد الصارمة لكل مكون
            return IsValidPartition(arn.Partition)
                && IsValidService(arn.Service)
                && (arn.Region.IsEmpty || IsValidRegion(arn.Region))
                && (arn.Account.IsEmpty || IsValidAccountId(arn.Account))
                && arn.Resource.IndexOfAnyExcept(ArnResourceChars) < 0;
        }

        public static bool IsValidSecretsManagerArn(ReadOnlySpan<char> value)
        {
            if (!TryParseArn(value, out var arn) 
                || !arn.Service.SequenceEqual("secretsmanager")
                || arn.Region.Length == 0)
                return false;

            // \Asecret:[A-Za-z0-9/_+=.@-]+-[A-Za-z0-9]{6}\z
            var res = arn.Resource;
            if (!res.StartsWith("secret:")) return false;

            // البحث عن آخر شرطة (لأن الاسم قد يحتوي على شرطات)
            int lastDash = res.LastIndexOf('-');
            if (lastDash < 7) return false; // "secret:" (7) + اسم واحد على الأقل

            var suffix = res[(lastDash + 1)..];
            if (suffix.Length != 6 || suffix.IndexOfAnyExceptInRange('A', 'Z') >= 0) return false; // تبسيط: يجب أن نتحقق من alphanumeric بدقة

            // تحقق من الجزء الأخير (6 محارف alphanumeric)
            foreach (char c in suffix)
                if (!char.IsAsciiLetterOrDigit(c)) return false;

            // تحقق من اسم السر نفسه
            return res[7..lastDash].IndexOfAnyExcept(SecretNameChars) < 0;
        }

        public static bool IsValidAcmArn(ReadOnlySpan<char> value) =>
            TryParseArn(value, out var arn)
            && arn.Service.SequenceEqual("acm")
            && TryExtractCertificateId(arn.Resource, out _);

        public static bool IsValidKmsKeyArn(ReadOnlySpan<char> value) =>
            TryParseArn(value, out var arn)
            && arn.Service.SequenceEqual("kms")
            && TryExtractKmsKeyId(arn.Resource, out _);

        public static bool IsValidKmsAliasArn(ReadOnlySpan<char> value) =>
            TryParseArn(value, out var arn)
            && arn.Service.SequenceEqual("kms")
            && IsValidKmsAliasName(arn.Resource);

        public static bool IsValidKmsArn(ReadOnlySpan<char> value) =>
            IsValidKmsKeyArn(value) || IsValidKmsAliasArn(value);

        public static bool IsValidKmsAliasName(ReadOnlySpan<char> value)
        {
            if (!value.StartsWith("alias/") || value.Length > 256) return false;
            if (value.StartsWith("alias/aws/")) return false;

            // \A(?!aws/)[A-Za-z0-9_-]+(/[A-Za-z0-9_-]+)*\z
            return value.IndexOfAnyExcept(KmsAliasChars) < 0;
        }

        // ─────────────────────────────────────────────────────────────
        // 4. Core Parsing Engine (Zero-Allocation using Ref Struct)
        // ─────────────────────────────────────────────────────────────

        public readonly ref struct ArnParts
        {
            public ReadOnlySpan<char> Partition { get; init; }
            public ReadOnlySpan<char> Service { get; init; }
            public ReadOnlySpan<char> Region { get; init; }
            public ReadOnlySpan<char> Account { get; init; }
            public ReadOnlySpan<char> Resource { get; init; }
        }

        public static bool TryParseArn(ReadOnlySpan<char> arn, out ArnParts parts)
        {
            parts = default;
            if (!IsValidArn(arn)) return false;
            return TryParseArnCore(arn, out parts);
        }

        private static bool TryParseArnCore(ReadOnlySpan<char> span, out ArnParts parts)
        {
            parts = default;
            if (!span.StartsWith("arn:")) return false;

            span = span[4..]; // تخطي "arn:"

            int c1 = span.IndexOf(':');
            if (c1 < 1) return false;

            int c2 = span[(c1 + 1)..].IndexOf(':');
            if (c2 < 1) return false;

            int c3 = span[(c1 + c2 + 2)..].IndexOf(':');
            if (c3 < 0) return false;

            int c4 = span[(c1 + c2 + c3 + 3)..].IndexOf(':');
            if (c4 < 0) return false;

            // استخراج المكونات كـ Spans (بدون تخصيص)
            parts = new ArnParts
            {
                Partition = span[..c1],
                Service = span[(c1 + 1)..(c1 + c2 + 1)],
                Region = span[(c1 + c2 + 2)..(c1 + c2 + c3 + 2)],
                Account = span[(c1 + c2 + c3 + 3)..(c1 + c2 + c3 + c4 + 3)],
                Resource = span[(c1 + c2 + c3 + c4 + 4)..]
            };

            return true;
        }

        private static bool IsValidPartition(ReadOnlySpan<char> p) =>
            p.SequenceEqual("aws") || p.SequenceEqual("aws-cn") || p.SequenceEqual("aws-us-gov") ||
            p.SequenceEqual("aws-iso") || p.SequenceEqual("aws-iso-b") || p.SequenceEqual("aws-iso-e") || p.SequenceEqual("aws-iso-f");

        private static bool IsValidService(ReadOnlySpan<char> s)
        {
            if (s.IsEmpty) return false;
            foreach (char c in s)
                if (!char.IsAsciiLetterLower(c) && !char.IsAsciiDigit(c) && c != '-') return false;
            return true;
        }

        private static bool TryExtractCertificateId(ReadOnlySpan<char> resource, out ReadOnlySpan<char> certId)
        {
            certId = default;
            if (!resource.StartsWith("certificate/")) return false;
            var id = resource[12..];
            if (!Guid.TryParseExact(id, "D", out _)) return false;
            certId = id;
            return true;
        }

        private static bool TryExtractKmsKeyId(ReadOnlySpan<char> resource, out ReadOnlySpan<char> keyId)
        {
            keyId = default;
            if (!resource.StartsWith("key/")) return false;
            var id = resource[4..];
            if (!Guid.TryParseExact(id, "D", out _)) return false;
            keyId = id;
            return true;
        }
        
    }

}
