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

    internal sealed class GoogleMetricAbsenceConditionOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "MetricAbsenceConditionOptions";

        public string Filter { get; set; } = string.Empty;

        public IReadOnlyList<GoogleAggregationOptions> Aggregations { get; set; }
            = [];

        public TimeSpan Duration { get; set; }

        public GoogleTriggerOptions? TriggerOptions { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            for (int i = 0; i < Aggregations.Count; i++)
            {
                Aggregations[i].Initialize($"{fullSectionName}:{nameof(Aggregations)}:{i}");
            }
            TriggerOptions?.Initialize($"{fullSectionName}:{nameof(TriggerOptions)}");
        }
    }

}
