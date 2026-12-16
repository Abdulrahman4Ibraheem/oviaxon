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

    internal sealed class GoogleEndpointSecurityOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "EndpointSecurityOptions";

        public bool EnforceAllowedHosts { get; set; } = true;
        
        public HashSet<string> _globallyAllowedHosts =
            new(StringComparer.OrdinalIgnoreCase)
            {
            
                "*.googleapis.com",
                "*.googleapis.cn",
                "*.sandbox.googleapis.com"
            };

        public HashSet<string> GloballyAllowedHosts
        {
            get => _globallyAllowedHosts;
            set => _globallyAllowedHosts = value is null
                ? _globallyAllowedHosts
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        public HashSet<string> _allowedCustomHosts =
            new(StringComparer.OrdinalIgnoreCase);

        public HashSet<string> AllowedCustomHosts
        {
            get => _allowedCustomHosts;
            set => _allowedCustomHosts = value is null
                ? _allowedCustomHosts
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        public HashSet<int> AllowedPorts { get; set; } = [443];

        public bool RejectIpLiterals { get; set; } = true;
        public bool RejectPrivateRanges { get; set; } = true;
        public bool AllowRegionalEndpoints { get; set; } = true;
        public bool AllowSandboxEndpoints { get; set; }
        public bool AllowChinaEndpoints { get; set; }
    }

}
