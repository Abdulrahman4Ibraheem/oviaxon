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
    internal sealed class AzureHttpClientOptions : OptionsNodeBase {
        public int? MaxConnectionsPerServer { get; init; } = 100;
        public TimeSpan? PooledConnectionLifetime { get; init; } = TimeSpan.FromMinutes(5);
        public TimeSpan? PooledConnectionIdleTimeout { get; init; } = TimeSpan.FromMinutes(2);
        public bool EnableHttp2 { get; init; } = true;
        public IReadOnlyDictionary<string, string> DefaultHeaders { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    

        public override string SectionKeyName => "HttpClientOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
