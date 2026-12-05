using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Azure
{

    internal static class AzureResourceNameValidators
    {
        // ─────────────────────────────────────────────────────────────
        // 1. القوائم البيضاء (SearchValues) - محسّنة بـ Hardware SIMD
        // ─────────────────────────────────────────────────────────────

        // لاسم الخزنة والكائنات: حروف إنجليزية، أرقام، وشرطة فقط.
        private static readonly SearchValues<char> VaultNameChars = SearchValues.Create(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-");

        // النطاقات الرسمية لـ Azure (بحروف صغيرة لضمان المقارنة الدقيقة)
        private static readonly string[] ValidAzureVaultSuffixes =
        {
            ".vault.azure.net",
            ".vault.azure.cn",
            ".vault.usgovcloudapi.net",
            ".vault.microsoftazure.de"
        };

        // ─────────────────────────────────────────────────────────────
        // 2. دوال التحقق الخارقة (Zero-Allocation & SIMD)
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// اسم الخزنة (Vault Name): 3-24 محرفاً. يبدأ بحرف، ينتهي بحرف أو رقم.
        /// </summary>
        public static bool IsValidVaultName(ReadOnlySpan<char> value)
        {
            if (value.Length is < 3 or > 24) 
                return false;

            if (!char.IsAsciiLetter(value[0])) 
                return false;
            if (!char.IsAsciiLetterOrDigit(value[^1])) 
                return false;

            return value.IndexOfAnyExcept(VaultNameChars) < 0;
        }

        /// <summary>
        /// اسم المضيف (Vault Host): اسم خزنة صالح + نطاق Azure رسمي.
        /// الحماية: يمنع هجمات SSRF و Domain Spoofing نهائياً.
        /// </summary>
        public static bool IsValidVaultHost(ReadOnlySpan<char> value)
        {
            // الحد الأدنى: 3 (اسم الخزنة) + 15 (أقصر نطاق .vault.azure.net) = 18
            if (value.Length < 18) 
                return false;

            foreach (var suffix in ValidAzureVaultSuffixes)
            {
                if (value.EndsWith(suffix.AsSpan(), StringComparison.OrdinalIgnoreCase))
                {
                    // نستخرج اسم الخزنة من النص ونتحقق منه بدقة
                    var vaultName = value[..^suffix.Length];
                    return IsValidVaultName(vaultName);
                }
            }

            return false;
        }

        /// <summary>
        /// اسم الكائن (Secret/Key/Certificate): 1-127 محرفاً (حروف، أرقام، شرطة).
        /// </summary>
        public static bool IsValidObjectName(ReadOnlySpan<char> value)
        {
            if (value.Length is < 1 or > 127) 
                return false;

            return value.IndexOfAnyExcept(VaultNameChars) < 0;
        }

        /// <summary>
        /// رقم الإصدار (Version ID): يجب أن يكون GUID بصيغة "N" (32 محرفاً بدون شرطات).
        /// </summary>
        public static bool IsValidVersionId(ReadOnlySpan<char> value)
        {
            // فحص الطول أولاً كخط دفاع أول ورخيص
            if (value.Length != 32) 
                return false;

            // في .NET 8+ يمكن تمرير Span مباشرة لتحقيق Zero-Allocation
            return Guid.TryParseExact(value, "N", out _);
        }

        /// <summary>
        /// التحقق من الرابط واستخراج Uri آمن تماماً (SSRF Protection).
        /// </summary>
        public static Uri RequireVaultUri(string? value, string parameterName)
        {
            var uri = CommonResourceNamesValidators.RequireHttpsUri(value, parameterName);

            // ✅ الحماية القصوى: التحقق من النطاق (Host) بدقة مطلقة
            // استخدام uri.Host.AsSpan() يمنع أي تخصيص للذاكرة
            if (!IsValidVaultHost(uri.Host.AsSpan()))
            {
                throw new ArgumentException(
                    $"{parameterName} host '{uri.Host}' is not a valid Azure Key Vault host. " +
                    $"It must strictly end with an official Azure cloud domain.",
                    parameterName);
            }

            return uri;

        }

    }

}
