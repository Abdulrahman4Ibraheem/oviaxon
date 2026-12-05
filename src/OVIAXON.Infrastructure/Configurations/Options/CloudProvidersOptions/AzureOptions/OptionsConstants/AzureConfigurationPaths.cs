using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{

    // --- AzureConfigurationPaths.cs ---
    public static class AzureConfigurationPaths
    {
        public const string Root = "Cloud:Azure";
        public const string Defaults = Root + ":DefaultsOptions";
        public const string Authentication = Root + ":AuthenticationOptions";
        public const string Authority = Authentication + ":AuthorityOptions";
        public const string ManagedIdentity = Authentication + ":ManagedIdentityOptions";
        public const string ClientSecret = Authentication + ":ClientSecretOptions";
        public const string ClientCertificate = Authentication + ":ClientCertificateOptions";
        public const string ClientAssertion = Authentication + ":ClientAssertionOptions";
        public const string WorkloadIdentity = Authentication + ":WorkloadIdentityOptions";
        public const string Pipelines = Authentication + ":PipelinesOptions";
        public const string DeviceCode = Authentication + ":DeviceCodeOptions";
        public const string InteractiveBrowser = Authentication + ":InteractiveBrowserOptions";


        public const string AppConfiguration = Root + ":AppConfigurationOptions";
        public const string KeyVaultManager = Root + ":KeyVaultManagerOptions";
        public const string BlobManager = Root + ":BlobManagerOptions";
        public const string BlobContainerManager = Root + ":BlobContainerManagerOptions";
        public const string TableManager = Root + ":TableManagerOptions";
        public const string TableServiceManager = Root + ":TableServiceManagerOptions";
        public const string CosmosManager = Root + ":CosmosManagerOptions";
        public const string QueueManager = Root + ":QueueManagerOptions";
        public const string QueueServiceManager = Root + ":QueueServiceManagerOptions";
        public const string ServiceBusManager = Root + ":ServiceBusManagerOptions";
        public const string ServiceBusAdministrationManager = Root + ":ServiceBusAdministrationManagerOptions";
        public const string EventGridManager = Root + ":EventGridManagerOptions";
        public const string EventGridSubscriptionManager = Root + ":EventGridSubscriptionManagerOptions";
        public const string EventHubManager = Root + ":EventHubManagerOptions";
        public const string GraphManager = Root + ":GraphManagerOptions";
        public const string LogAnalyticsManager = Root + ":LogAnalyticsManagerOptions";
        public const string SecurityCenterManager = Root + ":SecurityCenterManagerOptions";
        public const string NetworkManager = Root + ":NetworkManagerOptions";
        public const string ComputeManager = Root + ":ComputeManagerOptions";
        public const string DnsManager = Root + ":DnsManagerOptions";
        public const string TrafficManager = Root + ":TrafficManagerManagerOptions";
        public const string ContainerAppsManager = Root + ":ContainerAppsManagerOptions";
        public const string AksManager = Root + ":AksManagerOptions";
        public const string ResourceManager = Root + ":ResourceManagerOptions";

        public const string Retry = Root + ":RetryOptions";
        public const string Resilience = Root + ":ResilienceOptions";
        public const string Timeouts = Root + ":TimeoutsOptions";
        public const string Diagnostics = Root + ":DiagnosticsOptions";
        public const string Telemetry = Root + ":TelemetryOptions";
        public const string Network = Root + ":NetworkOptions";
        public const string Client = Root + ":ClientOptions";
        public const string Security = Root + ":SecurityOptions";
        public const string Features = Root + ":FeatureFlagsOptions";
        public const string KillSwitch = Root + ":KillSwitchOptions";
        public const string Validation = Root + ":ValidationOptions";
    }

}
