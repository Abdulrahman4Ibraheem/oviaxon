using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Amazon
{
    
    /// <summary>
    /// Amazon KMS key reference. Accepts any of: key ID (UUID),
    /// KMS key ARN, KMS alias ARN, or alias name (alias/…).
    /// </summary>
    internal readonly record struct AwsKmsKeyName : IKeysCloudResourceName
    {
        public string KeyIdOrArnOrAlias { get; }
        public string? Region { get; }
        public string? AccountId { get; }

        public CloudProvider Provider => CloudProvider.Amazon;

        public AwsKmsKeyName(
            string keyIdOrArnOrAlias,
            string? region = null,
            string? accountId = null)
        {
            KeyIdOrArnOrAlias = CommonResourceNamesValidators.RequireNonBlank(
                keyIdOrArnOrAlias, nameof(keyIdOrArnOrAlias));
            Region = region?.Trim();
            AccountId = accountId?.Trim();

            var isKeyId = AwsResourceNameValidators.IsValidKmsKeyId(KeyIdOrArnOrAlias);
            var isAlias = AwsResourceNameValidators.IsValidKmsAliasName(KeyIdOrArnOrAlias);
            var isArn = AwsResourceNameValidators.IsValidKmsArn(KeyIdOrArnOrAlias);

            if (!isKeyId && !isAlias && !isArn)
                throw new ArgumentException(
                    $"'{KeyIdOrArnOrAlias}' is not a valid KMS key ID, alias name, or KMS ARN.",
                    nameof(keyIdOrArnOrAlias));

            if (Region is not null && !AwsResourceNameValidators.IsValidRegion(Region))
                throw new ArgumentException(
                    $"Region '{Region}' is not a valid AWS region.", nameof(region));

            if (AccountId is not null && !AwsResourceNameValidators.IsValidAccountId(AccountId))
                throw new ArgumentException(
                    $"AccountId '{AccountId}' must be a 12-digit number.", nameof(accountId));
        }

        /// <summary>
        /// Attempts to build a fully qualified KMS ARN.
        /// Succeeds only when the input is already an ARN, or when
        /// Region and AccountId are provided for a key ID or alias name.
        /// </summary>
        public bool TryToArn(out string arn)
        {
            arn = string.Empty;

            if (AwsResourceNameValidators.IsValidKmsArn(KeyIdOrArnOrAlias))
            {
                arn = KeyIdOrArnOrAlias;
                return true;
            }

            if (string.IsNullOrEmpty(Region) || string.IsNullOrEmpty(AccountId))
                return false;

            if (AwsResourceNameValidators.IsValidKmsAliasName(KeyIdOrArnOrAlias))
            {
                arn = $"arn:aws:kms:{Region}:{AccountId}:{KeyIdOrArnOrAlias}";
                return AwsResourceNameValidators.IsValidKmsAliasArn(arn);
            }

            if (AwsResourceNameValidators.IsValidKmsKeyId(KeyIdOrArnOrAlias))
            {
                arn = $"arn:aws:kms:{Region}:{AccountId}:key/{KeyIdOrArnOrAlias}";
                return AwsResourceNameValidators.IsValidKmsKeyArn(arn);
            }

            arn = string.Empty;
            return false;
        }

        public string ToCanonicalString() =>
            TryToArn(out var arn) ? arn : KeyIdOrArnOrAlias;

        public string ToFullyQualifiedName() =>
            TryToArn(out var arn)
                ? arn
                : throw new InvalidOperationException(
                    "Cannot produce a fully qualified ARN: Region and AccountId are required.");

        public static AwsKmsKeyName FromArn(string arn)
        {
            if (!AwsResourceNameValidators.IsValidKmsArn(arn))
                throw new ArgumentException($"'{arn}' is not a valid KMS ARN.", nameof(arn));

            var parts = arn.Split(':', 6);
            return new AwsKmsKeyName(parts[5], parts[3], parts[4]);

        }

    }

}
