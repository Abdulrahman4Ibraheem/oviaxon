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

    internal sealed class GoogleTelemetryOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Telemetry;

        public override string SectionKeyName => "TelemetryOptions";

        public bool EnableMetrics { get; set; } = true;
        public bool EnableTracing { get; set; } = true;
        public bool EnableOtelLogging { get; set; } = true;
        public GoogleSamplingOptions SamplingOptions { get; set; } = new();
        public string? ServiceName { get; set; }
        public string? ServiceVersion { get; set; }
        public Dictionary<string, string> ResourceAttributes { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);

        protected override void InitializeChildren(string fullSectionName)
        {
            SamplingOptions.Initialize($"{fullSectionName}:{nameof(SamplingOptions)}");
        }

    }

}
