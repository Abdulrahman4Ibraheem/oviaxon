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

    /// <summary>
    /// Defines a link included in Google Cloud MonitoringManager alert documentation.
    /// </summary>
    internal sealed class GoogleAlertDocumentationLinkOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "Links";

        /// <summary>
        /// Short display name shown for the link.
        /// </summary>
        public string? DisplayName { get; set; }

        /// <summary>
        /// URL of the referenced resource.
        /// </summary>
        public string? Url { get; set; }
    }

}
