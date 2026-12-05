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

    internal sealed class GoogleUptimeCheckOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "UptimeCheckOptions";

        public bool Enabled { get; set; } = false;

        public string? DisplayName { get; set; }

        public TimeSpan Period { get; set; } = TimeSpan.FromMinutes(5);

        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);

        public GoogleUptimeTargetOptions UptimeTargetOptions { get; set; } = new();

        public GoogleUptimeHttpCheckOptions? UptimeHttpCheckOptions { get; set; }

        public GoogleUptimeTcpCheckOptions? UptimeTcpCheckOptions { get; set; }

        public IReadOnlyList<GoogleUptimeCheckRegion> SelectedRegions { get; set; } = [];

        public bool LogCheckFailures { get; set; } = true;

        public Dictionary<string, string> UserLabels { get; set; } = [];

        protected override void InitializeChildren(string fullSectionName)
        {
            UptimeTargetOptions.Initialize($"{fullSectionName}:{nameof(UptimeTargetOptions)}");
            UptimeHttpCheckOptions?.Initialize($"{fullSectionName}:{nameof(UptimeHttpCheckOptions)}");
            UptimeTcpCheckOptions?.Initialize($"{fullSectionName}:{nameof(UptimeTcpCheckOptions)}");
        }
    }

}
