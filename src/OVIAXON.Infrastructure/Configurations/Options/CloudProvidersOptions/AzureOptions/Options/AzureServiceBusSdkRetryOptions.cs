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
    internal sealed class AzureServiceBusSdkRetryOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "RetryOptions";
        public TimeSpan? Delay { get; init; }
        public TimeSpan? MaxDelay { get; init; }
        public int? MaxRetries { get; init; }
        public string? Mode { get; init; } // Official ServiceBusRetryMode names: Exponential or Fixed.
        public TimeSpan? TryTimeout { get; init; }
        /// <summary>CustomRetryPolicy is a runtime SDK object; register it in code.</summary>
        public string? CustomRetryPolicyRegistrationKey { get; init; }
    }
}
