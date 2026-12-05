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
    internal sealed class AzureSecurityCenterManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.SecurityCenterManager;
        public bool Enabled { get; init; }
        public string? SubscriptionId { get; init; }
        public string? Endpoint { get; init; }
        public bool EnableDefenderPlans { get; init; } = true;
        public IReadOnlyList<string> RequiredAssessments { get; init; } = Array.Empty<string>();
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "SecurityCenterManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
