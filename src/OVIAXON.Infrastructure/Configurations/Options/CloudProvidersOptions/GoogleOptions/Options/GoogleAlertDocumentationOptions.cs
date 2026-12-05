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

    internal sealed class GoogleAlertDocumentationOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "AlertDocumentationOptions";

        /// <summary>
        /// Documentation body.
        /// Google Cloud MonitoringManager currently supports Markdown content.
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// MIME type of the documentation content.
        /// Google Cloud MonitoringManager currently supports "text/markdown".
        /// </summary>
        public string MimeType { get; set; } = "text/markdown";

        /// <summary>
        /// Optional notification subject.
        /// </summary>
        public string? Subject { get; set; }

        /// <summary>
        /// Optional links to external resources such as playbooks,
        /// repositories, dashboards, or troubleshooting documentation.
        /// Google Cloud MonitoringManager supports up to three links.
        /// </summary>
        public IReadOnlyList<GoogleAlertDocumentationLinkOptions> Links { get; set; }
            = [];

        protected override void InitializeChildren(string fullSectionName)
        {
            for (int i = 0; i < Links.Count; i++)
            {
                Links[i].Initialize($"{fullSectionName}:{nameof(Links)}:{i}");
            }
        }
    }

}
