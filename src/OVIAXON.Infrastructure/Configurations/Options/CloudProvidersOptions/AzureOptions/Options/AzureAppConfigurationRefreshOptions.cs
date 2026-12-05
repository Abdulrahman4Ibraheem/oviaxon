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
    internal sealed class AzureAppConfigurationRefreshOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "RefreshOptions";
        public bool Enabled { get; init; }
        public bool RegisterAll { get; init; }
        public TimeSpan? RefreshInterval { get; init; }
        public IReadOnlyList<AzureAppConfigurationRefreshRegistrationOptions> Registrations { get; init; }
            = Array.Empty<AzureAppConfigurationRefreshRegistrationOptions>();
        protected override void InitializeChildren(string fullSectionName)
        {
            for (int i = 0; i < Registrations.Count; i++)
                InitializeChild(Registrations[i], fullSectionName, $"{nameof(Registrations)}:{i}");
        }
    }
}
