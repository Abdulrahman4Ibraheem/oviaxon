using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsHttpClientOptions : OptionsNodeBase
    {
        public int? MaxConnectionsPerServer { get; init; } = 200;
        public TimeSpan? PooledConnectionLifetime { get; init; } = TimeSpan.FromMinutes(5);
        public TimeSpan? PooledConnectionIdleTimeout { get; init; } = TimeSpan.FromMinutes(2);
        public bool EnableHttp2 { get; init; } = true;
        public bool EnableHttp3 { get; init; }
        public bool UseProxy { get; init; }
        public IReadOnlyDictionary<string, string> DefaultHeaders { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }
}