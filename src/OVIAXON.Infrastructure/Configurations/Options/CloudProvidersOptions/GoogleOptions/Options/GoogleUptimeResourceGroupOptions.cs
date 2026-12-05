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

    internal sealed class GoogleUptimeResourceGroupOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "UptimeResourceGroupOptions";

        public string GroupId { get; set; } = string.Empty;

        public GoogleUptimeGroupResourceType ResourceType { get; set; }
            = GoogleUptimeGroupResourceType.Unspecified;
    }

}
