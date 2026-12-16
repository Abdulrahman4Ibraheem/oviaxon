
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal static class GoogleHostMatcher
    {
        private const int MaxHostLength = 253;
        private const int MaxLabelLength = 63;
        private const int MaxPatternLength = 253;

        // ─────────────────────────────────────────────────────────────
        // SearchValues — SIMD (Hardware-accelerated)
        // ─────────────────────────────────────────────────────────────

        // Labels: alnum + dash (RFC 1035)
        private static readonly SearchValues<char> LabelChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-");

        // Pattern segments: same + '*' wildcard
        private static readonly SearchValues<char> PatternLabelChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-*");

        // ─────────────────────────────────────────────────────────────
        // 1. Matching — string overloads (API compatibility)
        // ─────────────────────────────────────────────────────────────

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Matches(string host, string pattern)
            => Matches(host.AsSpan(), pattern.AsSpan());

        public static bool MatchesAny(string host, IEnumerable<string> patterns)
            => MatchesAny(host.AsSpan(), patterns);

        public static bool MatchesAny(string host, ReadOnlySpan<string> patterns)
            => MatchesAny(host.AsSpan(), patterns);

        // ─────────────────────────────────────────────────────────────
        // 2. Matching — Span overloads (zero-allocation hot path)
        // ─────────────────────────────────────────────────────────────

        public static bool Matches(ReadOnlySpan<char> host, ReadOnlySpan<char> pattern)
        {
            host = host.TrimEnd('.');
            pattern = pattern.Trim().TrimEnd('.');

            if (host.IsEmpty || pattern.IsEmpty)
                return false;
            if (host.Length > MaxHostLength || pattern.Length > MaxPatternLength)
                return false;

            int firstStar = pattern.IndexOf('*');

            // Fast path 1: no wildcard → ordinal case-insensitive compare (SIMD in BCL)
            if (firstStar < 0)
                return host.Equals(pattern, StringComparison.OrdinalIgnoreCase);

            if (firstStar == 0 && pattern.Length >= 2 && pattern[1] == '.' && pattern[2..].IndexOf('*') < 0)
            {
                ReadOnlySpan<char> suffix = pattern[1..];                       // ".example.com"
                if (host.Length <= suffix.Length || !host.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                    return false;
                return host[..^suffix.Length].IndexOf('.') < 0;                 // label واحد، كالمسار العام
            }

            // General path: segment-by-segment (supports multiple `*` anywhere)
            return MatchBySegments(host, pattern);
        }

        public static bool MatchesAny(ReadOnlySpan<char> host, IEnumerable<string> patterns)
        {
            foreach (var pattern in patterns)
                if (pattern is not null && Matches(host, pattern.AsSpan()))
                    return true;
            return false;
        }

        public static bool MatchesAny(ReadOnlySpan<char> host, ReadOnlySpan<string> patterns)
        {
            foreach (var pattern in patterns)
                if (pattern is not null && Matches(host, pattern.AsSpan()))
                    return true;
            return false;
        }

        // ─────────────────────────────────────────────────────────────
        // 3. Core — segment-by-segment matcher (zero-allocation)
        // ─────────────────────────────────────────────────────────────

        private static bool MatchBySegments(ReadOnlySpan<char> host, ReadOnlySpan<char> pattern)
        {
            int hPos = 0, pPos = 0;

            while (true)
            {
                // Pattern segment
                int pDot = pattern[pPos..].IndexOf('.');
                int pEnd = pDot < 0 ? pattern.Length : pPos + pDot;
                ReadOnlySpan<char> pSeg = pattern[pPos..pEnd];
                bool pLast = pDot < 0;

                // Host segment — reject if host is exhausted
                if (hPos > host.Length) return false;

                int hDot = host[hPos..].IndexOf('.');
                int hEnd = hDot < 0 ? host.Length : hPos + hDot;
                ReadOnlySpan<char> hSeg = host[hPos..hEnd];
                bool hLast = hDot < 0;

                // Different segment counts → no match
                if (pLast != hLast) return false;
                if (!MatchSegment(hSeg, pSeg)) return false;

                if (pLast) return true;

                hPos = hEnd + 1;
                pPos = pEnd + 1;
            }
        }

        /// <summary>
        /// Match a single label where `*` = 1+ any chars (no dots, we're inside a label).
        /// Single-backtrack algorithm — O(n) typical, correct for all cases.
        /// </summary>
        private static bool MatchSegment(ReadOnlySpan<char> host, ReadOnlySpan<char> pattern)
        {
            // Fast path: no star → direct compare (SIMD)
            if (pattern.IndexOf('*') < 0)
                return host.Equals(pattern, StringComparison.OrdinalIgnoreCase);

            int hi = 0, pi = 0;
            int starP = -1, starE = -1;

            while (true)
            {
                if (pi < pattern.Length && pattern[pi] == '*')
                {
                    // `*` needs 1+ host chars
                    if (hi >= host.Length) return false;
                    starP = pi++;
                    starE = hi + 1;
                    hi = starE;
                }
                else if (pi < pattern.Length && hi < host.Length
                         && CharEqualsIgnoreCase(host[hi], pattern[pi]))
                {
                    hi++; pi++;
                }
                else if (pi == pattern.Length && hi == host.Length)
                {
                    return true;
                }
                else if (starP >= 0)
                {
                    // Backtrack: extend `*` by one char
                    starE++;
                    if (starE > host.Length) return false;
                    hi = starE;
                    pi = starP + 1;
                }
                else
                {
                    return false;
                }
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool CharEqualsIgnoreCase(char a, char b)
        {
            if (a == b) return true;
            // ASCII case folding only — hostnames are ASCII per RFC 1035
            if ((uint)(a - 'A') <= 'Z' - 'A')
                return (uint)(b - 'a') <= 'z' - 'a' && (a | 0x20) == b;
            if ((uint)(b - 'A') <= 'Z' - 'A')
                return (uint)(a - 'a') <= 'z' - 'a' && a == (b | 0x20);
            return false;
        }



        // ─────────────────────────────────────────────────────────────
        // 4. Validation — SearchValues (SIMD) — zero allocation
        // ─────────────────────────────────────────────────────────────

        public static bool IsValidPattern(ReadOnlySpan<char> value)
        {
            value = value.Trim();
            if (value.IsEmpty || value.Length > MaxPatternLength)
                return false;

            // `*.suffix` with no other stars → validate suffix as plain hostname
            if (value.Length >= 2 && value[0] == '*' && value[1] == '.'
                && value[2..].IndexOf('*') < 0)
            {
                return IsValidHostname(value[2..]);
            }

            // Any star → validate as wildcard pattern
            if (value.IndexOf('*') >= 0)
                return IsValidWildcardPattern(value);

            return IsValidHostname(value);
        }


        public static bool IsValidHostname(ReadOnlySpan<char> host)
        {
            if (host.Length > 0 && host[^1] == '.')
                host = host[..^1];

            if (host.IsEmpty || host.Length > MaxHostLength)
                return false;

            int pos = 0;
            while (true)
            {
                int dot = host[pos..].IndexOf('.');
                int end = dot < 0 ? host.Length : pos + dot;
                var label = host[pos..end];
                if (!IsValidLabel(label))
                    return false;
                if (dot < 0)
                    // آخر label لا يكون أرقاماً فقط (يرفض 2130706433 و 127.1 و 1.2.3.4)
                    return label.IndexOfAnyExceptInRange('0', '9') >= 0;
                pos = end + 1;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsValidLabel(ReadOnlySpan<char> label)
        {
            if (label.IsEmpty || label.Length > MaxLabelLength)
                return false;
            if (label[0] == '-' || label[^1] == '-')
                return false;
            return label.IndexOfAnyExcept(LabelChars) < 0;  // SIMD
        }

        private static bool IsValidWildcardPattern(ReadOnlySpan<char> value)
        {
            if (value.Length > 0 && value[^1] == '.')
                value = value[..^1];

            if (value.IsEmpty || value.Length > MaxPatternLength)
                return false;

            int pos = 0;
            while (true)
            {
                int dot = value[pos..].IndexOf('.');
                int end = dot < 0 ? value.Length : pos + dot;
                if (!IsValidPatternSegment(value[pos..end]))
                    return false;
                if (dot < 0)
                    return true;
                pos = end + 1;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsValidPatternSegment(ReadOnlySpan<char> segment)
        {
            if (segment.IsEmpty || segment.Length > MaxLabelLength)
                return false;

            // No star → strict RFC 1035 validation
            if (segment.IndexOf('*') < 0)
                return IsValidLabel(segment);

            // Star present → allow, but ensure no invalid chars and no leading/trailing '-'
            if (segment[0] == '-' || segment[^1] == '-')
                return false;
            return segment.IndexOfAnyExcept(PatternLabelChars) < 0;  // SIMD
        }

        // ─────────────────────────────────────────────────────────────
        // 5. Special hosts — zero allocation
        // ─────────────────────────────────────────────────────────────

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsLocalHost(ReadOnlySpan<char> host)
            => host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
            || host.SequenceEqual("127.0.0.1")
            || host.SequenceEqual("::1")
            || host.SequenceEqual("[::1]");


        // ═══════════════════════════════════════════════════════════════
        //  Sandbox label — precise match (no `notsandbox.x` false positive)
        // ═══════════════════════════════════════════════════════════════

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsSandboxLabel(ReadOnlySpan<char> host)
        {
            const string Prefix = "sandbox.";
            const string Middle = ".sandbox.";
            const string Suffix = ".sandbox";

            return host.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)
                || host.Contains(Middle, StringComparison.OrdinalIgnoreCase)
                || host.EndsWith(Suffix, StringComparison.OrdinalIgnoreCase);

        }

    }


}
