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
    internal sealed class AzureSdkDiagnosticsOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "DiagnosticsOptions";
        public string? ApplicationId { get; init; }
        public string? DefaultApplicationId { get; init; }
        public bool? IsDistributedTracingEnabled { get; init; }
        public bool? IsLoggingContentEnabled { get; init; }
        public bool? IsLoggingEnabled { get; init; }
        public bool? IsTelemetryEnabled { get; init; }
        public int? LoggedContentSizeLimit { get; init; }
        /// <summary>Names explicitly permitted to appear in SDK logs; leave empty unless reviewed.</summary>
        public IReadOnlyList<string> LoggedHeaderNames { get; init; } = Array.Empty<string>();
        /// <summary>Names explicitly permitted to appear in SDK logs; leave empty unless reviewed.</summary>
        public IReadOnlyList<string> LoggedQueryParameters { get; init; } = Array.Empty<string>();
    }
}
