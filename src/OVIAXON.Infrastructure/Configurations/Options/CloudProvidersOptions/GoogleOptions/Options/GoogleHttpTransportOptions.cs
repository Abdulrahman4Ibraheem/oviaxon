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

    internal sealed class GoogleHttpTransportOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "HttpTransportOptions";

        public int MaxConnectionsPerServer { get; set; } = 100;
        public TimeSpan PooledConnectionLifetime { get; set; } = TimeSpan.FromMinutes(5);
        public TimeSpan PooledConnectionIdleTimeout { get; set; } = TimeSpan.FromMinutes(2);
        public bool EnableHttp2MultipleConnections { get; set; } = true;
        public bool EnableHttp3MultipleConnections { get; set; }
        public Dictionary<string, string> DefaultHeaders { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);

    }

}
