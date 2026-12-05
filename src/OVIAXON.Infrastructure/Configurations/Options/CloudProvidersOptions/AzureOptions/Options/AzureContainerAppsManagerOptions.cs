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
    internal sealed class AzureContainerAppsManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":ContainerAppsManagerOptions";
        public bool Enabled { get; init; }
        public string? SubscriptionId { get; init; }
        public string? DefaultResourceGroup { get; init; }
        public string? DefaultEnvironment { get; init; }
        public string? DefaultRegistry { get; init; }
        public SecretReferenceOptions RegistryPasswordSecretReference { get; init; } = new();
        public bool EnableManagedIdentity { get; init; } = true;
    

        public override string SectionKeyName => "ContainerAppsManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(RegistryPasswordSecretReference, fullSectionName, nameof(RegistryPasswordSecretReference));
        }
    }
}
