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

    internal sealed class GoogleUptimeTargetOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "UptimeTargetOptions";

        public GoogleUptimeTargetType Type { get; set; }
            = GoogleUptimeTargetType.Unspecified;

        public GoogleUptimeMonitoredResourceOptions? UptimeMonitoredResourceOptions { get; set; }

        public GoogleUptimeResourceGroupOptions? UptimeResourceGroupOptions { get; set; }

        public GoogleUptimeSyntheticMonitorOptions? UptimeSyntheticMonitorOptions { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            UptimeMonitoredResourceOptions?.Initialize($"{fullSectionName}:{nameof(UptimeMonitoredResourceOptions)}");
            UptimeResourceGroupOptions?.Initialize($"{fullSectionName}:{nameof(UptimeResourceGroupOptions)}");
            UptimeSyntheticMonitorOptions?.Initialize($"{fullSectionName}:{nameof(UptimeSyntheticMonitorOptions)}");
        }
    }

}
