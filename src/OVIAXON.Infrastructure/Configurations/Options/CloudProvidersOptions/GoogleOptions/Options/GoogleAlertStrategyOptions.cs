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

    internal sealed class GoogleAlertStrategyOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "AlertStrategyOptions";

        public TimeSpan? AutoClose { get; set; }

        public TimeSpan? NotificationRateLimitPeriod { get; set; }

        public List<GoogleAlertNotificationPrompt> NotificationPrompts { get; set; }
            = [];

        public List<GoogleAlertNotificationChannelStrategyOptions>
            NotificationChannelStrategies
        { get; set; } = [];

        protected override void InitializeChildren(string fullSectionName)
        {
            for (int i = 0; i < NotificationChannelStrategies.Count; i++)
            {
                NotificationChannelStrategies[i].Initialize($"{fullSectionName}:{nameof(NotificationChannelStrategies)}:{i}");
            }
        }
    }

}
