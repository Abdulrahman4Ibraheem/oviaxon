using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsResilienceOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Resilience;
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
    }
}