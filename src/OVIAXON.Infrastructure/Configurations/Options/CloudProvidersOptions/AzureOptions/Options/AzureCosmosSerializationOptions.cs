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
    /// <summary>Configuration projection of CosmosSerializationOptions.</summary>
    internal sealed class AzureCosmosSerializationOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SerializerOptions";
        public bool? IgnoreNullValues { get; init; }
        public bool? Indented { get; init; }
        public string? PropertyNamingPolicy { get; init; } // CosmosPropertyNamingPolicy names: Default, CamelCase.
    }
}
