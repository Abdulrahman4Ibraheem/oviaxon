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
    internal sealed class AzureServiceBusSessionProcessorSdkOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SessionProcessorOptions";
        public bool? AutoCompleteMessages { get; init; }
        public string? Identifier { get; init; }
        public TimeSpan? MaxAutoLockRenewalDuration { get; init; }
        public int? MaxConcurrentCallsPerSession { get; init; }
        public int? MaxConcurrentSessions { get; init; }
        public TimeSpan? SessionIdleTimeout { get; init; }
        public int? PrefetchCount { get; init; }
        public string? ReceiveMode { get; init; }
        public IReadOnlyList<string> SessionIds { get; init; } = Array.Empty<string>();
    }
}
