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

    internal sealed class GoogleGrpcTransportOverrideOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "GrpcTransportOverrideOptions";

        public GoogleGrpcAdapter? Adapter { get; set; }
        public bool? EnableChannelPooling { get; set; }
        public bool? EnableRetries { get; set; }
        public TimeSpan? KeepAliveTime { get; set; }
        public TimeSpan? KeepAliveTimeout { get; set; }
        public int? MaxReceiveMessageSizeBytes { get; set; }
        public int? MaxSendMessageSizeBytes { get; set; }
    }

}
