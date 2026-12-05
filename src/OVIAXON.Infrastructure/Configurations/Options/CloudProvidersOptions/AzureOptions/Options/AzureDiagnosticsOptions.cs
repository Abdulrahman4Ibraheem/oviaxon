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
    internal sealed class AzureDiagnosticsOptions : DiagnosticsOptions, IOptionsNode{
        public const string SectionName = AzureConfigurationPaths.Diagnostics;
        public bool IsLoggingContentEnabled => IsLogRequestContent || IsLogResponseContent;
        public AzureLogLevel MinimumLevel { get; init; } = AzureLogLevel.Information;
        public bool RedactSensitiveHeaders { get; init; } = true;
        public bool RedactQueryStrings { get; init; } = true;
        public IReadOnlySet<string> SensitiveHeaders { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Authorization", "Proxy-Authorization", "X-Api-Key", "Cookie", "Set-Cookie"
            };
        public bool IncludeCorrelationId { get; init; } = true;
        public bool LogCredentialPaths { get; init; }
    

        private readonly OptionsNodeState _optionsNode = new("DiagnosticsOptions");
        string IOptionsNode.SectionKeyName => _optionsNode.SectionKeyName;
        string IOptionsNode.FullSectionName => _optionsNode.FullSectionName;
        void IOptionsNode.Initialize(string fullSectionName) => _optionsNode.Initialize(fullSectionName, InitializeAzureChildren);
        private void InitializeAzureChildren(string fullSectionName)
        {
        }
    }
}
