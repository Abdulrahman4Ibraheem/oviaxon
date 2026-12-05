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
    /// <summary>Configuration-friendly members of CosmosClientTelemetryOptions.</summary>
    internal sealed class AzureCosmosThresholdOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "CosmosThresholdOptions";
        public TimeSpan? NonPointOperationLatencyThreshold { get; init; }
        public long? PayloadSizeThresholdInBytes { get; init; }
        public TimeSpan? PointOperationLatencyThreshold { get; init; }
        public double? RequestChargeThreshold { get; init; }
    }
}
