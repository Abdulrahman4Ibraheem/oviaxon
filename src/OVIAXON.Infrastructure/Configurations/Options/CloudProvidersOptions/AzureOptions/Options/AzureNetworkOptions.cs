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
    internal sealed class AzureNetworkOptions : NetworkOptions, IOptionsNode{
        public const string SectionName = AzureConfigurationPaths.Network;
        public string? Transport { get; init; }
        public string? Endpoint { get; init; }
        public AzureHttpClientOptions HttpClientOptions { get; init; } = new();
    

        private readonly OptionsNodeState _optionsNode = new("NetworkOptions");
        string IOptionsNode.SectionKeyName => _optionsNode.SectionKeyName;
        string IOptionsNode.FullSectionName => _optionsNode.FullSectionName;
        void IOptionsNode.Initialize(string fullSectionName) => _optionsNode.Initialize(fullSectionName, InitializeAzureChildren);
        private void InitializeAzureChildren(string fullSectionName)
        {
            OptionsNodeState.InitializeChild(HttpClientOptions, fullSectionName, nameof(HttpClientOptions));
        }
    }
}
