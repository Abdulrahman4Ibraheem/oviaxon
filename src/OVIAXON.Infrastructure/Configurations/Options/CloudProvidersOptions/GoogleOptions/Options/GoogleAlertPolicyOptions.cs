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

    internal sealed class GoogleAlertPolicyOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "AlertPolicyOptions";

        public bool Enabled { get; set; } = false;
        public string? DisplayName { get; set; }

        public GoogleAlertSeverity Severity { get; set; } = GoogleAlertSeverity.Error;

        public GoogleAlertConditionCombiner Combiner { get; set; } = GoogleAlertConditionCombiner.And;

        public IReadOnlyList<GoogleAlertConditionOptions> Conditions { get; set; }
            = [];

        public IReadOnlyList<string> NotificationChannelIds { get; set; }
            = [];

        public GoogleAlertDocumentationOptions? AlertDocumentationOptions { get; set; }

        public GoogleAlertStrategyOptions? AlertStrategyOptions { get; set; }

        public Dictionary<string, string> UserLabels { get; set; } = [];

        protected override void InitializeChildren(string fullSectionName)
        {
            for (int i = 0; i < Conditions.Count; i++)
            {
                Conditions[i].Initialize($"{fullSectionName}:{nameof(Conditions)}:{i}");
            }
            AlertDocumentationOptions?.Initialize($"{fullSectionName}:{nameof(AlertDocumentationOptions)}");
            AlertStrategyOptions?.Initialize($"{fullSectionName}:{nameof(AlertStrategyOptions)}");
        }

    }

}
