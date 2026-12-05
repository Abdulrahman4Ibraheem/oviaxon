#nullable enable

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Binary;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal sealed class GoogleResilienceOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Resilience;

        public override string SectionKeyName => "ResilienceOptions";

        public GoogleCircuitBreakerOptions CircuitBreakerOptions { get; set; } = new();
        public GoogleRateLimiterOptions RateLimiterOptions { get; set; } = new();
        public GoogleConcurrencyLimiterOptions ConcurrencyLimiterOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            CircuitBreakerOptions.Initialize($"{fullSectionName}:{nameof(CircuitBreakerOptions)}");
            RateLimiterOptions.Initialize($"{fullSectionName}:{nameof(RateLimiterOptions)}");
            ConcurrencyLimiterOptions.Initialize($"{fullSectionName}:{nameof(ConcurrencyLimiterOptions)}");
        }
    }

}
