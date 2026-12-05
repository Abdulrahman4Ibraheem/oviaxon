#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    internal sealed class AzureCloudOptions : OptionsNodeBase, IValidatableObject{
        public const string SectionName = AzureConfigurationPaths.Root;

        public bool Enabled { get; init; } = true;
        public string? Environment { get; init; }
        public string? ApplicationName { get; init; }
        public string? SubscriptionId { get; init; }
        public string? TenantId { get; init; }
        public string? Region { get; init; }
        public string? Location { get; init; }

        public AzureDefaultsOptions DefaultsOptions { get; init; } = new();
        public AzureAuthenticationOptions AuthenticationOptions { get; init; } = new();
        public AzureRetryOptions RetryOptions { get; init; } = new();
        public AzureResilienceOptions ResilienceOptions { get; init; } = new();
        public AzureTimeoutsOptions TimeoutsOptions { get; init; } = new();
        public AzureDiagnosticsOptions DiagnosticsOptions { get; init; } = new();
        public AzureTelemetryOptions TelemetryOptions { get; init; } = new();
        public AzureNetworkOptions NetworkOptions { get; init; } = new();
        public AzureClientOptions ClientOptions { get; init; } = new();
        public AzureSecurityOptions SecurityOptions { get; init; } = new();
        public AzureFeatureFlagsOptions FeatureFlagsOptions { get; init; } = new();
        public AzureKillSwitchOptions KillSwitchOptions { get; init; } = new();
        public AzureValidationOptions ValidationOptions { get; init; } = new();

        public AzureAppConfigurationOptions AppConfigurationOptions { get; init; } = new();



        // ============= Clients Managers ServicesManagers Options =============
        // *Jsut In Azure All Managers inside AZureKeyVault
        
        public AzureKeyVaultManagerOptions KeyVaultManagerOptions { get; init; } = new();

        // 1 - SecretsManagerOptions Manager
        //AzureKeyVaultManagerOptions.SecretsManagerOptions { get; init; } = new();

        // 2 - Keys Manager
        //AzureKeyVaultManagerOptions.KeysManagerOptions { get; init; } = new();

        // 3 - CertificatesManagerOptions Manager
        //AzureKeyVaultManagerOptions.CertificatesManagerOptions { get; init; } = new();

        // 4 - System Configurations Manager
        //AzureKeyVaultManagerOptions.SystemConfigurationsManagerOptions { get; init; } = new();

        // 5 - Images Videos Bytes Files Manager
        public AzureBlobManagerOptions BlobManagerOptions { get; init; } = new();
        public AzureBlobContainerManagerOptions BlobContainerManagerOptions { get; init; } = new();

        // 6 - Structures NoSql Documents Jsons Manager
        public AzureTableManagerOptions TableManagerOptions { get; init; } = new();
        public AzureTableServiceManagerOptions TableServiceManagerOptions { get; init; } = new();
        public AzureCosmosManagerOptions CosmosManagerOptions { get; init; } = new();

        // 7 - Queues Manager
        public AzureQueueManagerOptions QueueManagerOptions { get; init; } = new();
        public AzureQueueServiceManagerOptions QueueServiceManagerOptions { get; init; } = new();
        public AzureServiceBusManagerOptions ServiceBusManagerOptions { get; init; } = new();

        // 8 - Events Subscriptions Notifications Manager
        public AzureServiceBusAdministrationManagerOptions ServiceBusAdministrationManagerOptions { get; init; } = new();
        public AzureEventGridManagerOptions EventGridManagerOptions { get; init; } = new();
        public AzureEventGridSubscriptionManagerOptions EventGridSubscriptionManagerOptions { get; init; } = new();
        public AzureEventHubManagerOptions EventHubManagerOptions { get; init; } = new();

        // 9 - SecurityOptions Identity Manager
        public AzureGraphManagerOptions GraphManagerOptions { get; init; } = new();
        public AzureLogAnalyticsManagerOptions LogAnalyticsManagerOptions { get; init; } = new();
        public AzureSecurityCenterManagerOptions SecurityCenterManagerOptions { get; init; } = new();

        // 10 - NetworkOptions ComputeManagerOptions Manager
        public AzureNetworkManagerOptions NetworkManagerOptions { get; init; } = new();
        public AzureComputeManagerOptions ComputeManagerOptions { get; init; } = new();
        public AzureDnsManagerOptions DnsManagerOptions { get; init; } = new();
        // --- التوجيه الشبكي (Traffic & DNS Routing) ---
        public AzureTrafficManagerManagerOptions TrafficManagerManagerOptions { get; init; } = new();

        // --- إدارة الحاويات والحوسبة (Containers & ComputeManagerOptions) ---
        public AzureContainerAppsManagerOptions ContainerAppsManagerOptions { get; init; } = new();
        public AzureAksManagerOptions AksManagerOptions { get; init; } = new();

        // 11 - App Control Resources Manager
        public AzureResourceManagerOptions ResourceManagerOptions { get; init; } = new();



        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!Enabled) yield break;
            if (KillSwitchOptions.Enabled && KillSwitchOptions.EffectiveAt == DateTimeOffset.MinValue)
                yield return new ValidationResult(
                    $"KillSwitchOptions.EffectiveAt must be set when the kill switch is enabled.",
                    new[] { nameof(KillSwitchOptions) });
        }
        
    

        public override string SectionKeyName => "Azure";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(DefaultsOptions, fullSectionName, nameof(DefaultsOptions));
            InitializeChild(AuthenticationOptions, fullSectionName, nameof(AuthenticationOptions));
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
            InitializeChild(ResilienceOptions, fullSectionName, nameof(ResilienceOptions));
            InitializeChild(TimeoutsOptions, fullSectionName, nameof(TimeoutsOptions));
            InitializeChild(DiagnosticsOptions, fullSectionName, nameof(DiagnosticsOptions));
            InitializeChild(TelemetryOptions, fullSectionName, nameof(TelemetryOptions));
            InitializeChild(NetworkOptions, fullSectionName, nameof(NetworkOptions));
            InitializeChild(ClientOptions, fullSectionName, nameof(ClientOptions));
            InitializeChild(SecurityOptions, fullSectionName, nameof(SecurityOptions));
            InitializeChild(FeatureFlagsOptions, fullSectionName, nameof(FeatureFlagsOptions));
            InitializeChild(KillSwitchOptions, fullSectionName, nameof(KillSwitchOptions));
            InitializeChild(ValidationOptions, fullSectionName, nameof(ValidationOptions));
            InitializeChild(AppConfigurationOptions, fullSectionName, nameof(AppConfigurationOptions));
            InitializeChild(KeyVaultManagerOptions, fullSectionName, nameof(KeyVaultManagerOptions));
            InitializeChild(BlobManagerOptions, fullSectionName, nameof(BlobManagerOptions));
            InitializeChild(BlobContainerManagerOptions, fullSectionName, nameof(BlobContainerManagerOptions));
            InitializeChild(TableManagerOptions, fullSectionName, nameof(TableManagerOptions));
            InitializeChild(TableServiceManagerOptions, fullSectionName, nameof(TableServiceManagerOptions));
            InitializeChild(CosmosManagerOptions, fullSectionName, nameof(CosmosManagerOptions));
            InitializeChild(QueueManagerOptions, fullSectionName, nameof(QueueManagerOptions));
            InitializeChild(QueueServiceManagerOptions, fullSectionName, nameof(QueueServiceManagerOptions));
            InitializeChild(ServiceBusManagerOptions, fullSectionName, nameof(ServiceBusManagerOptions));
            InitializeChild(ServiceBusAdministrationManagerOptions, fullSectionName, nameof(ServiceBusAdministrationManagerOptions));
            InitializeChild(EventGridManagerOptions, fullSectionName, nameof(EventGridManagerOptions));
            InitializeChild(EventGridSubscriptionManagerOptions, fullSectionName, nameof(EventGridSubscriptionManagerOptions));
            InitializeChild(EventHubManagerOptions, fullSectionName, nameof(EventHubManagerOptions));
            InitializeChild(GraphManagerOptions, fullSectionName, nameof(GraphManagerOptions));
            InitializeChild(LogAnalyticsManagerOptions, fullSectionName, nameof(LogAnalyticsManagerOptions));
            InitializeChild(SecurityCenterManagerOptions, fullSectionName, nameof(SecurityCenterManagerOptions));
            InitializeChild(NetworkManagerOptions, fullSectionName, nameof(NetworkManagerOptions));
            InitializeChild(ComputeManagerOptions, fullSectionName, nameof(ComputeManagerOptions));
            InitializeChild(DnsManagerOptions, fullSectionName, nameof(DnsManagerOptions));
            InitializeChild(TrafficManagerManagerOptions, fullSectionName, nameof(TrafficManagerManagerOptions));
            InitializeChild(ContainerAppsManagerOptions, fullSectionName, nameof(ContainerAppsManagerOptions));
            InitializeChild(AksManagerOptions, fullSectionName, nameof(AksManagerOptions));
            InitializeChild(ResourceManagerOptions, fullSectionName, nameof(ResourceManagerOptions));
        }
    }
}
