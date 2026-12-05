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
    internal sealed class AzureEventHubsSdkRetryOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "RetryOptions";
        public TimeSpan? Delay { get; init; }
        public TimeSpan? MaximumDelay { get; init; }
        public int? MaximumRetries { get; init; }
        public string? Mode { get; init; } // Official EventHubsRetryMode names: Exponential or Fixed.
        public TimeSpan? TryTimeout { get; init; }
        /// <summary>EventHubsRetryPolicy is runtime-only and must be injected by code.</summary>
        public string? CustomRetryPolicyRegistrationKey { get; init; }
    }
}
