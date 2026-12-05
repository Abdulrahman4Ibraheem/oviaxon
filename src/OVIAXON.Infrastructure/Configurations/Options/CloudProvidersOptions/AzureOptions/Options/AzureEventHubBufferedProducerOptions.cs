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
    internal sealed class AzureEventHubBufferedProducerOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "BufferedProducerOptions";
        public string? Identifier { get; init; }
        public bool? EnableIdempotentRetries { get; init; }
        public int? MaximumConcurrentSends { get; init; }
        public int? MaximumConcurrentSendsPerPartition { get; init; }
        public int? MaximumEventBufferLengthPerPartition { get; init; }
        public TimeSpan? MaximumWaitTime { get; init; }
        public AzureEventHubsSdkRetryOptions RetryOptions { get; init; } = new();
        public string? RuntimeConnectionOptionsRegistrationKey { get; init; }
        protected override void InitializeChildren(string fullSectionName) =>
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
    }
}
