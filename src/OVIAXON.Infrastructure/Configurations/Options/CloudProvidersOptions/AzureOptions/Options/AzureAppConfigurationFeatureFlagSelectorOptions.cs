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
    /// <summary>Feature-flag selector supports the provider's tag filter in addition to key and label filters.</summary>
    internal sealed class AzureAppConfigurationFeatureFlagSelectorOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "Selectors";
        public string KeyFilter { get; init; } = "*";
        public string? LabelFilter { get; init; }
        public IReadOnlyDictionary<string, string> Tags { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }
}
