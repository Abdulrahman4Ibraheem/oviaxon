using System.ComponentModel.DataAnnotations;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    // ==============================================================================================
    // Region: Root Options
    // ==============================================================================================

    internal sealed class AwsCloudOptions : OptionsNodeBase, IValidatableObject
    {
        public const string SectionName = AwsConfigurationPaths.Root;

        public bool Enabled { get; init; } = true;
        public string? Environment { get; init; }
        public string? ApplicationName { get; init; }
        public string? Region { get; init; }
        public string? AccountId { get; init; }
        public string? ServiceUrl { get; init; }

        public AwsDefaultsOptions DefaultsOptions { get; init; } = new();
        public AwsAuthenticationOptions AuthenticationOptions { get; init; } = new();
        public AwsRetryOptions RetryOptions { get; init; } = new();
        public AwsResilienceOptions ResilienceOptions { get; init; } = new();
        public AwsTimeoutsOptions TimeoutsOptions { get; init; } = new();
        public AwsDiagnosticsOptions DiagnosticsOptions { get; init; } = new();
        public AwsTelemetryOptions TelemetryOptions { get; init; } = new();
        public AwsNetworkOptions NetworkOptions { get; init; } = new();
        public AwsClientOptions ClientOptions { get; init; } = new();
        public AwsProxyOptions ProxyOptions { get; init; } = new();
        public AwsSecurityOptions SecurityOptions { get; init; } = new();
        public AwsFeatureFlagsOptions FeatureFlagsOptions { get; init; } = new();
        public AwsKillSwitchOptions KillSwitchOptions { get; init; } = new();
        public AwsValidationOptions ValidationOptions { get; init; } = new();



        // ============= Clients Managers ServicesManagers Options =============

        // 1 - SecretsManagerOptions Manager
        public AwsSecretsManagerOptions SecretsManagerOptions { get; init; } = new();

        // 2 - Keys Manager
        public AwsKmsManagerOptions KeysManagerOptions { get; init; } = new();

        // 3 - CertificatesManagerOptions Manager
        public AwsCertificatesManagerOptions CertificatesManagerOptions { get; init; } = new();
        //public AwsCertificateManagerPcaOptions CertificatesManagerPcaOptions { get; init; } = new();

        // 4 - System Configurations Manager
        public AwsSsmManagerOptions SsmManagerOptions { get; init; } = new();

        // 5 - Images Videos Bytes Files Manager
        public AwsS3ManagerOptions S3ManagerOptions { get; init; } = new();

        // 6 - Structures NoSql Documents Jsons Manager
        public AwsDynamodbManagerOptions DynamodbManagerOptions { get; init; } = new();

        // 7 - Queues Manager
        public AwsSqsManagerOptions SqsManagerOptions { get; init; } = new();

        // 8 - Events Subscriptions Notifications Manager
        public AwsSnsManagerOptions SnsManagerOptions { get; init; } = new();
        public AwsEventBridgeManagerOptions EventBridgeManagerOptions { get; init; } = new();

        // 9 - SecurityOptions Identity Manager
        public AwsStsManagerOptions StsManagerOptions { get; init; } = new();
        public AwsIamManagerOptions IamManagerOptions { get; init; } = new();
        public AwsWafV2ManagerOptions WafV2ManagerOptions { get; init; } = new();
        public AwsCloudWatchManagerOptions CloudWatchManagerOptions { get; init; } = new();

        // 10 - NetworkOptions ComputeManagerOptions Manager
        public AwsEc2ManagerOptions Ec2ManagerOptions { get; init; } = new();

        // 11 - App Control Resources Manager
        public AwsCloudFormationManagerOptions CloudFormationManagerOptions { get; init; } = new();
        public AwsResourceGroupsTaggingManagerOptions ResourceGroupsTaggingManagerOptions { get; init; } = new();





        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!Enabled) yield break;
            if (KillSwitchOptions.Enabled && KillSwitchOptions.EffectiveAt <= DateTimeOffset.UtcNow)
                yield return new ValidationResult(
                    $"{AwsConfigurationPaths.KillSwitch}:Enabled is true and EffectiveAt has passed.",
                    new[] { nameof(KillSwitchOptions) });
        }

    }

}
