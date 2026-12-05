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

    internal sealed class GoogleClientOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Client;

        public override string SectionKeyName => "ClientOptions";

        public string? ApplicationName { get; set; }
        public string? Endpoint { get; set; }
        public string? UniverseDomain { get; set; }
        public string? QuotaProjectId { get; set; }
        public GoogleTransportMode Transport { get; set; } = GoogleTransportMode.Auto;
        public bool? UseJwtAccessWithScopes { get; set; }
    }

}
