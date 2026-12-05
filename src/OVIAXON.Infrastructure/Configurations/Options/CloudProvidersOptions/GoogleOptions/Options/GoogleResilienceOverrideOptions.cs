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

    internal sealed class GoogleResilienceOverrideOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "ResilienceOverrideOptions";

        public GoogleCircuitBreakerOverrideOptions? CircuitBreakerOverrideOptions { get; set; }
        public GoogleRateLimiterOverrideOptions? RateLimiterOverrideOptions { get; set; }
        public GoogleConcurrencyLimiterOverrideOptions? ConcurrencyLimiterOverrideOptions { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            CircuitBreakerOverrideOptions?.Initialize($"{fullSectionName}:{nameof(CircuitBreakerOverrideOptions)}");
            RateLimiterOverrideOptions?.Initialize($"{fullSectionName}:{nameof(RateLimiterOverrideOptions)}");
            ConcurrencyLimiterOverrideOptions?.Initialize($"{fullSectionName}:{nameof(ConcurrencyLimiterOverrideOptions)}");
        }
    }

}
