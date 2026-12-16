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

    internal sealed class GoogleCachingOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "CachingOptions";

        public bool Enabled { get; set; } = true;

        /// <summary>Freshness window: served with zero I/O.</summary>
        public TimeSpan? DefaultTtl { get; set; }

        /// <summary>Extra window after DefaultTtl in which the old value is served while refreshing.</summary>
        public TimeSpan? StaleTtl { get; set; }

        /// <summary>How long a failed first load is remembered (protects the provider during outages).</summary>
        public TimeSpan? NegativeTtl { get; set; }

        /// <summary>Hard cap on an entry's total lifetime.</summary>
        public TimeSpan? AbsoluteExpiration { get; set; }

        /// <summary>Not supported for secrets (rejected by the resolver).</summary>
        public bool SlidingExpiration { get; set; }

        public int? MaxEntries { get; set; }

    }

}
