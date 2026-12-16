using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Amazon
{

    // ─────────────────────────────────────────────────────────────
    // AWS · Certificate (ACM has no versions in ARN)
    // ─────────────────────────────────────────────────────────────
    internal readonly record struct AwsCertificateName : ICertificatesCloudResourceName
    {
        public string CertificateIdOrGuidOrArn { get; }   // UUID or ARN
        public string? Region { get; }
        public string? AccountId { get; }

        public CloudProvider Provider => CloudProvider.Amazon;

        public AwsCertificateName(string certificateId, string? region = null, string? accountId = null)
        {

            CertificateIdOrGuidOrArn = CommonResourceNamesValidators.RequireNonBlank(certificateId, nameof(certificateId));
            Region = region?.Trim();
            AccountId = accountId?.Trim();

            if (!AwsResourceNameValidators.IsValidCertificateId(CertificateIdOrGuidOrArn)
                && !AwsResourceNameValidators.IsValidAcmArn(CertificateIdOrGuidOrArn))
                throw new ArgumentException(
                    $"CertificateIdOrGuidOrArn '{CertificateIdOrGuidOrArn}' must be a UUID or a valid ACM ARN.",
                    nameof(certificateId));

            if (Region is not null && !AwsResourceNameValidators.IsValidRegion(Region))
                throw new ArgumentException(
                    $"Region '{Region}' is not a valid AWS region.", nameof(region));

            if (AccountId is not null && !AwsResourceNameValidators.IsValidAccountId(AccountId))
                throw new ArgumentException(
                    $"AccountId '{AccountId}' must be a 12-digit number.", nameof(accountId));
        }

        public bool TryToArn(out string arn)
        {
            arn = string.Empty;
            if (AwsResourceNameValidators.IsValidAcmArn(CertificateIdOrGuidOrArn))
            {
                arn = CertificateIdOrGuidOrArn;
                return true;
            }

            if (string.IsNullOrEmpty(Region) || string.IsNullOrEmpty(AccountId))
                return false;

            arn = $"arn:aws:acm:{Region}:{AccountId}:certificate/{CertificateIdOrGuidOrArn}";
            return AwsResourceNameValidators.IsValidAcmArn(arn);
        }

        public string ToCanonicalString() =>
            TryToArn(out var arn) ? arn : CertificateIdOrGuidOrArn;

        public string ToFullyQualifiedName() =>
            TryToArn(out var arn)
                ? arn
                : throw new InvalidOperationException(
                    "Cannot produce a fully qualified ARN: Region and AccountId are required.");

        public static AwsCertificateName FromArn(string arn)
        {
            if (!AwsResourceNameValidators.IsValidAcmArn(arn))
                throw new ArgumentException($"'{arn}' is not a valid ACM ARN.", nameof(arn));

            var parts = arn.Split(':', 6);
            var id = parts[5].Substring("certificate/".Length);
            return new AwsCertificateName(id, parts[3], parts[4]);

        }

    }


}
