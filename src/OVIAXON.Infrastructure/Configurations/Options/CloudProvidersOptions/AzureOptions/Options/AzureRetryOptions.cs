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
    internal sealed class AzureRetryOptions : RetryOptions, IOptionsNode{
        public const string SectionName = AzureConfigurationPaths.Retry;
        public bool OverrideServiceDefaults { get; init; }
        public TimeSpan InitialBackoff { get; init; } = TimeSpan.FromMilliseconds(800);
        public TimeSpan MaxBackoff { get; init; } = TimeSpan.FromSeconds(60);
    

        private readonly OptionsNodeState _optionsNode = new("RetryOptions");
        string IOptionsNode.SectionKeyName => _optionsNode.SectionKeyName;
        string IOptionsNode.FullSectionName => _optionsNode.FullSectionName;
        void IOptionsNode.Initialize(string fullSectionName) => _optionsNode.Initialize(fullSectionName, InitializeAzureChildren);
        private void InitializeAzureChildren(string fullSectionName)
        {

        }
    }
}
