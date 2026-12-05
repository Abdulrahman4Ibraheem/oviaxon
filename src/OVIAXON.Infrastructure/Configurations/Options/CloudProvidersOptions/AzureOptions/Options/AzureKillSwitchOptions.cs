#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    internal sealed class AzureKillSwitchOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.KillSwitch;
        public bool Enabled { get; init; }
        public DateTimeOffset EffectiveAt { get; init; } = DateTimeOffset.MinValue;
        public string? Reason { get; init; }
    

        public override string SectionKeyName => "KillSwitchOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
