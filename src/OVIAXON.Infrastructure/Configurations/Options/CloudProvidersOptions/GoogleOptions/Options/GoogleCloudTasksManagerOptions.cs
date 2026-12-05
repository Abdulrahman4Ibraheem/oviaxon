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

    internal sealed class GoogleCloudTasksManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.CloudTasksManager;

        public override string SectionKeyName => "CloudTasksManagerOptions";

        public string? DefaultQueue { get; set; }
        public List<string> RequiredQueues { get; set; } = [];
        public double MaxDispatchesPerSecond { get; set; } = 500;
        public int MaxConcurrentDispatches { get; set; } = 1000;
        public int MaxAttempts { get; set; } = 5;
        public TimeSpan MinBackoff { get; set; } = TimeSpan.FromMilliseconds(100);
        public TimeSpan MaxBackoff { get; set; } = TimeSpan.FromHours(1);
        public TimeSpan MaxRetryDuration { get; set; } = TimeSpan.FromDays(7);
        public int MaxDoublings { get; set; } = 16;
    }

}
