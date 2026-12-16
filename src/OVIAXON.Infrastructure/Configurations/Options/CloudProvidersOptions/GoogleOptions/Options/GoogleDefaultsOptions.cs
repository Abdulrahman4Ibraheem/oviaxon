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

    internal sealed class GoogleDefaultsOptions : OptionsNodeBase
    {

        // = "Cloud:GoogleCloud:DefaultsOptions"
        public const string SectionName = GoogleConfigurationPaths.Defaults;

        public override string SectionKeyName => "DefaultsOptions";


        /// <summary>
        /// Canonical application name used by Google client/telemetry integrations.
        /// Service/client-specific options should override behavior through explicit override properties,
        /// not by duplicating this value.
        /// </summary>
        public string? ApplicationName { get; set; }

        public string? ProjectId { get; set; }
        public string? UniverseDomain { get; set; }
        public string? QuotaProjectId { get; set; }
        public string? Region { get; set; }
        public string? Location { get; set; }

        public GoogleTransportMode? Transport { get; set; }

        /// <summary>FreezeSet credential acquisition timeout.</summary>
        public TimeSpan? AcquisitionTimeout { get; set; }

        /// <summary>FreezeSet per-request timeout.</summary>
        public TimeSpan? RequestTimeout { get; set; }

        /// <summary>FreezeSet cache TTL.</summary>
        public GoogleCachingOptions DefaultCachingOptions { get; set; } = new();

        /// <summary>FreezeSet labels applied by this application to created resources.</summary>
        public Dictionary<string, string> ApplicationLabels { get; set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        protected override void InitializeChildren(string fullSectionName)
        {
            DefaultCachingOptions.Initialize($"{fullSectionName}:{nameof(DefaultCachingOptions)}");
        }

    }

}
