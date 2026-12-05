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
    internal sealed class AzureClientSecretOptions : OptionsNodeBase {

        public IReadOnlyList<string> AdditionallyAllowedTenants { get; init; } = Array.Empty<string>();
        public AzureIdentityTokenOptions TokenOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.ClientSecret;
        public string? TenantId { get; init; }
        public string? ClientId { get; init; }
        public SecretReferenceOptions SecretReference { get; init; } = new();
    

        public override string SectionKeyName => "ClientSecretOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(TokenOptions, fullSectionName, nameof(TokenOptions));
            InitializeChild(SecretReference, fullSectionName, nameof(SecretReference));
        }
    }
}
