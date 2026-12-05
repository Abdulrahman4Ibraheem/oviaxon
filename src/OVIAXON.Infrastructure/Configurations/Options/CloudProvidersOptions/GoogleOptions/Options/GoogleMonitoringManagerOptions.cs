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

    internal sealed class GoogleMonitoringManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.MonitoringManager;

        public override string SectionKeyName => "MonitoringManagerOptions";

        public GoogleNotificationChannelOptions NotificationChannelOptions { get; set; } = new();
        public GoogleUptimeCheckOptions UptimeCheckOptions { get; set; } = new();
        public GoogleAlertPolicyOptions AlertPolicyOptions { get; set; } = new();
        public GoogleSloOptions SloOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            base.InitializeChildren(fullSectionName);
            NotificationChannelOptions.Initialize($"{fullSectionName}:{nameof(NotificationChannelOptions)}");
            UptimeCheckOptions.Initialize($"{fullSectionName}:{nameof(UptimeCheckOptions)}");
            AlertPolicyOptions.Initialize($"{fullSectionName}:{nameof(AlertPolicyOptions)}");
            SloOptions.Initialize($"{fullSectionName}:{nameof(SloOptions)}");
        }
    }

}
