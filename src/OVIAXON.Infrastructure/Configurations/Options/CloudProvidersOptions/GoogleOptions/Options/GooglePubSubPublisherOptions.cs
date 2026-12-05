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

    internal sealed class GooglePubSubPublisherOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "PubSubPublisherOptions";

        public bool EnableOrderingKeys { get; set; }
        public bool EnableFlowControl { get; set; } = true;
        public int MaxOutstandingMessages { get; set; } = 1000;
        public long MaxOutstandingBytes { get; set; } = 100L * 1024 * 1024;
    }

}
