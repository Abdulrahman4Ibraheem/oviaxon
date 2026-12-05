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
    /// <summary>Preview-SDK mapping: available only in Cosmos versions exposing NetworkMetricsOptions.</summary>
    internal sealed class AzureCosmosNetworkMetricsOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "NetworkMetricsOptions";
        public IReadOnlyDictionary<string, string> CustomDimensions { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public bool? IncludeRoutingId { get; init; }
    }
}
