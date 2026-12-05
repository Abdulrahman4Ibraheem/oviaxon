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

    internal sealed class GoogleRestTransportOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "RestTransportOptions";

        public GoogleRestAdapter? Adapter { get; set; }
        public Uri? BaseUri { get; set; }
        public TimeSpan? HttpClientTimeout { get; set; }
        public bool GZipEnabled { get; set; } = true;
        public uint MaxUrlLength { get; set; } = 2048;
        public bool ValidateParameters { get; set; } = true;
    }

}
