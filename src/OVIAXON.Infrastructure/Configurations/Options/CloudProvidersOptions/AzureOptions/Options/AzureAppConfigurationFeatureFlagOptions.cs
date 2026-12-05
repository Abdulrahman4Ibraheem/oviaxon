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
    internal sealed class AzureAppConfigurationFeatureFlagOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "FeatureFlagOptions";
        public bool Enabled { get; init; }
        public TimeSpan RefreshInterval { get; init; } = TimeSpan.FromSeconds(30);
        public IReadOnlyList<AzureAppConfigurationFeatureFlagSelectorOptions> Selectors { get; init; }
            = Array.Empty<AzureAppConfigurationFeatureFlagSelectorOptions>();
        protected override void InitializeChildren(string fullSectionName)
        {
            for (int i = 0; i < Selectors.Count; i++)
                InitializeChild(Selectors[i], fullSectionName, $"{nameof(Selectors)}:{i}");
        }
    }
}
