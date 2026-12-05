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

    internal sealed class GoogleMetricThresholdConditionOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "MetricThresholdConditionOptions";

        public string Filter { get; set; } = string.Empty;

        public IReadOnlyList<GoogleAggregationOptions> Aggregations { get; set; }
            = [];

        public string? DenominatorFilter { get; set; }

        public IReadOnlyList<GoogleAggregationOptions> DenominatorAggregations { get; set; }
            = [];

        public GoogleForecastOptions? ForecastOptions { get; set; }

        public GoogleComparisonType Comparison { get; set; }
            = GoogleComparisonType.Unspecified;

        public double ThresholdValue { get; set; }

        public TimeSpan Duration { get; set; }

        public GoogleTriggerOptions? TriggerOptions { get; set; }

        public GoogleEvaluationMissingData EvaluationMissingData { get; set; }
            = GoogleEvaluationMissingData.Unspecified;

        protected override void InitializeChildren(string fullSectionName)
        {
            for (int i = 0; i < Aggregations.Count; i++)
            {
                Aggregations[i].Initialize($"{fullSectionName}:{nameof(Aggregations)}:{i}");
            }
            for (int i = 0; i < DenominatorAggregations.Count; i++)
            {
                DenominatorAggregations[i].Initialize($"{fullSectionName}:{nameof(DenominatorAggregations)}:{i}");
            }
            ForecastOptions?.Initialize($"{fullSectionName}:{nameof(ForecastOptions)}");
            TriggerOptions?.Initialize($"{fullSectionName}:{nameof(TriggerOptions)}");
        }

    }

}
