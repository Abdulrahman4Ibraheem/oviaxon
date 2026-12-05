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
    internal sealed class AzureServiceBusProcessorSdkOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "ProcessorOptions";
        public bool? AutoCompleteMessages { get; init; }
        public string? Identifier { get; init; }
        public TimeSpan? MaxAutoLockRenewalDuration { get; init; }
        public int? MaxConcurrentCalls { get; init; }
        public int? PrefetchCount { get; init; }
        public string? ReceiveMode { get; init; }
        public string? SubQueue { get; init; }
    }
}
