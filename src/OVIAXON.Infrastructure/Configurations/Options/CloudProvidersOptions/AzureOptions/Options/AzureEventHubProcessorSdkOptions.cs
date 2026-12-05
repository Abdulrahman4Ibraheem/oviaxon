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
    /// <summary>Event Hubs SDK EventProcessorClientOptions projection.</summary>
    internal sealed class AzureEventHubProcessorSdkOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "ProcessorClientOptions";
        public int? CacheEventCount { get; init; }
        public string? Identifier { get; init; }
        public string? LoadBalancingStrategy { get; init; }
        public TimeSpan? LoadBalancingUpdateInterval { get; init; }
        public TimeSpan? MaximumWaitTime { get; init; }
        public TimeSpan? PartitionOwnershipExpirationInterval { get; init; }
        public int? PrefetchCount { get; init; }
        public long? PrefetchSizeInBytes { get; init; }
        public bool? TrackLastEnqueuedEventProperties { get; init; }
        public AzureEventHubsSdkRetryOptions RetryOptions { get; init; } = new();
        public string? RuntimeConnectionOptionsRegistrationKey { get; init; }
        protected override void InitializeChildren(string fullSectionName) =>
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
    }
}
