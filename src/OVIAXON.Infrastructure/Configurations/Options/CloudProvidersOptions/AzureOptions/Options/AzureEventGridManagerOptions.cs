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
    internal sealed class AzureEventGridManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":EventGridManagerOptions";
        public bool Enabled { get; init; }
        public string? TopicEndpoint { get; init; }
        public SecretReferenceOptions TopicKeySecretReference { get; init; } = new();
        public string? EventTypePrefix { get; init; }
        public string? Subject { get; init; }
        public bool IncludeCorrelationId { get; init; } = true;
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "EventGridManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(TopicKeySecretReference, fullSectionName, nameof(TopicKeySecretReference));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
