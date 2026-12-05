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

    internal sealed class GoogleServiceEndpointOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "ServiceEndpointOptions";

        public string? Endpoint { get; set; }
        public bool AllowCustomEndpoint { get; set; }

        public HashSet<string> _allowedCustomHosts =
            new(StringComparer.OrdinalIgnoreCase);

        public HashSet<string> AllowedCustomHosts
        {
            get => _allowedCustomHosts;
            set => _allowedCustomHosts = value is null
                ? _allowedCustomHosts
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        public bool AllowSandboxEndpoint { get; set; }
        public bool AllowChinaEndpoint { get; set; }

    }

}
