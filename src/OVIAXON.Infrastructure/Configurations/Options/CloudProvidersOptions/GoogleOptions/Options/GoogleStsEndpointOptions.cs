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

    internal sealed class GoogleStsEndpointOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.StsEndpoint;

        public override string SectionKeyName => "StsEndpointOptions";

        public GoogleStsEndpointMode Mode { get; set; } = GoogleStsEndpointMode.Global;
        public string? Region { get; set; }
        public string? CustomTokenUrl { get; set; }
    }

}
