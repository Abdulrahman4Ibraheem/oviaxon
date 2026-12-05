using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsKillSwitchOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.KillSwitch;
        public bool Enabled { get; init; }
        public DateTimeOffset EffectiveAt { get; init; } = DateTimeOffset.MinValue;
        public string? Reason { get; init; }

        /// <summary>Optional list of AWS services to keep alive during a kill switch.</summary>
        public IReadOnlyList<string> ExemptServices { get; init; } = Array.Empty<string>();
    }
}