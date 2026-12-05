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

    internal sealed class GoogleHealthCheckOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "HealthCheckOptions";

        public GoogleHealthCheckMode Mode { get; set; } = GoogleHealthCheckMode.None;
        public TimeSpan Interval { get; set; } = TimeSpan.FromSeconds(30);
        public int FailureThreshold { get; set; } = 3;

    }

}
