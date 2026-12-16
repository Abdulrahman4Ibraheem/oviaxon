
namespace OVIAXON.Infrastructure.Cloud.Amazon
{

    // ─────────────────────────────────────────────────────────────
    // AWS · Secret Version
    // ─────────────────────────────────────────────────────────────
    
    internal readonly record struct AwsSecretVersionName : ISecretsCloudResourceName
    {
        public string SecretId { get; }
        public string VersionStage { get; }
        public string? VersionId { get; }
        public string? Region { get; }
        public string? AccountId { get; }

        public static CloudProvider Provider { get; } =  CloudProvider.Amazon;

        // ═══ Constructor (unchanged logic; kept intact) ═════════════════════════
        public AwsSecretVersionName(
            string secretId,
            string versionStage = "AWSCURRENT",
            string? versionId = null,
            string? region = null,
            string? accountId = null)
        {
            SecretId = CommonResourceNamesValidators.RequireNonBlank(secretId, nameof(secretId));
            VersionStage = CommonResourceNamesValidators.RequireNonBlank(versionStage, nameof(versionStage));
            VersionId = string.IsNullOrWhiteSpace(versionId) ? null : versionId.Trim();

            var inputRegion = string.IsNullOrWhiteSpace(region) ? null : region.Trim();
            var inputAccountId = string.IsNullOrWhiteSpace(accountId) ? null : accountId.Trim();

            if (AwsResourceNameValidators.IsValidSecretsManagerArn(SecretId))
            {
                var parts = SecretId.Split(':', 6);
                var arnRegion = parts[3];
                var arnAccount = parts[4];

                if (inputRegion is not null &&
                    !string.Equals(inputRegion, arnRegion, StringComparison.Ordinal))
                    throw new ArgumentException(
                        $"Region '{inputRegion}' conflicts with ARN region '{arnRegion}'.", nameof(region));

                if (inputAccountId is not null &&
                    !string.Equals(inputAccountId, arnAccount, StringComparison.Ordinal))
                    throw new ArgumentException(
                        $"AccountId '{inputAccountId}' conflicts with ARN account '{arnAccount}'.", nameof(accountId));

                Region = arnRegion;
                AccountId = arnAccount;
            }
            else
            {
                if (!AwsResourceNameValidators.IsValidSecretName(SecretId))
                    throw new ArgumentException(
                        $"SecretId '{SecretId}' must be a valid secret name or Secrets Manager ARN.", nameof(secretId));

                if (inputRegion is not null && !AwsResourceNameValidators.IsValidRegion(inputRegion))
                    throw new ArgumentException($"Region '{inputRegion}' is not a valid AWS region.", nameof(region));

                if (inputAccountId is not null && !AwsResourceNameValidators.IsValidAccountId(inputAccountId))
                    throw new ArgumentException($"AccountId '{inputAccountId}' must be a 12-digit number.", nameof(accountId));

                Region = inputRegion;
                AccountId = inputAccountId;
            }

            if (!AwsResourceNameValidators.IsValidVersionStage(VersionStage))
                throw new ArgumentException(
                    $"VersionStage '{VersionStage}' is not a valid AWS version stage.", nameof(versionStage));

            if (VersionId is not null && !AwsResourceNameValidators.IsValidVersionId(VersionId))
                throw new ArgumentException($"VersionId '{VersionId}' must be a valid UUID.", nameof(versionId));
        }

        // ═══ ARN projection ═════════════════════════════════════════════════════
        public bool TryToArn(out string arn)
        {
            arn = string.Empty;
            if (AwsResourceNameValidators.IsValidSecretsManagerArn(SecretId))
            {
                arn = SecretId;
                return true;
            }

            if (string.IsNullOrEmpty(Region) || string.IsNullOrEmpty(AccountId)) 
                return false;
            if (!SecretId.Contains('-'))
                return false;

            var candidate = $"arn:aws:secretsmanager:{Region}:{AccountId}:secret:{SecretId}";
            if (AwsResourceNameValidators.IsValidSecretsManagerArn(candidate))
            {
                arn = candidate;
                return true;
            }
			arn = string.Empty;
			return false;
        }

        // ═══ ✨ NEW: Parent resource name (feature ported from Google) ══════════
        /// <summary>ARN scope that contains this secret: <c>arn:{partition}:secretsmanager:{region}:{account}</c>.</summary>
        public bool TryGetParentResourceName([NotNullWhen(true)] out string? parent)
        {
            parent = null;
            if (Region is null || AccountId is null)
                return false;

            var partition = GetPartition();
            parent = $"arn:{partition}:secretsmanager:{Region}:{AccountId}";
            return true;
        }

        public string ToParentResourceName()
            => TryGetParentResourceName(out var parent)
                ? parent
                : throw new InvalidOperationException(
                    "Cannot produce a parent resource name: Region and AccountId are required.");

        private string GetPartition()
        {
            if (SecretId.StartsWith("arn:", StringComparison.Ordinal))
            {
                var idx = SecretId.IndexOf(':', 4);
                if (idx > 4) return SecretId[4..idx];
            }
            return "aws";
        }

        // ═══ Projections (unified naming) ═══════════════════════════════════════
        public string ToCanonicalString() => TryToArn(out var arn) ? arn : SecretId;
        public string ToResourceName() => ToFullyQualifiedName();
        public string ToFullyQualifiedName() => TryToArn(out var arn)
            ? arn
            : throw new InvalidOperationException(
                "Cannot produce a fully qualified ARN: Region and AccountId are required.");

        // ═══ ✨ NEW: SecretReference projection ═════════════════════════════════
        public SecretReference ToSecretReference()
        {
            var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (!string.Equals(VersionStage, "AWSCURRENT", StringComparison.Ordinal))
                parameters["versionStage"] = VersionStage;
            if (!string.IsNullOrEmpty(VersionId))
                parameters["versionId"] = VersionId;

            string resource;
            if (TryToArn(out var arn))
            {
                resource = arn;   // ARN carries region+account
            }
            else
            {
                resource = SecretId;
                if (!string.IsNullOrEmpty(Region)) parameters["region"] = Region;
                if (!string.IsNullOrEmpty(AccountId)) parameters["accountId"] = AccountId;
            }

            return new SecretReference(SecretReferenceSchemes.AwsSecretsManager, resource, parameters);
        }

        // ═══ ✨ NEW: Parsing entry-points (unified with Google/Azure) ═══════════
        public static AwsSecretVersionName Parse(string resourceName)
            => AwsSecretVersionNameParser.TryParse(resourceName, out var v) && v.HasValue
                ? v.Value
                : throw new FormatException(
                    $"Invalid AWS Secret version resource name: '{resourceName}'.");

        public static bool TryParse(string? resourceName,
            [NotNullWhen(true)] out AwsSecretVersionName? value)
            => AwsSecretVersionNameParser.TryParse(resourceName, out value);

        // ═══ Convenience ctor (kept for back-compat) ════════════════════════════
        public static AwsSecretVersionName FromArn(
            string arn, string versionStage = "AWSCURRENT", string? versionId = null)
        {
            if (!AwsResourceNameValidators.IsValidSecretsManagerArn(arn))
                throw new ArgumentException($"'{arn}' is not a valid Secrets Manager ARN.", nameof(arn));
            return new AwsSecretVersionName(arn, versionStage, versionId);
        }

        // ═══ SecretReference → AWS (now delegates structural parsing to the parser) ═══
        public static AwsSecretVersionName ParseFromSecretReference(SecretReference reference)
        {

            ArgumentException.ThrowIfNullOrWhiteSpace(reference.Resource);

            if (!string.Equals(reference.Scheme,
                               SecretReferenceSchemes.AwsSecretsManager,
                               StringComparison.OrdinalIgnoreCase))
                throw new SecretReferenceFormatException(
                    $"Expected scheme '{SecretReferenceSchemes.AwsSecretsManager}' but got '{reference.Scheme}'.");

            var resource = reference.Resource.Trim();

            if (!AwsSecretVersionNameParser.TryParse(resource, out var baseName) || !baseName.HasValue)
                throw new SecretReferenceFormatException(
                    $"Invalid AWS Secrets Manager resource: '{resource}'. " +
                    "Expected a secret name or Secrets Manager ARN.");

            return new AwsSecretVersionName(
                baseName.Value.SecretId,
                reference["versionStage"] ?? "AWSCURRENT",
                reference["versionId"],
                reference["region"],
                reference["accountId"]);
        }

        public static bool TryParseFromSecretReference(SecretReference reference,
            [NotNullWhen(true)] out AwsSecretVersionName? value)
        {
            value = null;
            try { value = ParseFromSecretReference(reference); return true; }
            catch (SecretReferenceFormatException) { return false; }
            catch (ArgumentException) { return false; }
        }
        
    }

}
