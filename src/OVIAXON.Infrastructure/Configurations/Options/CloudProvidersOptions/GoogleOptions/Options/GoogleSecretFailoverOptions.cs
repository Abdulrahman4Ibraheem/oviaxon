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

    /// <summary>Application-level failover policy. This is not a Google Secret Manager native feature.</summary>
    internal sealed class GoogleSecretFailoverOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SecretFailoverOptions";

        public bool Enabled { get; set; }
        public List<string> Regions { get; set; } = [];
        public string? PrimaryRegion { get; set; }
        public bool FailoverOnUnavailable { get; set; } = true;
    }

}
