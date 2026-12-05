using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Configuration Paths
    // ==============================================================================================

    public static class AwsConfigurationPaths
    {
        public const string Root = "Cloud:AwsCredentialSourceOptions";

        public const string Defaults = Root + ":DefaultsOptions";
        public const string Authentication = Root + ":AuthenticationOptions";

        public const string AccessKey = Authentication + ":AccessKeyOptions";
        public const string Profile = Authentication + ":ProfileOptions";
        public const string WebIdentity = Authentication + ":WebIdentityOptions";
        public const string Role = Authentication + ":RoleOptions";
        public const string SsoProfile = Authentication + ":SsoProfileOptions";
        public const string Process = Authentication + ":ProcessOptions";

        public const string StsManager = Root + ":StsManagerOptions";
        public const string SecretsManager = Root + ":SecretsManagerOptions";
        public const string SsmManager = Root + ":SsmManagerOptions";
        public const string S3Manager = Root + ":S3ManagerOptions";
        public const string KmsManager = Root + ":KeysManagerOptions";
        public const string CertificatesManager = Root + ":CertificatesManagerOptions";
        public const string DynamodbManager = Root + ":DynamodbManagerOptions";
        public const string SqsManager = Root + ":SqsManagerOptions";
        public const string SnsManager = Root + ":SnsManagerOptions";
        public const string EventBridgeManager = Root + ":EventBridgeManagerOptions";
        public const string IamManager = Root + ":IamManagerOptions";
        public const string WafV2Manager = Root + ":WafV2ManagerOptions";
        public const string CloudWatchManager = Root + ":CloudWatchManagerOptions";
        public const string Ec2Manager = Root + ":Ec2ManagerOptions";
        public const string CloudFormationManager = Root + ":CloudFormationManagerOptions";
        public const string ResourceGroupsTaggingManager = Root + ":ResourceGroupsTaggingManagerOptions";

        public const string Retry = Root + ":RetryOptions";
        public const string Resilience = Root + ":ResilienceOptions";
        public const string Timeouts = Root + ":TimeoutsOptions";
        public const string Diagnostics = Root + ":DiagnosticsOptions";
        public const string Telemetry = Root + ":TelemetryOptions";
        public const string Network = Root + ":NetworkOptions";
        public const string Client = Root + ":ClientOptions";
        public const string Proxy = Root + ":ProxyOptions";
        public const string Security = Root + ":SecurityOptions";
        public const string Features = Root + ":FeatureFlagsOptions";
        public const string KillSwitch = Root + ":KillSwitchOptions";
        public const string Validation = Root + ":ValidationOptions";
    }
}