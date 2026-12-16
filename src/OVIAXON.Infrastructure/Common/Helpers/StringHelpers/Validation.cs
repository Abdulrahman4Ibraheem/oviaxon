using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Common.Helpers
{
    /// <summary>
    /// ReadOnlySpan validations
    /// </summary>
    public static class UltimateBlacklistValidator
    {
        // القائمة السوداء: كل ما نريد منعه فقط.
        private static readonly SearchValues<char> ForbiddenChars = SearchValues.Create(
    
            // 1. جميع مسافات Unicode (White_Space)
            "\u0009\u000A\u000B\u000C\u000D\u0020\u0085\u00A0\u1680" +
            "\u2000\u2001\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A" +
            "\u2028\u2029\u202F\u205F\u3000" +

            // 2. محارف التحكم C0 و DEL و C1
            "\u0000\u0001\u0002\u0003\u0004\u0005\u0006\u0007\u0008" +
            "\u000E\u000F\u0010\u0011\u0012\u0013\u0014\u0015\u0016\u0017" +
            "\u0018\u0019\u001A\u001B\u001C\u001D\u001E\u001F\u007F" +
            "\u0080\u0081\u0082\u0083\u0084\u0086\u0087\u0088\u0089\u008A" +
            "\u008B\u008C\u008D\u008E\u008F\u0090\u0091\u0092\u0093\u0094" +
            "\u0095\u0096\u0097\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F" +

            // 3. المسافات الصفرية العرض (Zero-Width)
            "\u200B\u200C\u200D\uFEFF" +

            // 4. محارف التحكم في الاتجاه (Bidi Controls)
            "\u202A\u202B\u202C\u202D\u202E\u2066\u2067\u2068\u2069" +

            // 5. محددات التنويع (Variation Selectors)
            "\uFE00\uFE01\uFE02\uFE03\uFE04\uFE05\uFE06\uFE07\uFE08\uFE09" +
            "\uFE0A\uFE0B\uFE0C\uFE0D\uFE0E\uFE0F"
            );


        /// <summary>
        /// check all of :
        /// // 1. جميع مسافات Unicode (White_Space)
        /// "\u0009\u000A\u000B\u000C\u000D\u0020\u0085\u00A0\u1680" +
        /// "\u2000\u2001\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A" +
        /// "\u2028\u2029\u202F\u205F\u3000" +
        ///
        /// // 2. محارف التحكم C0 و DEL و C1
        /// "\u0000\u0001\u0002\u0003\u0004\u0005\u0006\u0007\u0008" +
        /// "\u000E\u000F\u0010\u0011\u0012\u0013\u0014\u0015\u0016\u0017" +
        /// "\u0018\u0019\u001A\u001B\u001C\u001D\u001E\u001F\u007F" +
        /// "\u0080\u0081\u0082\u0083\u0084\u0086\u0087\u0088\u0089\u008A" +
        /// "\u008B\u008C\u008D\u008E\u008F\u0090\u0091\u0092\u0093\u0094" +
        /// "\u0095\u0096\u0097\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F" +
        ///
        /// // 3. المسافات الصفرية العرض (Zero-Width)
        /// "\u200B\u200C\u200D\uFEFF" +
        ///
        /// // 4. محارف التحكم في الاتجاه (Bidi Controls)
        /// "\u202A\u202B\u202C\u202D\u202E\u2066\u2067\u2068\u2069" +
        ///
        /// // 5. محددات التنويع (Variation Selectors)
        /// "\uFE00\uFE01\uFE02\uFE03\uFE04\uFE05\uFE06\uFE07\uFE08\uFE09" +
        /// "\uFE0A\uFE0B\uFE0C\uFE0D\uFE0E\uFE0F"
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNotEmptyAndSafe(this ReadOnlySpan<char> value)
        {
            // 1. رفض القيمة الفارغة فورًا.
            if (value.IsEmpty)
                return false;

            // 2. الفحص الخارق: هل يوجد أي محرف *ضمن* القائمة السوداء？
            //    هذا يمنع المسافات، \0، ومحارف التحكم، ويسمح بكل شيء آخر.
            //    يتم التنفيذ عبر تعليمات SIMD على مستوى العتاد.
            return value.IndexOfAny(ForbiddenChars) < 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsSafe(this ReadOnlySpan<char> value)
        {
            // 2. الفحص الخارق: هل يوجد أي محرف *ضمن* القائمة السوداء？
            //    هذا يمنع المسافات، \0، ومحارف التحكم، ويسمح بكل شيء آخر.
            //    يتم التنفيذ عبر تعليمات SIMD على مستوى العتاد.
            return value.IndexOfAny(ForbiddenChars) < 0;
        }

        /// <summary>
        /// check if the span free of :
        /// // 1. جميع مسافات Unicode (White_Space)
        /// "\u0009\u000A\u000B\u000C\u000D\u0020\u0085\u00A0\u1680" +
        /// "\u2000\u2001\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A" +
        /// "\u2028\u2029\u202F\u205F\u3000" +
        ///
        /// // 2. محارف التحكم C0 و DEL و C1
        /// "\u0000\u0001\u0002\u0003\u0004\u0005\u0006\u0007\u0008" +
        /// "\u000E\u000F\u0010\u0011\u0012\u0013\u0014\u0015\u0016\u0017" +
        /// "\u0018\u0019\u001A\u001B\u001C\u001D\u001E\u001F\u007F" +
        /// "\u0080\u0081\u0082\u0083\u0084\u0086\u0087\u0088\u0089\u008A" +
        /// "\u008B\u008C\u008D\u008E\u008F\u0090\u0091\u0092\u0093\u0094" +
        /// "\u0095\u0096\u0097\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F" +
        ///
        /// // 3. المسافات الصفرية العرض (Zero-Width)
        /// "\u200B\u200C\u200D\uFEFF" +
        ///
        /// // 4. محارف التحكم في الاتجاه (Bidi Controls)
        /// "\u202A\u202B\u202C\u202D\u202E\u2066\u2067\u2068\u2069" +
        ///
        /// // 5. محددات التنويع (Variation Selectors)
        /// "\uFE00\uFE01\uFE02\uFE03\uFE04\uFE05\uFE06\uFE07\uFE08\uFE09" +
        /// "\uFE0A\uFE0B\uFE0C\uFE0D\uFE0E\uFE0F"
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsEmptyOrNotSafe(this ReadOnlySpan<char> value)
        {
            return !IsNotEmptyAndSafe(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNotSafe(this ReadOnlySpan<char> value)
        {
            return !IsSafe(value);
        }

    }
}
