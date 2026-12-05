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

    internal sealed class GoogleAlertConditionOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "Conditions";

        public string? DisplayName { get; set; }

        public GoogleAlertConditionType Type { get; set; }

        public GoogleMetricThresholdConditionOptions? MetricThresholdConditionOptions { get; set; }

        public GoogleMetricAbsenceConditionOptions? MetricAbsenceConditionOptions { get; set; }

        public GoogleLogMatchConditionOptions? LogMatchConditionOptions { get; set; }

        public GoogleMonitoringQueryLanguageConditionOptions? MonitoringQueryLanguageConditionOptions { get; set; }

        public GooglePrometheusQueryLanguageConditionOptions? PrometheusQueryLanguageConditionOptions { get; set; }

        public GoogleSqlConditionOptions? SqlConditionOptions { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            MetricThresholdConditionOptions?.Initialize($"{fullSectionName}:{nameof(MetricThresholdConditionOptions)}");
            MetricAbsenceConditionOptions?.Initialize($"{fullSectionName}:{nameof(MetricAbsenceConditionOptions)}");
            LogMatchConditionOptions?.Initialize($"{fullSectionName}:{nameof(LogMatchConditionOptions)}");
            MonitoringQueryLanguageConditionOptions?.Initialize($"{fullSectionName}:{nameof(MonitoringQueryLanguageConditionOptions)}");
            PrometheusQueryLanguageConditionOptions?.Initialize($"{fullSectionName}:{nameof(PrometheusQueryLanguageConditionOptions)}");
            SqlConditionOptions?.Initialize($"{fullSectionName}:{nameof(SqlConditionOptions)}");
        }
    }

}
