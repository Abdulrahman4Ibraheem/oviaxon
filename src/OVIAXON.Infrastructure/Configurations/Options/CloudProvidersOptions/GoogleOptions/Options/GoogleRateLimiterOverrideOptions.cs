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

    internal sealed class GoogleRateLimiterOverrideOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "RateLimiterOverrideOptions";

        public bool? Enabled { get; set; }
        public GoogleRateLimiterStrategy? Strategy { get; set; }
        public int? PermitLimit { get; set; }
        public TimeSpan? Window { get; set; }
        public int? QueueLimit { get; set; }
    }

}
