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

    internal abstract class GoogleServiceOptionsBase : OptionsNodeBase
    {
        public bool Enabled { get; set; }
        public string? ProjectIdOverride { get; set; }
        public string? RegionOverride { get; set; }
        public string? LocationOverride { get; set; }
        public string? QuotaProjectIdOverride { get; set; }

        public GoogleServiceEndpointOptions ServiceEndpointOptions { get; set; } = new();
        public GoogleTransportMode? TransportOverride { get; set; }
        public GoogleGrpcTransportOverrideOptions? GrpcTransportOverrideOptions { get; set; }
        public GoogleRestTransportOverrideOptions? RestTransportOverrideOptions { get; set; }

        public GoogleRetryOverrideOptions? RetryOverrideOptions { get; set; }
        public GoogleTimeoutsOverrideOptions? TimeoutsOverrideOptions { get; set; }
        public GoogleResilienceOverrideOptions? ResilienceOverrideOptions { get; set; }
        public GoogleCachingOverrideOptions? CachingOverrideOptions { get; set; }
        public GoogleHealthCheckOverrideOptions? HealthCheckOverrideOptions { get; set; }

        public GoogleServiceFailurePolicy FailurePolicy { get; set; } = GoogleServiceFailurePolicy.Required;
        public TimeSpan? RequestTimeoutOverride { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            ServiceEndpointOptions.Initialize($"{fullSectionName}:{nameof(ServiceEndpointOptions)}");
            GrpcTransportOverrideOptions?.Initialize($"{fullSectionName}:{nameof(GrpcTransportOverrideOptions)}");
            RestTransportOverrideOptions?.Initialize($"{fullSectionName}:{nameof(RestTransportOverrideOptions)}");
            RetryOverrideOptions?.Initialize($"{fullSectionName}:{nameof(RetryOverrideOptions)}");
            TimeoutsOverrideOptions?.Initialize($"{fullSectionName}:{nameof(TimeoutsOverrideOptions)}");
            ResilienceOverrideOptions?.Initialize($"{fullSectionName}:{nameof(ResilienceOverrideOptions)}");
            CachingOverrideOptions?.Initialize($"{fullSectionName}:{nameof(CachingOverrideOptions)}");
            HealthCheckOverrideOptions?.Initialize($"{fullSectionName}:{nameof(HealthCheckOverrideOptions)}");
        }
    }

}
