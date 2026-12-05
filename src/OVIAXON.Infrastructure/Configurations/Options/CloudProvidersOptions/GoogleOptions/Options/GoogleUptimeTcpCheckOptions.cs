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

    internal sealed class GoogleUptimeTcpCheckOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "UptimeTcpCheckOptions";

        public int Port { get; set; }

        public GoogleUptimePingOptions? UptimePingOptions { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            UptimePingOptions?.Initialize($"{fullSectionName}:{nameof(UptimePingOptions)}");
        }
    }

}
