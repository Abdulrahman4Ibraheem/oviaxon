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
    internal sealed class AzureEventGridSubscriptionManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":EventGridSubscriptionManagerOptions";
        public bool Enabled { get; init; }
        public string? SubscriptionId { get; init; }
        public string? ResourceGroup { get; init; }
        public IReadOnlyList<string> RequiredSubscriptions { get; init; } = Array.Empty<string>();
    

        public override string SectionKeyName => "EventGridSubscriptionManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
