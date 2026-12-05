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
    internal sealed class AzureServiceBusManagerOptions : OptionsNodeBase {

        public AzureServiceBusSdkClientOptions ServiceBusClientOptions { get; init; } = new();
        public AzureServiceBusProcessorSdkOptions ProcessorOptions { get; init; } = new();
        public AzureServiceBusSessionProcessorSdkOptions SessionProcessorOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.Root + ":ServiceBusManagerOptions";

        public bool Enabled { get; init; }
        public string? FullyQualifiedNamespace { get; init; }  // {ns}.servicebus.windows.net
        public string? ConnectionStringSecretReference { get; init; }
        public string? DefaultQueue { get; init; }
        public string? DefaultTopic { get; init; }
        public string? DefaultSubscription { get; init; }
        public bool UseManagedIdentity { get; init; } = true;
        [Obsolete("Use ProcessorOptions.MaxConcurrentCalls.")]
        public int MaxConcurrentCalls { get; init; } = 16;
        [Obsolete("Use ProcessorOptions.PrefetchCount.")]
        public int PrefetchCount { get; init; } = 0;
        [Obsolete("Use ProcessorOptions.AutoCompleteMessages.")]
        public bool AutoCompleteMessages { get; init; } = true;
        [Obsolete("Use ProcessorOptions.MaxAutoLockRenewalDuration.")]
        public TimeSpan? MaxAutoLockRenewalDuration { get; init; } = TimeSpan.FromMinutes(5);
        public bool EnableSessions { get; init; }
        [Obsolete("Dead-letter settlement is a message-handler policy, not ServiceBusProcessorOptions.")]
        public bool EnableDeadLettering { get; init; } = true;
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
        public AzureRetryOptions RetryOptions { get; init; } = new();
    

        public override string SectionKeyName => "ServiceBusManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(ServiceBusClientOptions, fullSectionName, nameof(ServiceBusClientOptions));
            InitializeChild(ProcessorOptions, fullSectionName, nameof(ProcessorOptions));
            InitializeChild(SessionProcessorOptions, fullSectionName, nameof(SessionProcessorOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
        }
    }
}
