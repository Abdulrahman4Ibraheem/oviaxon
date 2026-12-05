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

    internal sealed class GoogleNetworkOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Network;

        public override string SectionKeyName => "NetworkOptions";

        public GoogleHttpTransportOptions HttpTransportOptions { get; set; } = new();
        public GoogleGrpcTransportOptions GrpcTransportOptions { get; set; } = new();
        public GoogleRestTransportOptions RestTransportOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            HttpTransportOptions.Initialize($"{fullSectionName}:{nameof(HttpTransportOptions)}");
            GrpcTransportOptions.Initialize($"{fullSectionName}:{nameof(GrpcTransportOptions)}");
            RestTransportOptions.Initialize($"{fullSectionName}:{nameof(RestTransportOptions)}");
        }
    }

}
