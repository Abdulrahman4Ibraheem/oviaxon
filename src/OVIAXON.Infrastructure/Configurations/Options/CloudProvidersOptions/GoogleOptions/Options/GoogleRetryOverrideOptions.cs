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

    internal sealed class GoogleRetryOverrideOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "RetryOverrideOptions";

        public bool? Enabled { get; set; }
        public bool? OverrideServiceDefaults { get; set; }
        public int? MaxRetries { get; set; }
        public TimeSpan? InitialBackoff { get; set; }
        public TimeSpan? MaxBackoff { get; set; }
        public double? JitterRatio { get; set; }
        public bool? RespectRetryAfter { get; set; }
    }

}
