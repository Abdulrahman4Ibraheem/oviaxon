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

    internal sealed class GoogleCircuitBreakerOverrideOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "CircuitBreakerOverrideOptions";

        public bool? Enabled { get; set; }
        public double? FailureRatio { get; set; }
        public int? MinimumThroughput { get; set; }
        public TimeSpan? SamplingWindowDuration { get; set; }
        public TimeSpan? BreakDuration { get; set; }
    }

}
