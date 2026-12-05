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

    internal sealed class GooglePrometheusQueryLanguageConditionOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "PrometheusQueryLanguageConditionOptions";

        public string Query { get; set; } = string.Empty;

        public TimeSpan? Duration { get; set; }

        public TimeSpan? EvaluationInterval { get; set; }

        public Dictionary<string, string> Labels { get; set; } = [];

        public string? RuleGroup { get; set; }

        public string? AlertRule { get; set; }

        public bool DisableMetricValidation { get; set; }
    }

}
