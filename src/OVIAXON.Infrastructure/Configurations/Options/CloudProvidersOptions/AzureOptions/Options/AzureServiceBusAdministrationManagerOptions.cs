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
    internal sealed class AzureServiceBusAdministrationManagerOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Root + ":ServiceBusAdministrationManagerOptions";
        public bool Enabled { get; init; }
        public string? FullyQualifiedNamespace { get; init; }
        public SecretReferenceOptions CredentialSecretReference { get; init; } = new();
        public bool AutoCreateQueues { get; init; }
        public bool AutoCreateTopics { get; init; }
        public bool AutoCreateSubscriptions { get; init; }
    

        public override string SectionKeyName => "ServiceBusAdministrationManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(CredentialSecretReference, fullSectionName, nameof(CredentialSecretReference));
        }
    }
}
