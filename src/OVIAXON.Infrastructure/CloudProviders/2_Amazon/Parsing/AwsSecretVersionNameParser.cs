using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Amazon
{
    /// <summary>
    /// Zero-allocation parser for AWS Secrets Manager resource names.
    /// Accepts exactly two shapes:
    ///   1) Full ARN:  arn:{partition}:secretsmanager:{region}:{account}:secret:{name}-{suffix}
    ///   2) Bare name: {name}-{suffix}
    /// Every segment is whitelist-validated via <see cref="SearchValues{T}"/>.
    /// </summary>
    internal static class AwsSecretVersionNameParser
    {
        // Matches AwsResourceNameValidators.MaxArnLength
        private const int MaxResourceNameLength = 2048;
        private const int MaxSecretNameLength = 512;
        private const int SecretSuffixLength = 6;

        private static readonly SearchValues<char> SecretNameChars =
            SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789/_+=.@-");

        public static bool TryParse(string? resourceName,
            [NotNullWhen(true)] out AwsSecretVersionName? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(resourceName))
                return false;

            var span = resourceName.AsSpan().Trim();
            if (span.Length > MaxResourceNameLength)
                return false;

            return span.StartsWith("arn:", StringComparison.Ordinal)
                ? TryParseArn(span, out value)
                : TryParseSecretName(span, out value);
        }

        private static bool TryParseSecretName(ReadOnlySpan<char> name,
            out AwsSecretVersionName? value)
        {
            value = null;
            if (name.Length < 1 || name.Length > MaxSecretNameLength)
                return false;
            if (name.IndexOfAnyExcept(SecretNameChars) >= 0)
                return false;

            try
            {
                value = new AwsSecretVersionName(name.ToString());
                return true;
            }
            catch (ArgumentException) { return false; }
        }

        private static bool TryParseArn(ReadOnlySpan<char> arn,
            out AwsSecretVersionName? value)
        {
            value = null;

            Span<Range> segments = stackalloc Range[6];
            if (SplitOnColon(arn, segments) != 6)
                return false;

            // arn:partition:service:region:account:resource
            if (!Is(arn, segments[0], "arn")) return false;
            if (!IsValidPartition(arn[segments[1]])) return false;
            if (!Is(arn, segments[2], "secretsmanager")) return false;
            if (!IsValidRegion(arn[segments[3]])) return false;
            if (!IsValidAccountId(arn[segments[4]])) return false;
            if (!IsValidSecretResource(arn[segments[5]])) return false;

            try
            {
                value = new AwsSecretVersionName(arn.ToString());
                return true;
            }
            catch (ArgumentException) { return false; }
        }

        /// <summary>Splits into at most <paramref name="segments"/>.Length parts; 
        /// the last segment absorbs any remaining colons (resource may contain ':' for non-SecretsManager ARNs).</summary>
        private static int SplitOnColon(ReadOnlySpan<char> text, Span<Range> segments)
        {
            var count = 0;
            var start = 0;

            while (count < segments.Length - 1)
            {
                var idx = text[start..].IndexOf(':');
                if (idx < 0) break;
                segments[count++] = new Range(start, start + idx);
                start += idx + 1;
            }

            segments[count++] = new Range(start, text.Length);
            return count;
        }

        private static bool Is(ReadOnlySpan<char> text, Range segment, string expected)
            => text[segment].SequenceEqual(expected);

        private static bool IsValidPartition(ReadOnlySpan<char> value)
            => value.SequenceEqual("aws")
            || value.SequenceEqual("aws-cn")
            || value.SequenceEqual("aws-us-gov")
            || value.SequenceEqual("aws-iso")
            || value.SequenceEqual("aws-iso-b")
            || value.SequenceEqual("aws-iso-e")
            || value.SequenceEqual("aws-iso-f");

        // Mirrors: \A[a-z]{2}(-gov|-iso|-iso-b|-iso-e|-iso-f)?-[a-z]+-\d\z
        private static bool IsValidRegion(ReadOnlySpan<char> value)
        {
            if (value.Length < 9) return false;
            if (!char.IsAsciiLetterLower(value[0]) || !char.IsAsciiLetterLower(value[1]))
                return false;
            if (value[2] != '-') return false;

            var rest = value[3..];
            if (rest.StartsWith("gov-")) rest = rest[4..];
            else if (rest.StartsWith("iso-b-")) rest = rest[6..];
            else if (rest.StartsWith("iso-e-")) rest = rest[6..];
            else if (rest.StartsWith("iso-f-")) rest = rest[6..];
            else if (rest.StartsWith("iso-")) rest = rest[4..];

            var lastDash = rest.LastIndexOf('-');
            if (lastDash < 1 || lastDash >= rest.Length - 1)
                return false;

            var area = rest[..lastDash];
            var num = rest[(lastDash + 1)..];

            if (num.Length != 1 || !char.IsAsciiDigit(num[0]))
                return false;
            foreach (var c in area)
                if (!char.IsAsciiLetterLower(c)) return false;

            return true;
        }

        private static bool IsValidAccountId(ReadOnlySpan<char> value)
        {
            if (value.Length != 12) return false;
            foreach (var c in value)
                if (!char.IsAsciiDigit(c)) return false;
            return true;
        }

        // Mirrors: \Asecret:[A-Za-z0-9/_+=.@-]+-[A-Za-z0-9]{6}\z
        private static bool IsValidSecretResource(ReadOnlySpan<char> value)
        {
            const string prefix = "secret:";
            if (!value.StartsWith(prefix)) return false;

            var rest = value[prefix.Length..];
            if (rest.Length < 1 + 1 + SecretSuffixLength) return false;

            // Last 6 chars: alphanumeric suffix
            var suffix = rest[^SecretSuffixLength..];
            foreach (var c in suffix)
                if (!char.IsAsciiLetterOrDigit(c)) return false;

            // The char before suffix must be '-'
            if (rest[^(SecretSuffixLength + 1)] != '-')
                return false;

            // Name part: everything before "-{suffix}"
            var name = rest[..^(SecretSuffixLength + 1)];
            return !name.IsEmpty && name.IndexOfAnyExcept(SecretNameChars) < 0;

        }

    }

}
