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

    internal sealed class GoogleCredentialCacheOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Root + ":CredentialCache";

        public override string SectionKeyName => "CredentialCache";

        /// <summary>How often the background cleanup sweeps the cache. Default: 5 minutes.</summary>
        public TimeSpan CleanupInterval { get; set; } = TimeSpan.FromMinutes(5);

        /// <summary>Evict entries not accessed for this duration. Null = disabled.</summary>
        public TimeSpan? IdleExpiration { get; set; } = TimeSpan.FromMinutes(30);

        /// <summary>Evict entries older than this regardless of usage. Null = disabled.</summary>
        public TimeSpan? AbsoluteExpiration { get; set; } = TimeSpan.FromHours(12);

        /// <summary>Hard cap on cache size. Oldest entries are evicted on overflow.</summary>
        public int MaxEntries { get; set; } = 64;

    }

}
