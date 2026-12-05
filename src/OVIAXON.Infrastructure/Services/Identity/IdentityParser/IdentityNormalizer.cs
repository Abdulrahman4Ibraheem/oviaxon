using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Identity
{

    public static class IdentityNormalizer
    {
        public static string Normalize(IdentityProviderType providerType, string identityValue,
            EmailNormalizationMode emailMode = EmailNormalizationMode.DomainLowercaseOnly)
        {

            if (identityValue is null)
                throw new ArgumentNullException(nameof(identityValue), "\"Identity Type\" cannot be null");

            return providerType switch
            {

                IdentityProviderType.Password or IdentityProviderType.EmailPassword => NormalizePassword(identityValue),
                IdentityProviderType.EmailOtp => NormalizeEmail(identityValue, emailMode),
                IdentityProviderType.SmsOtp or IdentityProviderType.PhoneNumber => NormalizePhoneNumber(identityValue),
                IdentityProviderType.Totp or IdentityProviderType.RecoveryCode or IdentityProviderType.MagicLink => NormalizeVerificationCode(identityValue),
                IdentityProviderType.OAuth or IdentityProviderType.OpenIdConnect or IdentityProviderType.Saml
                    or IdentityProviderType.Ldap or IdentityProviderType.ActiveDirectory
                    or IdentityProviderType.Passkey or IdentityProviderType.ApiKey
                    or IdentityProviderType.Biometric or IdentityProviderType.SocialLogin
                    => NormalizeOpaqueIdentity(identityValue),
                _ => identityValue.Trim()
            };

        }

        public static string NormalizeEmail(string identityValue,
            EmailNormalizationMode mode = EmailNormalizationMode.DomainLowercaseOnly)
        {
            if (identityValue is null)
                throw new ArgumentNullException(nameof(identityValue));

            var value = identityValue.Trim();

            int atIndex = value.LastIndexOf('@');
            if (atIndex <= 0 || atIndex == value.Length - 1)
            {
                // Not a valid email shape; return a conservative normalization.
                return mode == EmailNormalizationMode.FullLowercase
                    ? value.ToLowerInvariant()
                    : value;
            }

            string local = value[..atIndex];
            string domain = value[(atIndex + 1)..];

            return mode switch
            {
                EmailNormalizationMode.DomainLowercaseOnly => $"{local}@{domain.ToLowerInvariant()}",
                EmailNormalizationMode.FullLowercase => $"{local.ToLowerInvariant()}@{domain.ToLowerInvariant()}",
                EmailNormalizationMode.StrictTrimOnly => value,
                _ => value
            };

        }

        public static string NormalizePhoneNumber(string identityValue)
        {
            if (identityValue is null)
                throw new ArgumentNullException(nameof(identityValue));
            var phoneResult = PhoneNumberParser.Analyze(identityValue);
            string normalizedPhone = phoneResult.Success ? phoneResult.E164Format! :
                throw new InvalidOperationException("\"phoneNumber\" could not be normalized");

            return normalizedPhone;
        }

        public static string NormalizeVerificationCode(string identityValue)
        {

            if (identityValue is null)
                throw new ArgumentNullException(nameof(identityValue));

            // Remove common separators only; preserve the actual code characters.
            // Good for OTP / recovery codes when your code format is intended to ignore spacing.
            var input = identityValue.Trim();
            var sb = new StringBuilder(input.Length);

            foreach (char ch in input)
            {
                if (char.IsWhiteSpace(ch))
                    continue;

                if (ch is '-' or '_' or '.' or '-' or '–' or '—')
                    continue;

                sb.Append(ch);
            }

            return sb.ToString();
        }

        public static string NormalizePassword(string identityValue)
        {
            if (identityValue is null)
                throw new ArgumentNullException(nameof(identityValue));

            // Safe default: preserve the secret, only apply Unicode NFC.
            // Do NOT lowercase, remove spaces, or strip symbols.
            return identityValue.Normalize(NormalizationForm.FormC);
        }

        public static string NormalizeOpaqueIdentity(string identityValue)
        {
            if (identityValue is null)
                throw new ArgumentNullException(nameof(identityValue));

            // For provider-issued opaque identifiers, do not "helpfully" modify the value.
            // Store/compare exactly as received, unless your external protocol defines otherwise.
            return identityValue;
        }

        public static readonly IReadOnlyDictionary<IdentityProviderType, Func<string, string>> DefaultNormalizers
            = new Dictionary<IdentityProviderType, Func<string, string>>
            {
                [IdentityProviderType.Password] = NormalizePassword,
                [IdentityProviderType.EmailPassword] = NormalizePassword,
                [IdentityProviderType.EmailOtp] = s => NormalizeEmail(s, EmailNormalizationMode.DomainLowercaseOnly),
                [IdentityProviderType.SmsOtp] = NormalizePhoneNumber,
                [IdentityProviderType.Totp] = NormalizeVerificationCode,
                [IdentityProviderType.MagicLink] = NormalizeVerificationCode,
                [IdentityProviderType.RecoveryCode] = NormalizeVerificationCode,
                [IdentityProviderType.Passkey] = NormalizeOpaqueIdentity,
                [IdentityProviderType.OAuth] = NormalizeOpaqueIdentity,
                [IdentityProviderType.OpenIdConnect] = NormalizeOpaqueIdentity,
                [IdentityProviderType.Saml] = NormalizeOpaqueIdentity,
                [IdentityProviderType.Ldap] = NormalizeOpaqueIdentity,
                [IdentityProviderType.ActiveDirectory] = NormalizeOpaqueIdentity,
                [IdentityProviderType.SocialLogin] = NormalizeOpaqueIdentity,
                [IdentityProviderType.PhoneNumber] = NormalizePhoneNumber,
                [IdentityProviderType.ApiKey] = NormalizeOpaqueIdentity,
                [IdentityProviderType.Biometric] = NormalizeOpaqueIdentity,
                [IdentityProviderType.Custom] = s => s.Trim(),
                [IdentityProviderType.Unknown] = s => s.Trim()
            };

    }

}
