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

    internal sealed class GooglePubSubManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.PubSubManager;

        public override string SectionKeyName => "PubSubManagerOptions";

        public string? DefaultTopicId { get; set; }
        public string? DefaultSubscriptionId { get; set; }
        public List<string> RequiredTopics { get; set; } = [];
        public List<string> RequiredSubscriptions { get; set; } = [];
        public GooglePubSubPublisherOptions PubSubPublisherOptions { get; set; } = new();
        public GooglePubSubSubscriptionOptions PubSubSubscriptionOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            base.InitializeChildren(fullSectionName);
            PubSubPublisherOptions.Initialize($"{fullSectionName}:{nameof(PubSubPublisherOptions)}");
            PubSubSubscriptionOptions.Initialize($"{fullSectionName}:{nameof(PubSubSubscriptionOptions)}");
        }
    }

}
