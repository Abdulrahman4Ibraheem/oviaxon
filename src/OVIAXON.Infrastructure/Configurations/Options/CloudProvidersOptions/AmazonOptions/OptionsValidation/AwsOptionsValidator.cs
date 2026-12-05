using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Options Validator
    // ==============================================================================================

    /// <summary>
    /// Validates <see cref="AwsCloudOptions"/> using a fail-fast approach.
    /// Returns ALL validation errors rather than throwing on the first one.
    /// Only validates the ACTIVE credential source branch and enabled services.
    /// </summary>
    internal sealed class AwsOptionsValidator : IValidateOptions<AwsCloudOptions>
    {
        public ValidateOptionsResult Validate(string? name, AwsCloudOptions? options)
        {
            if (options is null)
                return ValidateOptionsResult.Fail($"{AwsConfigurationPaths.Root} options are required.");
            if (!options.Enabled)
                return ValidateOptionsResult.Success;

            var errors = new List<string>();

            ValidateRoot(options, errors);
            ValidateAuthentication(options, errors);

            ValidateStsManager(options.StsManagerOptions, errors);
            ValidateSecretsManager(options.SecretsManagerOptions, options, errors);
            ValidateSsmManager(options.SsmManagerOptions, options, errors);
            ValidateS3Manager(options.S3ManagerOptions, options, errors);
            ValidateKmsManager(options.KeysManagerOptions, options, errors);
            ValidateCertificatesManager(options.CertificatesManagerOptions, options, errors);
            ValidateDynamodbManager(options.DynamodbManagerOptions, options, errors);
            ValidateSqsManager(options.SqsManagerOptions, options, errors);
            ValidateSnsManager(options.SnsManagerOptions, options, errors);
            ValidateEventBridgeManager(options.EventBridgeManagerOptions, options, errors);
            ValidateIamManager(options.IamManagerOptions, errors);
            ValidateWafV2Manager(options.WafV2ManagerOptions, errors);
            ValidateCloudWatchManager(options.CloudWatchManagerOptions, errors);
            ValidateEc2Manager(options.Ec2ManagerOptions, options, errors);
            ValidateCloudFormationManager(options.CloudFormationManagerOptions, options, errors);
            ValidateResourceGroupsTaggingManager(options.ResourceGroupsTaggingManagerOptions, errors);

            ValidateRetry(options.RetryOptions, AwsConfigurationPaths.Retry, errors);
            ValidateResilience(options.ResilienceOptions, errors);
            ValidateTimeouts(options.TimeoutsOptions, errors);
            ValidateNetwork(options.NetworkOptions, AwsConfigurationPaths.Network, errors);
            ValidateClient(options.ClientOptions, AwsConfigurationPaths.Client, errors);
            ValidateProxy(options.ProxyOptions, errors);
            ValidateTelemetry(options.TelemetryOptions, errors);
            ValidateSecurity(options.SecurityOptions, errors);
            ValidateKillSwitch(options.KillSwitchOptions, errors);

            return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
        }

        private static void ValidateRoot(AwsCloudOptions options, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.Root;
            AwsValidationHelpers.ValidateRegionFormat(options.Region, $"{path}:Region", errors);
            AwsValidationHelpers.ValidateAccountId(options.AccountId, $"{path}:AccountId", errors);
            AwsValidationHelpers.ValidateRegionFormat(options.DefaultsOptions.Region, $"{AwsConfigurationPaths.Defaults}:Region", errors);
            AwsValidationHelpers.ValidateAccountId(options.DefaultsOptions.AccountId, $"{AwsConfigurationPaths.Defaults}:AccountId", errors);
        }

        private static void ValidateAuthentication(AwsCloudOptions options, ICollection<string> errors)
        {
            var auth = options.AuthenticationOptions;
            const string path = AwsConfigurationPaths.Authentication;

            AwsValidationHelpers.ValidateOptionalPositive(auth.AcquisitionTimeout, $"{path}:AcquisitionTimeout", errors);
            AwsValidationHelpers.ValidateOptionalPositive(auth.RefreshAhead, $"{path}:RefreshAhead", errors);

            switch (auth.Source)
            {
                case AwsCredentialSource.DefaultChain:
                    // No additional validation — chain handles it.
                    break;

                case AwsCredentialSource.AccessKey:
                    ValidateAccessKey(auth.AccessKeyOptions, errors);
                    break;

                case AwsCredentialSource.SharedProfile:
                case AwsCredentialSource.InstanceProfile:
                    ValidateProfile(auth.ProfileOptions, errors);
                    break;

                case AwsCredentialSource.WebIdentityEnvironment:
                case AwsCredentialSource.WebIdentityTokenFile:
                    ValidateWebIdentity(auth.WebIdentityOptions, errors);
                    break;

                case AwsCredentialSource.AssumeRole:
                    ValidateAssumeRole(auth.RoleOptions, errors);
                    break;

                case AwsCredentialSource.SsoProfile:
                    ValidateSsoProfile(auth.SsoProfileOptions, errors);
                    break;

                case AwsCredentialSource.Process:
                    ValidateProcessCredential(auth.ProcessOptions, errors);
                    break;

                default:
                    errors.Add($"{path}:Source contains unsupported value '{auth.Source}'.");
                    break;
            }
        }

        private static void ValidateAccessKey(AwsAccessKeyOptions options, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.AccessKey;
            AwsValidationHelpers.Require(options.AccessKeyId, $"{path}:AccessKeyId", errors);

            if (!string.IsNullOrWhiteSpace(options.AccessKeyId) &&
                (options.AccessKeyId.Length < 16 || options.AccessKeyId.Length > 128))
                errors.Add($"{path}:AccessKeyId length must be between 16 and 128 characters.");

            AwsValidationHelpers.RequireReference(options.AccessKeySecretReference, $"{path}:AccessKeySecretReference", errors);

            // Session token is optional, but if provided must be a valid reference.
            if (options.SessionTokenSecretReference is { Required: true } &&
                string.IsNullOrWhiteSpace(options.SessionTokenSecretReference.Reference))
                errors.Add($"{path}:SessionTokenSecretReference:Reference is required when Required is true.");
        }

        private static void ValidateProfile(AwsProfileOptions options, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.Profile;
            AwsValidationHelpers.Require(options.ProfileName, $"{path}:ProfileName", errors);

            if (!string.IsNullOrWhiteSpace(options.ProfilesLocation))
            {
                if (!File.Exists(options.ProfilesLocation))
                    errors.Add($"{path}:ProfilesLocation file does not exist.");
            }

            if (!options.UseSharedCredentialsFile && !options.UseSharedConfigFile)
                errors.Add($"{path} requires at least one of UseSharedCredentialsFile or UseSharedConfigFile to be true.");
        }

        private static void ValidateWebIdentity(AwsWebIdentityOptions options, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.WebIdentity;
            AwsValidationHelpers.Require(options.RoleArn, $"{path}:RoleArn", errors);
            AwsValidationHelpers.ValidateArn(options.RoleArn, $"{path}:RoleArn", errors);
            AwsValidationHelpers.Require(options.TokenFilePath, $"{path}:TokenFilePath", errors);

            if (!string.IsNullOrWhiteSpace(options.TokenFilePath))
            {
                if (options.RequireAbsoluteTokenFilePath && !Path.IsPathRooted(options.TokenFilePath))
                    errors.Add($"{path}:TokenFilePath must be an absolute path.");

                if (options.ValidateTokenFileExists)
                    AwsValidationHelpers.ValidateCredentialFile(
                        options.TokenFilePath, options.CredentialFileSecurityOptions, $"{path}:TokenFilePath", errors);
            }

            AwsValidationHelpers.ValidateRoleSessionDuration(options.DurationSeconds, $"{path}:DurationSeconds", errors);

            if (!string.IsNullOrWhiteSpace(options.RoleSessionName) && options.RoleSessionName.Length > 64)
                errors.Add($"{path}:RoleSessionName cannot exceed 64 characters.");

            if (!string.IsNullOrWhiteSpace(options.SessionPolicyJson) &&
                options.SessionPolicyArns.Count > 0)
                errors.Add($"{path}:SessionPolicyJson and SessionPolicyArns cannot both be set.");

            if (options.SessionPolicyArns.Count > 10)
                errors.Add($"{path}:SessionPolicyArns cannot exceed 10 entries.");
        }

        private static void ValidateAssumeRole(AwsRoleOptions options, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.Role;
            AwsValidationHelpers.Require(options.RoleArn, $"{path}:RoleArn", errors);
            AwsValidationHelpers.ValidateArn(options.RoleArn, $"{path}:RoleArn", errors);
            AwsValidationHelpers.ValidateRoleSessionDuration(options.DurationSeconds, $"{path}:DurationSeconds", errors);

            if (!string.IsNullOrWhiteSpace(options.RoleSessionName) && options.RoleSessionName.Length > 64)
                errors.Add($"{path}:RoleSessionName cannot exceed 64 characters.");

            if (!string.IsNullOrWhiteSpace(options.SessionPolicyJson) &&
                options.SessionPolicyArns.Count > 0)
                errors.Add($"{path}:SessionPolicyJson and SessionPolicyArns cannot both be set.");

            if (options.SessionPolicyArns.Count > 10)
                errors.Add($"{path}:SessionPolicyArns cannot exceed 10 entries.");
        }

        private static void ValidateSsoProfile(AwsSsoProfileOptions options, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.SsoProfile;
            AwsValidationHelpers.Require(options.ProfileName, $"{path}:ProfileName", errors);
            AwsValidationHelpers.Require(options.StartUrl, $"{path}:StartUrl", errors);
            AwsValidationHelpers.ValidateHttpsUri(options.StartUrl, $"{path}:StartUrl", errors);
            AwsValidationHelpers.ValidateRegionFormat(options.Region, $"{path}:Region", errors);
            AwsValidationHelpers.ValidateAccountId(options.AccountId, $"{path}:AccountId", errors);
            AwsValidationHelpers.Require(options.RoleName, $"{path}:RoleName", errors);
        }

        private static void ValidateProcessCredential(AwsProcessCredentialOptions options, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.Process;
            AwsValidationHelpers.Require(options.Command, $"{path}:Command", errors);
            AwsValidationHelpers.ValidateOptionalPositive(options.Timeout, $"{path}:Timeout", errors);
        }

        private static void ValidateStsManager(AwsStsManagerOptions options, ICollection<string> errors)
        {
            if (!options.Enabled) return;
            const string path = AwsConfigurationPaths.StsManager;
            AwsValidationHelpers.ValidateRegionFormat(options.Region, $"{path}:Region", errors);
            if (!string.IsNullOrWhiteSpace(options.Endpoint))
                AwsValidationHelpers.ValidateHttpsUri(options.Endpoint, $"{path}:ServiceEndpointOptions", errors);
            if (options.Duration is TimeSpan d && d <= TimeSpan.Zero)
                errors.Add($"{path}:Duration must be positive when specified.");
            if (options.MaxRetries < 0)
                errors.Add($"{path}:MaxRetries cannot be negative.");
        }

        private static void ValidateSecretsManager(AwsSecretsManagerOptions options, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!options.Enabled) return;
            const string path = AwsConfigurationPaths.SecretsManager;
            var region = options.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region))
                errors.Add($"{path}:Region is required (or set Cloud:AwsCredentialSourceOptions:Region).");
            else
                AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);

            ValidateServiceEndpoint(options.Endpoint, options.AllowCustomEndpoint, options.AllowedHosts, path, errors);
            AwsValidationHelpers.ValidateOptionalPositive(options.ReloadInterval, $"{path}:ReloadInterval", errors);
            AwsValidationHelpers.ValidatePositive(options.Timeout, $"{path}:Timeout", errors);

            if (options.MaxRetryAttempts < 0) errors.Add($"{path}:MaxRetryAttempts cannot be negative.");
            if (options.SecretRotationOptions.Enabled && options.SecretRotationOptions.RotationInterval <= TimeSpan.Zero)
                errors.Add($"{path}:SecretRotationOptions:RotationInterval must be positive when SecretRotationOptions.Enabled is true.");

            if (options.MultiRegionOptions.Enabled)
            {
                if (options.MultiRegionOptions.Regions.Count == 0)
                    errors.Add($"{path}:MultiRegionOptions:Regions cannot be empty when MultiRegionOptions is enabled.");
                foreach (var r in options.MultiRegionOptions.Regions)
                    AwsValidationHelpers.ValidateRegionFormat(r, $"{path}:MultiRegionOptions:Regions", errors);
                if (!string.IsNullOrWhiteSpace(options.MultiRegionOptions.PrimaryRegion) &&
                    !options.MultiRegionOptions.Regions.Contains(options.MultiRegionOptions.PrimaryRegion, StringComparer.OrdinalIgnoreCase))
                    errors.Add($"{path}:MultiRegionOptions:PrimaryRegion must be one of MultiRegionOptions:Regions.");
            }
        }

        private static void ValidateSsmManager(AwsSsmManagerOptions options, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!options.Enabled) return;
            const string path = AwsConfigurationPaths.SsmManager;
            var region = options.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region))
                errors.Add($"{path}:Region is required (or set Cloud:AwsCredentialSourceOptions:Region).");
            else
                AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);

            ValidateServiceEndpoint(options.Endpoint, options.AllowCustomEndpoint, options.AllowedHosts, path, errors);
            AwsValidationHelpers.ValidateOptionalPositive(options.ReloadInterval, $"{path}:ReloadInterval", errors);
        }

        private static void ValidateS3Manager(AwsS3ManagerOptions options, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!options.Enabled) return;
            const string path = AwsConfigurationPaths.S3Manager;
            var region = options.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region))
                errors.Add($"{path}:Region is required (or set Cloud:AwsCredentialSourceOptions:Region).");
            else
                AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);

            ValidateServiceEndpoint(options.Endpoint, options.AllowCustomEndpoint, options.AllowedHosts, path, errors);

            if (options.DefaultPresignedUrlExpiry is TimeSpan expiry)
            {
                if (expiry <= TimeSpan.Zero)
                    errors.Add($"{path}:DefaultPresignedUrlExpiry must be positive.");
                else if (expiry > TimeSpan.FromDays(AwsDefaults.MaxPresignedUrlExpiryDays))
                    errors.Add($"{path}:DefaultPresignedUrlExpiry cannot exceed {AwsDefaults.MaxPresignedUrlExpiryDays} days (AWS limit for SigV4).");
            }

            if (options.MultipartThresholdBytes < options.MultipartPartSizeBytes)
                errors.Add($"{path}:MultipartThresholdBytes must be >= MultipartPartSizeBytes.");

            if (options.MultipartPartSizeBytes < 5 * 1024 * 1024)
                errors.Add($"{path}:MultipartPartSizeBytes must be at least 5 MiB (AWS S3ManagerOptions minimum for multipart parts).");
        }

        private static void ValidateKmsManager(AwsKmsManagerOptions options, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!options.Enabled) return;
            const string path = AwsConfigurationPaths.KmsManager;
            var region = options.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region))
                errors.Add($"{path}:Region is required (or set Cloud:AwsCredentialSourceOptions:Region).");
            else
                AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);

            ValidateServiceEndpoint(options.Endpoint, options.AllowCustomEndpoint, options.AllowedHosts, path, errors);

            if (string.IsNullOrWhiteSpace(options.KeyId) && string.IsNullOrWhiteSpace(options.Alias))
                errors.Add($"{path}:Either KeyIdOrArnOrAlias or Alias must be provided.");

            if (!string.IsNullOrWhiteSpace(options.KeyId) && !string.IsNullOrWhiteSpace(options.Alias))
                errors.Add($"{path}:Only one of KeyIdOrArnOrAlias or Alias can be set at a time.");

            AwsValidationHelpers.ValidateKmsKeyId(options.KeyId, $"{path}:KeyIdOrArnOrAlias", errors);

            if (options.EnableKeyRotation && options.KeyRotationPeriod is TimeSpan p && p < TimeSpan.FromDays(90))
                errors.Add($"{path}:KeyRotationPeriod must be at least 90 days when rotation is enabled (AWS minimum).");
        }

        private static void ValidateCertificatesManager(AwsCertificatesManagerOptions options, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!options.Enabled) return;
            const string path = AwsConfigurationPaths.CertificatesManager;
            var region = options.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region))
                errors.Add($"{path}:Region is required (or set Cloud:AwsCredentialSourceOptions:Region).");
            else
                AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);

            ValidateServiceEndpoint(options.Endpoint, options.AllowCustomEndpoint, options.AllowedHosts, path, errors);

            if (string.IsNullOrWhiteSpace(options.CertificateArn))
                errors.Add($"{path}:CertificateArn is required when ACM is enabled.");

            AwsValidationHelpers.ValidateArn(options.CertificateArn, $"{path}:CertificateArn", errors);
        }

        // ==============================================================================================
        // Extensions for AwsOptionsValidator
        // Add methods + insert calls inside Validate(...) before ValidateRetry
        // ==============================================================================================

        private static void ValidateDynamodbManager(AwsDynamodbManagerOptions o, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":DynamodbManagerOptions";
            var region = o.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region)) errors.Add($"{path}:Region is required.");
            else AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);
            ValidateServiceEndpoint(o.Endpoint, o.AllowCustomEndpoint, o.AllowedHosts, path, errors);

            if (!o.UseOnDemandCapacity && (o.ProvisionedReadCapacity is null || o.ProvisionedWriteCapacity is null))
                errors.Add($"{path}:ProvisionedReadCapacity and ProvisionedWriteCapacity are required when UseOnDemandCapacity is false.");

            if (o.EnableStreams && string.IsNullOrWhiteSpace(o.StreamViewType))
                errors.Add($"{path}:StreamViewType is required when EnableStreams is true.");
        }

        private static void ValidateSqsManager(AwsSqsManagerOptions o, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":SqsManagerOptions";
            var region = o.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region)) errors.Add($"{path}:Region is required.");
            else AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);
            ValidateServiceEndpoint(o.Endpoint, o.AllowCustomEndpoint, o.AllowedHosts, path, errors);

            if (o.UseFifo && !string.IsNullOrWhiteSpace(o.DefaultQueueName) &&
                !o.DefaultQueueName.EndsWith(".fifo", StringComparison.OrdinalIgnoreCase))
                errors.Add($"{path}:DefaultQueueName must end with '.fifo' when UseFifo is true.");

            if (o.MaxReceiveMessages is < 1 or > 10)
                errors.Add($"{path}:MaxReceiveMessages must be between 1 and 10.");

            if (o.LongPollingWaitSeconds is < 0 or > 20)
                errors.Add($"{path}:LongPollingWaitSeconds must be between 0 and 20.");

            if (!string.IsNullOrWhiteSpace(o.DeadLetterQueueArn))
                AwsValidationHelpers.ValidateArn(o.DeadLetterQueueArn, $"{path}:DeadLetterQueueArn", errors);
        }

        private static void ValidateSnsManager(AwsSnsManagerOptions o, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":SnsManagerOptions";
            var region = o.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region)) errors.Add($"{path}:Region is required.");
            else AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);
            ValidateServiceEndpoint(o.Endpoint, o.AllowCustomEndpoint, o.AllowedHosts, path, errors);

            if (!string.IsNullOrWhiteSpace(o.DefaultTopicArn))
                AwsValidationHelpers.ValidateArn(o.DefaultTopicArn, $"{path}:DefaultTopicArn", errors);

            if (o.UseFifoTopic && !string.IsNullOrWhiteSpace(o.DefaultTopicName) &&
                !o.DefaultTopicName.EndsWith(".fifo", StringComparison.OrdinalIgnoreCase))
                errors.Add($"{path}:DefaultTopicName must end with '.fifo' when UseFifoTopic is true.");
        }

        private static void ValidateEventBridgeManager(AwsEventBridgeManagerOptions o, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":EventBridgeManagerOptions";
            var region = o.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region)) errors.Add($"{path}:Region is required.");
            else AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);
            ValidateServiceEndpoint(o.Endpoint, o.AllowCustomEndpoint, o.AllowedHosts, path, errors);
            if (o.EnableArchive && o.ArchiveRetention is null)
                errors.Add($"{path}:ArchiveRetention is required when EnableArchive is true.");
        }

        private static void ValidateIamManager(AwsIamManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":IamManagerOptions";
            if (o.MaxRoleSessionDurationSeconds is < 900 or > 43200)
                errors.Add($"{path}:MaxRoleSessionDurationSeconds must be between 900 and 43200.");
            if (o.EnablePermissionBoundary && string.IsNullOrWhiteSpace(o.PermissionBoundaryArn))
                errors.Add($"{path}:PermissionBoundaryArn is required when EnablePermissionBoundary is true.");
            if (!string.IsNullOrWhiteSpace(o.PermissionBoundaryArn))
                AwsValidationHelpers.ValidateArn(o.PermissionBoundaryArn, $"{path}:PermissionBoundaryArn", errors);
        }

        private static void ValidateWafV2Manager(AwsWafV2ManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":WafV2ManagerOptions";
            if (o.EnableLogging && string.IsNullOrWhiteSpace(o.LogDestinationArn))
                errors.Add($"{path}:LogDestinationArn is required when EnableLogging is true.");
            if (o.EnableRateLimiting && o.RateLimit <= 0)
                errors.Add($"{path}:RateLimit must be positive when EnableRateLimiting is true.");
            var scope = o.DefaultScope?.ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(scope) && scope != "CLOUDFRONT" && scope != "REGIONAL")
                errors.Add($"{path}:DefaultScope must be 'CLOUDFRONT' or 'REGIONAL'.");
        }

        private static void ValidateCloudWatchManager(AwsCloudWatchManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":CloudWatchManagerOptions";
            if (o.LogRetentionDays is < 1 or > 3653)
                errors.Add($"{path}:LogRetentionDays must be between 1 and 3653.");
        }

        private static void ValidateEc2Manager(AwsEc2ManagerOptions o, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":Ec2ManagerOptions";
            var region = o.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region)) errors.Add($"{path}:Region is required.");
            else AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);
            ValidateServiceEndpoint(o.Endpoint, o.AllowCustomEndpoint, o.AllowedHosts, path, errors);
        }

        private static void ValidateCloudFormationManager(AwsCloudFormationManagerOptions o, AwsCloudOptions root, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":CloudFormationManagerOptions";
            var region = o.Region ?? root.Region ?? root.DefaultsOptions.Region;
            if (string.IsNullOrWhiteSpace(region)) errors.Add($"{path}:Region is required.");
            else AwsValidationHelpers.ValidateRegionFormat(region, $"{path}:Region", errors);
            ValidateServiceEndpoint(o.Endpoint, o.AllowCustomEndpoint, o.AllowedHosts, path, errors);
            if (o.TimeoutMinutes is < 1 or > 1440)
                errors.Add($"{path}:TimeoutMinutes must be between 1 and 1440.");
        }

        private static void ValidateResourceGroupsTaggingManager(AwsResourceGroupsTaggingManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AwsConfigurationPaths.Root + ":ResourceGroupsTaggingManagerOptions";
            foreach (var kv in o.RequiredTags)
                if (string.IsNullOrWhiteSpace(kv.Key) || string.IsNullOrWhiteSpace(kv.Value))
                    errors.Add($"{path}:RequiredTags contains an empty key or value.");
        }

        
        private static void ValidateServiceEndpoint(
            string? endpoint, bool allowCustomEndpoint, IReadOnlySet<string> allowedHosts,
            string path, ICollection<string> errors)
        {
            if (allowCustomEndpoint)
            {
                AwsValidationHelpers.ValidateHostOnly(endpoint, $"{path}:ServiceEndpointOptions", errors);
                if (!string.IsNullOrWhiteSpace(endpoint) &&
                    allowedHosts.Count > 0 &&
                    !allowedHosts.Contains(endpoint))
                    errors.Add($"{path}:ServiceEndpointOptions '{endpoint}' is not in the allowed hosts list.");
            }
            else if (!string.IsNullOrWhiteSpace(endpoint))
            {
                errors.Add($"{path}:ServiceEndpointOptions cannot be specified when AllowCustomEndpoint is false.");
            }
        }

        private static void ValidateRetry(AwsRetryOptions retry, string path, ICollection<string> errors)
        {
            AwsValidationHelpers.ValidateRetry(retry, path, errors);
            AwsValidationHelpers.ValidatePositive(retry.InitialBackoff, $"{path}:InitialDelay", errors);
            AwsValidationHelpers.ValidatePositive(retry.MaxBackoff, $"{path}:MaxDelay", errors);
            if (retry.MaxBackoff < retry.InitialBackoff)
                errors.Add($"{path}:MaxDelay must be >= InitialDelay.");
            if (retry.BackoffFactor < 1.0)
                errors.Add($"{path}:BackoffFactor must be >= 1.0.");
            if (retry.JitterFactor < 0 || retry.JitterFactor > 1)
                errors.Add($"{path}:JitterFactor must be within [0,1].");
            if (retry.MaxErrorRetry is int mer && mer < 0)
                errors.Add($"{path}:MaxErrorRetry cannot be negative.");
        }

        private static void ValidateResilience(AwsResilienceOptions r, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.Resilience;
            if (r.CircuitBreakerFailureThreshold <= 0) errors.Add($"{path}:CircuitBreakerFailureThreshold must be positive.");
            if (r.CircuitBreakerMinimumThroughput < 0) errors.Add($"{path}:CircuitBreakerMinimumThroughput cannot be negative.");
            if (r.CircuitBreakerSamplingWindow <= TimeSpan.Zero) errors.Add($"{path}:CircuitBreakerSamplingWindow must be positive.");
            if (r.CircuitBreakerBreakDuration <= TimeSpan.Zero) errors.Add($"{path}:CircuitBreakerBreakDuration must be positive.");
            if (r.RateLimiterPermitLimit <= 0) errors.Add($"{path}:RateLimiterPermitLimit must be positive.");
            if (r.RateLimiterWindow <= TimeSpan.Zero) errors.Add($"{path}:RateLimiterWindow must be positive.");
            if (r.RateLimiterQueueLimit < 0) errors.Add($"{path}:RateLimiterQueueLimit cannot be negative.");
            if (r.BulkheadMaxParallelization <= 0) errors.Add($"{path}:BulkheadMaxParallelization must be positive.");
            if (r.BulkheadMaxQueuedActions < 0) errors.Add($"{path}:BulkheadMaxQueuedActions cannot be negative.");
        }

        private static void ValidateTimeouts(AwsTimeoutsOptions t, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.Timeouts;
            AwsValidationHelpers.ValidatePositive(t.DefaultRequestTimeout, $"{path}:DefaultRequestTimeout", errors);
            AwsValidationHelpers.ValidatePositive(t.ReadWriteTimeout, $"{path}:ReadWriteTimeout", errors);
            AwsValidationHelpers.ValidatePositive(t.CredentialAcquisitionTimeout, $"{path}:CredentialAcquisitionTimeout", errors);
            AwsValidationHelpers.ValidatePositive(t.HealthCheckTimeout, $"{path}:HealthCheckTimeout", errors);
            AwsValidationHelpers.ValidatePositive(t.ShutdownGracePeriod, $"{path}:ShutdownGracePeriod", errors);
        }

        private static void ValidateNetwork(AwsNetworkOptions network, string path, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(network);
            if (!string.IsNullOrWhiteSpace(network.Endpoint))
                AwsValidationHelpers.ValidateHostOnly(network.Endpoint, $"{path}:ServiceEndpointOptions", errors);
            AwsValidationHelpers.ValidateOptionalPositive(network.TcpKeepAliveTime, $"{path}:TcpKeepAliveTime", errors);
            AwsValidationHelpers.ValidateOptionalPositive(network.DnsTimeout, $"{path}:DnsTimeout", errors);
            if (network.UseVpcEndpoint && string.IsNullOrWhiteSpace(network.VpcEndpointId))
                errors.Add($"{path}:VpcEndpointId is required when UseVpcEndpoint is true.");
        }

        private static void ValidateClient(AwsClientOptions client, string path, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(client);
            if (!string.IsNullOrWhiteSpace(client.Endpoint))
                AwsValidationHelpers.ValidateHostOnly(client.Endpoint, $"{path}:ServiceEndpointOptions", errors);
            if (!string.IsNullOrWhiteSpace(client.Partition))
            {
                var validPartitions = new[] { "aws", "aws-cn", "aws-us-gov", "aws-iso", "aws-iso-b" };
                if (Array.IndexOf(validPartitions, client.Partition) < 0)
                    errors.Add($"{path}:Partition must be one of: {string.Join(", ", validPartitions)}.");
            }
        }

        private static void ValidateProxy(AwsProxyOptions proxy, ICollection<string> errors)
        {
            if (!proxy.Enabled) return;
            const string path = AwsConfigurationPaths.Proxy;
            AwsValidationHelpers.Require(proxy.Host, $"{path}:Host", errors);
            if (proxy.Port is int p && (p < 1 || p > 65535))
                errors.Add($"{path}:Port must be between 1 and 65535.");
            if (!string.IsNullOrWhiteSpace(proxy.Username) && !proxy.UseDefaultCredentials)
                AwsValidationHelpers.RequireReference(proxy.PasswordSecretReference, $"{path}:PasswordSecretReference", errors);
        }

        private static void ValidateTelemetry(AwsTelemetryOptions t, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.Telemetry;
            if (t.SamplingStrategy == AwsSamplingStrategy.TraceIdRatio &&
                (t.SamplingRatio < 0 || t.SamplingRatio > 1))
                errors.Add($"{path}:SamplingRatio must be within [0,1] when SamplingStrategy is TraceIdRatio.");
        }

        private static void ValidateSecurity(AwsSecurityOptions s, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.Security;
            foreach (var port in s.EndpointsOptions.AllowedPorts)
                if (port < 1 || port > 65535)
                    errors.Add($"{path}:EndpointsOptions:AllowedPorts contains invalid port {port}.");

            if (s.ImdsHopLimit < 1 || s.ImdsHopLimit > 64)
                errors.Add($"{path}:ImdsHopLimit must be between 1 and 64.");
        }

        private static void ValidateKillSwitch(AwsKillSwitchOptions k, ICollection<string> errors)
        {
            const string path = AwsConfigurationPaths.KillSwitch;
            if (k.Enabled && k.EffectiveAt == DateTimeOffset.MinValue)
                errors.Add($"{path}:EffectiveAt must be set when KillSwitchOptions is Enabled.");
        }
    }

}