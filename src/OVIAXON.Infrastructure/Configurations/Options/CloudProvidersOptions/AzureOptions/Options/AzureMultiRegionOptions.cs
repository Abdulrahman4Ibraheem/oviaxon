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
    internal sealed class AzureMultiRegionOptions : OptionsNodeBase {
        public bool Enabled { get; init; }
        public IReadOnlyList<string> Regions { get; init; } = Array.Empty<string>();
        public string? PrimaryRegion { get; init; }
        public bool FailoverOnUnavailable { get; init; } = true;
    

        public override string SectionKeyName => "MultiRegionOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
