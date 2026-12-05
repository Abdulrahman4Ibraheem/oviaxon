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
    internal sealed class AzureQueueServiceManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":QueueServiceManagerOptions";
        public bool Enabled { get; init; }
        public string? ServiceUri { get; init; }
        public bool CreateIfNotExists { get; init; }
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "QueueServiceManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
