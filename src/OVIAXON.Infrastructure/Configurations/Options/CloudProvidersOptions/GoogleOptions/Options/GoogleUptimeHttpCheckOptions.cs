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

    internal sealed class GoogleUptimeHttpCheckOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "UptimeHttpCheckOptions";

        public GoogleUptimeHttpRequestMethod RequestMethod { get; set; }
            = GoogleUptimeHttpRequestMethod.Get;

        public bool UseSsl { get; set; } = true;

        public string Path { get; set; } = "/";

        public int? Port { get; set; }

        public GoogleUptimeBasicAuthenticationOptions? BasicAuthenticationOptions { get; set; }

        public bool MaskHeaders { get; set; }

        public Dictionary<string, string> Headers { get; set; } = [];

        public GoogleUptimeContentType ContentType { get; set; }
            = GoogleUptimeContentType.Unspecified;

        public string? CustomContentType { get; set; }
        /// <summary>
        /// When UseSsl = true, validate the server certificate.
        /// Default: true. Set to false ONLY for internal environments with self-signed certs.
        /// </summary>
        public bool ValidateSsl { get; set; } = true;

        public byte[]? Body { get; set; }

        public List<GoogleUptimeResponseStatusCodeOptions> AcceptedResponseStatusCodes { get; set; } = [];

        public GoogleUptimePingOptions? UptimePingOptions { get; set; }

        public GoogleUptimeServiceAgentAuthenticationOptions? UptimeServiceAgentAuthenticationOptions { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            BasicAuthenticationOptions?.Initialize($"{fullSectionName}:{nameof(BasicAuthenticationOptions)}");
            for (int i = 0; i < AcceptedResponseStatusCodes.Count; i++)
            {
                AcceptedResponseStatusCodes[i].Initialize($"{fullSectionName}:{nameof(AcceptedResponseStatusCodes)}:{i}");
            }
            UptimePingOptions?.Initialize($"{fullSectionName}:{nameof(UptimePingOptions)}");
            UptimeServiceAgentAuthenticationOptions?.Initialize($"{fullSectionName}:{nameof(UptimeServiceAgentAuthenticationOptions)}");
        }
    }

}
