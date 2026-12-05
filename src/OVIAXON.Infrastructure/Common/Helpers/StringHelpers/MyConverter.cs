
namespace OVIAXON.Infrastructure.Common.Helpers
{

    /// <summary>
    /// Conevrt Numbers To String and opposite
    /// </summary>
    public static class MyConverter
    {


        private static readonly string[] Scales =
            {
                "", " Thousand", " Million", " Billion", " Trillion", " Quadrillion", " Quintillion"
            };

        private static readonly string[] Units =
            {
                "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine",
                "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
                "Seventeen", "Eighteen", "Nineteen"
            };

        private static readonly string[] Tens =
            {
                "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
            };


        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public static string? TurnNumbersToWords(ReadOnlySpan<char> entry)
        {
            // 1. رفض الفارغ (أرخص فحص ممكن: مقارنة طول)
            if (entry.IsEmpty || !entry.IsNotEmptyAndSafe())
                return null;

            // 2. فحص "أرقام ASCII فقط" بتقنية SIMD.
            //    - أسرع بكثير من entry.All(char.IsDigit).
            //    - يُغني تمامًا عن IsNotEmptyAndSafe(): أي محرف ليس '0'..'9' سيُرفض،
            //      فلا مسافات، لا \0، لا ZWSP، لا Bidi، لا محارف تحكم، لا أرقام غير لاتينية.
            //    - يدعم .NET 8+ (للإصدارات الأقدم: SearchValues<char>).
            if (entry.IndexOfAnyExceptInRange('0', '9') >= 0)
                return null;

            // 3. إزالة الأصفار البادئة (span-based، zero-alloc)
            entry = entry.TrimStart('0');

            // 4. كل المدخل كان أصفارًا
            if (entry.IsEmpty)
                return "Zero";

            // 5. أي رقم يتجاوز 19 خانة لا يمكن أن يُمثَّل في long
            if (entry.Length > 19)
                return null;

            // 6. TryParse يتعامل مع 19 خانة وتجاوز long.MaxValue بأمان
            if (!long.TryParse(entry, out long number))
                return null;

            // 7. Trim رخيص: في .NET 5+ يعيد نفس المرجع إذا لا يوجد شيء لقصّه
            return ConvertNumber(number).Trim();
        }
        
        private static string ConvertThreeDigits(
            int number,
            ReadOnlySpan<string> unitsMap,
            ReadOnlySpan<string> tensMap)
        {
            if (number == 0)
                return string.Empty;

            Span<char> buffer = stackalloc char[64];
            int pos = 0;

            if (number >= 100)
            {
                var hundreds = unitsMap[number / 100].AsSpan();
                hundreds.CopyTo(buffer[pos..]);
                pos += hundreds.Length;

                " Hundred".AsSpan().CopyTo(buffer[pos..]);
                pos += 8;

                number %= 100;
                if (number > 0)
                    buffer[pos++] = ' ';
            }

            if (number >= 20)
            {
                var tens = tensMap[number / 10].AsSpan();
                tens.CopyTo(buffer[pos..]);
                pos += tens.Length;

                int unit = number % 10;
                if (unit != 0)
                {
                    buffer[pos++] = ' ';
                    var unitWord = unitsMap[unit].AsSpan();
                    unitWord.CopyTo(buffer[pos..]);
                    pos += unitWord.Length;
                }
            }
            else if (number > 0)
            {
                var word = unitsMap[number].AsSpan();
                word.CopyTo(buffer[pos..]);
                pos += word.Length;
            }

            return new string(buffer[..pos]);
        }
        

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ToString<T>(this T value)
        {
            if (value == null)
                return "null";
            if (value is string str)
                return $"\"{str}\"";
            if (value is IEnumerable<object> enumerable)
            {
                var sb = new StringBuilder();
                sb.Append('[');
                bool first = true;
                foreach (var item in enumerable)
                {
                    if (!first)
                        sb.Append(", ");
                    sb.Append(ToString(item));
                    first = false;
                }
                sb.Append(']');
                return sb.ToString();
            }
            return value.ToString() ?? "null";
        }


        private static string ConvertThreeDigits(int number)
            => ThreeDigitCache[number];


        // ====================================================

        // ────────────────────────────── Precomputed Cache ──────────────────────────────

        /// <summary>0..999 → الكلمات الإنجليزية. صفر تخصيص لكل استدعاء لاحق.</summary>
        private static readonly string[] ThreeDigitCache = BuildCache();

        private static string[] BuildCache()
        {

            var cache = new string[1000];
            for (int i = 0; i < cache.Length; i++)
                cache[i] = BuildThreeDigit(i, Units, Tens);

            return cache;
        }

        /// <summary>
        /// يبني كلمات عدد من 0 إلى 999 داخل stackalloc buffer،
        /// ثم يُنشئ سلسلة واحدة. يُستدعى 1000 مرة فقط عند الإقلاع.
        /// </summary>
        private static string BuildThreeDigit(int n, string[] units, string[] tens)
        {
            if (n == 0)
                return string.Empty; // المُتصل يتولى "Zero" في السياق الكامل.

            // أقصى طول ممكن: "Nine Hundred Ninety-Nine" = 24 محرفًا.
            Span<char> buffer = stackalloc char[32];
            int pos = 0;

            if (n >= 100)
            {
                Write(units[n / 100], buffer, ref pos);
                Write(" Hundred", buffer, ref pos);
                n %= 100;
                if (n > 0)
                    buffer[pos++] = ' ';
            }

            if (n >= 20)
            {
                Write(tens[n / 10], buffer, ref pos);
                int unit = n % 10;
                if (unit != 0)
                {
                    buffer[pos++] = ' ';
                    Write(units[unit], buffer, ref pos);
                }
            }
            else if (n > 0)
            {
                Write(units[n], buffer, ref pos);
            }

            return new string(buffer[..pos]);
        }

        private static void Write(ReadOnlySpan<char> source, Span<char> dest, ref int pos)
        {
            source.CopyTo(dest[pos..]);
            pos += source.Length;
        }

        // ────────────────────────────── Public API ──────────────────────────────

        /// <summary>
        /// يحوّل سلسلة أرقام ASCII فقط إلى كلمات. يعيد null لأي مدخل غير صالح.
        /// Zero-allocation على مسار الرفض، وأقل من تخصيصين على مسار النجاح.
        /// </summary>
        

        /// <summary>يحوّل عددًا صحيحًا غير سالب إلى كلمات.</summary>
        public static string ConvertNumber(long number)
        {
            if (number == 0)
                return "Zero";

            // أكبر عدد مدعوم: 999,999,999,999,999,999 (18 خانة) = 6 مجموعات ثلاثية.
            Span<int> groups = stackalloc int[7];
            int groupCount = 0;

            while (number > 0)
            {
                groups[groupCount++] = (int)(number % 1000);
                number /= 1000;
            }

            // أقصى طول: 6 مجموعات × ~30 محرفًا + فواصل + "Sextillion " ≈ 200 محرف.
            Span<char> output = stackalloc char[256];
            int pos = 0;


            for (int i = groupCount - 1; i >= 0; i--)
            {
                int group = groups[i];
                if (group == 0)
                    continue;

                if (pos > 0)
                    output[pos++] = ' ';

                var words = ThreeDigitCache[group].AsSpan();
                words.CopyTo(output[pos..]);
                pos += words.Length;

                var scale = Scales[i].AsSpan();
                scale.CopyTo(output[pos..]);
                pos += scale.Length;
            }

            return new string(output[..pos]);
        }


    }

}
