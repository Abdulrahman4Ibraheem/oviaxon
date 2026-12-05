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

    internal sealed class GooglePubSubSubscriptionOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "PubSubSubscriptionOptions";

        public GooglePubSubDeliveryType DeliveryType { get; set; } = GooglePubSubDeliveryType.Pull;
        public bool EnableMessageOrdering { get; set; }
        public bool EnableExactlyOnceDelivery { get; set; }
        public bool EnableMessageRetention { get; set; } = true;
        public TimeSpan MessageRetentionDuration { get; set; } = TimeSpan.FromDays(7);
        public TimeSpan AckDeadline { get; set; } = TimeSpan.FromSeconds(60);
        public TimeSpan? MinRetryDelay { get; set; } = TimeSpan.FromSeconds(10);
        public TimeSpan? MaxRetryDelay { get; set; } = TimeSpan.FromMinutes(10);
        public bool EnableDeadLetterPolicy { get; set; }
        public string? DeadLetterTopic { get; set; }
        public int MaxDeliveryAttempts { get; set; } = 5;
        public bool EnableFlowControl { get; set; } = true;
        public int MaxOutstandingMessages { get; set; } = 1000;
        public long MaxOutstandingBytes { get; set; } = 100L * 1024 * 1024;
    }

}
