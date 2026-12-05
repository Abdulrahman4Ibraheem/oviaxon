#nullable enable

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Binary;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    public static class GoogleConfigurationPaths
    {
        public const string Root = "Cloud:GoogleCloud";
        public const string RootPathOverrideKey = "Cloud:GoogleCloud:RootPath";
        public const string Defaults = Root + ":DefaultsOptions";
        public const string Authentication = Root + ":AuthenticationOptions";
        public const string Client = Root + ":ClientOptions";
        public const string Network = Root + ":NetworkOptions";
        public const string Security = Root + ":SecurityOptions";
        public const string Retry = Root + ":RetryOptions";
        public const string Resilience = Root + ":ResilienceOptions";
        public const string Timeouts = Root + ":TimeoutsOptions";
        public const string Diagnostics = Root + ":DiagnosticsOptions";
        public const string Telemetry = Root + ":TelemetryOptions";
        public const string Quota = Root + ":QuotaOptions";
        public const string KillSwitch = Root + ":KillSwitchOptions";
        public const string Validation = Root + ":ValidationOptions";
        public const string Services = Root + ":ServicesManagers";

        public const string ServiceAccount = Authentication + ":ServiceAccountOptions";
        public const string ExternalAccount = Authentication + ":ExternalAccountOptions";
        public const string StsEndpoint = ExternalAccount + ":StsEndpointOptions";
        public const string AwsCredentialSource = ExternalAccount + ":AwsCredentialSourceOptions";
        public const string ExternalAccountSecurity = ExternalAccount + ":ExternalAccountSecurityOptions";
        // ----------------------------------------------
        public const string ExternalAccountAuthorizedUser = Authentication + ":ExternalAccountAuthorizedUserOptions";
        public const string ImpersonatedServiceAccount = Authentication + ":ImpersonatedServiceAccountOptions";
        public const string AuthorizedUser = Authentication + ":AuthorizedUserOptions";
        public const string ComputeEngine = Authentication + ":ComputeEngineOptions";
        public const string AccessToken = Authentication + ":AccessTokenOptions";
        public const string DomainWideDelegation = Authentication + ":DomainWideDelegationOptions";


        public const string SecretsManager = Services + ":SecretsManagerOptions";
        public const string ParameterManager = Services + ":ParameterManagerOptions";
        public const string KeysManager = Services + ":KeysManagerOptions";
        public const string CertificatesManager = Services + ":CertificatesManagerOptions";
        public const string StorageManager = Services + ":StorageManagerOptions";
        public const string FirestoreManager = Services + ":FirestoreManagerOptions";
        public const string DatastoreManager = Services + ":DatastoreManagerOptions";
        public const string CloudTasksManager = Services + ":CloudTasksManagerOptions";
        public const string PubSubManager = Services + ":PubSubManagerOptions";
        public const string IamCredentialsManager = Services + ":IamCredentialsManagerOptions";
        public const string SecurityCommandCenterManager = Services + ":SecurityCommandCenterManagerOptions";
        public const string MonitoringManager = Services + ":MonitoringManagerOptions";
        public const string ComputeManager = Services + ":ComputeManagerOptions";
        public const string NetworksManager = Services + ":NetworksManagerOptions";
        public const string ResourceManager = Services + ":ResourceManagerOptions";

    }

}
