using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Identity
{

    public enum IdentityProviderType
    {
        Unknown = 0,

        // Common local methods
        Password,
        EmailPassword,
        EmailOtp,
        SmsOtp,
        Totp,
        MagicLink,
        RecoveryCode,
        Passkey,

        // Federated / external identity
        OAuth,
        OpenIdConnect,
        Saml,
        Ldap,
        ActiveDirectory,
        SocialLogin,

        // Other common identifiers
        PhoneNumber,
        ApiKey,
        Biometric,

        // Catch-all for your own future types
        Custom
    }


}
