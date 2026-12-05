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
    internal sealed class AzureDeviceCodeOptions : OptionsNodeBase {

        public IReadOnlyList<string> AdditionallyAllowedTenants { get; init; } = Array.Empty<string>();
        public AzureIdentityTokenOptions TokenOptions { get; init; } = new();
        /// <summary>The DeviceCodeCallback is a runtime delegate; register it in code.</summary>
        public string? CallbackRegistrationKey { get; init; }

        public const string SectionName = AzureConfigurationPaths.DeviceCode;
        public string? TenantId { get; init; }
        public string? ClientId { get; init; }
        public bool DisableAutomaticAuthentication { get; init; }
    

        public override string SectionKeyName => "DeviceCodeOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(TokenOptions, fullSectionName, nameof(TokenOptions));
        }
    }
}
