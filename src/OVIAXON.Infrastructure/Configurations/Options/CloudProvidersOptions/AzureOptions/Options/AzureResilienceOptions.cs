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
    internal sealed class AzureResilienceOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Resilience;
        public bool EnableCircuitBreaker { get; init; } = true;
        public int CircuitBreakerFailureThreshold { get; init; } = 5;
        public TimeSpan CircuitBreakerSamplingWindow { get; init; } = TimeSpan.FromSeconds(30);
        public TimeSpan CircuitBreakerBreakDuration { get; init; } = TimeSpan.FromSeconds(30);
        public int CircuitBreakerMinimumThroughput { get; init; } = 10;

        public bool EnableRateLimiter { get; init; }
        public int RateLimiterPermitLimit { get; init; } = 100;
        public TimeSpan RateLimiterWindow { get; init; } = TimeSpan.FromSeconds(1);
        public int RateLimiterQueueLimit { get; init; }

        public bool EnableBulkhead { get; init; }
        public int BulkheadMaxParallelization { get; init; } = 50;
        public int BulkheadMaxQueuedActions { get; init; } = 100;
    

        public override string SectionKeyName => "ResilienceOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
