using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Security.Secrets
{
    internal static class SecretLogSanitizer
    {
        private const char Ellipsis = '\u2026';

        public static string Sanitize(string? value, int maxLength = 128)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            var truncated = value.Length > maxLength;
            var copyLength = truncated ? maxLength : value.Length;

            return string.Create(
                copyLength + (truncated ? 1 : 0),
                (value, copyLength, truncated),
                static (span, state) =>
                {
                    for (var i = 0; i < state.copyLength; i++)
                    {
                        var c = state.value[i];
                        span[i] = char.IsControl(c) || c is '\u2028' or '\u2029' ? '?' : c;
                    }

                    if (state.truncated)
                        span[^1] = Ellipsis;
                });
        }

        /// <summary>Returns only the (sanitised) file name of a path; never the directory.</summary>
        public static string FileName(string? path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;

            var index = path.LastIndexOfAny(['/', '\\']);
            return Sanitize(index >= 0 ? path[(index + 1)..] : path);
        }
    }

}
