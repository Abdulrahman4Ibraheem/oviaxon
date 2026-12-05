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
    internal sealed class AzureEventHubManagerOptions : OptionsNodeBase {

        public AzureEventHubSdkProducerClientOptions ProducerClientOptions { get; init; } = new();
        public AzureEventHubBufferedProducerOptions BufferedProducerOptions { get; init; } = new();
        public AzureEventHubProcessorSdkOptions ProcessorClientOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.Root + ":EventHubManagerOptions";

        public bool Enabled { get; init; }
        public string? FullyQualifiedNamespace { get; init; }
        public string? EventHubName { get; init; }
        public string? ConsumerGroup { get; init; } = "$Default";
        public string? ConnectionStringSecretReference { get; init; }
        public bool UseManagedIdentity { get; init; } = true;
        public int MaxBatchSizeBytes { get; init; } = 1024 * 1024;
        [Obsolete("Configure the EventProcessorClient/processor through its own SDK-specific options.")]
        public int PrefetchCount { get; init; } = 300;
        public bool EnablePartitionedProducer { get; init; } = true;
        public bool EnableCheckpointStore { get; init; } = true;
        public string? CheckpointStoreBlobContainer { get; init; }
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "EventHubManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(ProducerClientOptions, fullSectionName, nameof(ProducerClientOptions));
            InitializeChild(BufferedProducerOptions, fullSectionName, nameof(BufferedProducerOptions));
            InitializeChild(ProcessorClientOptions, fullSectionName, nameof(ProcessorClientOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
