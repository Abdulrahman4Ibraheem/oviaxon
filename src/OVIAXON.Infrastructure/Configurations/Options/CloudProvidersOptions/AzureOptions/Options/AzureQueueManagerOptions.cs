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
    internal sealed class AzureQueueManagerOptions : OptionsNodeBase {

        public AzureQueueSdkClientOptions QueueClientOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.Root + ":QueueManagerOptions";
        public bool Enabled { get; init; }
        public string? ServiceUri { get; init; }
        public string? QueueName { get; init; }
        public string? ConnectionStringSecretReference { get; init; }
        public TimeSpan? MessageTimeToLive { get; init; }
        public TimeSpan? VisibilityTimeout { get; init; } = TimeSpan.FromSeconds(30);
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "QueueManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(QueueClientOptions, fullSectionName, nameof(QueueClientOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
