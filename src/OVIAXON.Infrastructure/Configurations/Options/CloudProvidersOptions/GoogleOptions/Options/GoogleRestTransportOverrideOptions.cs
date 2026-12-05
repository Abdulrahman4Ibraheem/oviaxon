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

    internal sealed class GoogleRestTransportOverrideOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "RestTransportOverrideOptions";

        public GoogleRestAdapter? Adapter { get; set; }
        public Uri? BaseUri { get; set; }
        public TimeSpan? HttpClientTimeout { get; set; }
        public bool? GZipEnabled { get; set; }
        public uint? MaxUrlLength { get; set; }
        public bool? ValidateParameters { get; set; }
    }

}
