
namespace OVIAXON.Infrastructure.Cloud.Google
{
    // =================================================================================================
    // Region: Constants
    // =================================================================================================

    /// <summary>
    /// Central constants for the Google credential system. No magic strings in the factory body.
    /// </summary>
    internal static class GoogleCredentialConstants
    {
        public const string IamScope = "https://www.googleapis.com/auth/iam";
        public const string CloudPlatformScope = "https://www.googleapis.com/auth/cloud-platform";

        public static readonly TimeSpan DefaultMaxImpersonationLifetime = TimeSpan.FromHours(1);
        public static readonly TimeSpan ExtendedMaxImpersonationLifetime = TimeSpan.FromHours(12);

        public const string DefaultStsRegionalFormat = "https://sts.{0}.googleapis.com/v1/token";
        public const string DefaultStsGlobalUrl = "https://sts.googleapis.com/v1/token";

        public const string ExternalAccountType = "external_account";
        public const string ExternalAccountAuthorizedUserType = "external_account_authorized_user";
        public const string ServiceAccountType = "service_account";
        public const string AuthorizedUserType = "authorized_user";
        public const string ImpersonatedServiceAccountType = "impersonated_service_account";

        public const string JsonFormatType = "json";

        public static readonly string[] ServiceAccountRequiredFields =
            [
            GoogleServiceAccountJsonFields.Type,
            GoogleServiceAccountJsonFields.ClientEmail,
            GoogleServiceAccountJsonFields.PrivateKey,
            GoogleServiceAccountJsonFields.PrivateKeyId,
            GoogleServiceAccountJsonFields.TokenUri
            ];

        public static readonly string[] AuthorizedUserRequiredFields =
            [
            GoogleAuthorizedUserJsonFields.Type,
            GoogleAuthorizedUserJsonFields.ClientId,
            GoogleAuthorizedUserJsonFields.ClientSecret,
            GoogleAuthorizedUserJsonFields.RefreshToken
            ];

        public static readonly string[] ExternalAccountAuthorizedUserRequiredFields =
            [
            GoogleExternalAccountAuthorizedUserJsonFields.Type,
            GoogleExternalAccountAuthorizedUserJsonFields.Audience,
            GoogleExternalAccountAuthorizedUserJsonFields.RefreshToken,
            GoogleExternalAccountAuthorizedUserJsonFields.TokenUrl,
            GoogleExternalAccountAuthorizedUserJsonFields.ClientId,
            GoogleExternalAccountAuthorizedUserJsonFields.ClientSecret
            ];

    }

}
