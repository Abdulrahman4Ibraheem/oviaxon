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

    internal sealed class GoogleMonitoringQueryLanguageConditionOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "MonitoringQueryLanguageConditionOptions";

        public string Query { get; set; } = string.Empty;

        public TimeSpan? Duration { get; set; }

        public GoogleTriggerOptions? TriggerOptions { get; set; }

        public GoogleEvaluationMissingData EvaluationMissingData { get; set; }
            = GoogleEvaluationMissingData.Unspecified;

        protected override void InitializeChildren(string fullSectionName)
        {
            TriggerOptions?.Initialize($"{fullSectionName}:{nameof(TriggerOptions)}");
        }
    }

}
