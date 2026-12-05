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
    internal sealed class AzureCosmosClientTelemetryOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "CosmosClientTelemetryOptions";
        public bool? DisableDistributedTracing { get; init; }
        public bool? DisableSendingMetricsToService { get; init; }
        public bool? IsClientMetricsEnabled { get; init; }
        public string? QueryTextMode { get; init; }
        public AzureCosmosThresholdOptions CosmosThresholdOptions { get; init; } = new();
        public AzureCosmosNetworkMetricsOptions NetworkMetricsOptions { get; init; } = new();
        public AzureCosmosOperationMetricsOptions OperationMetricsOptions { get; init; } = new();
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(CosmosThresholdOptions, fullSectionName, nameof(CosmosThresholdOptions));
            InitializeChild(NetworkMetricsOptions, fullSectionName, nameof(NetworkMetricsOptions));
            InitializeChild(OperationMetricsOptions, fullSectionName, nameof(OperationMetricsOptions));
        }
    }
}
