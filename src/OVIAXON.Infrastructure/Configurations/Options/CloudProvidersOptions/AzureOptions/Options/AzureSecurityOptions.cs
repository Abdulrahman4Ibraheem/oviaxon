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
    internal sealed class AzureSecurityOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Security;
        public bool RequireHttps { get; init; } = true;
        public bool AllowInsecureLocalEndpoints { get; init; }
        public AzureEndpointSecurityOptions EndpointSecurityOptions { get; init; } = new();
        public AzureCredentialFileSecurityOptions CredentialFileSecurityOptions { get; init; } = new();
    
    

        public override string SectionKeyName => "SecurityOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(EndpointSecurityOptions, fullSectionName, nameof(EndpointSecurityOptions));
            InitializeChild(CredentialFileSecurityOptions, fullSectionName, nameof(CredentialFileSecurityOptions));
        }
    }
}
