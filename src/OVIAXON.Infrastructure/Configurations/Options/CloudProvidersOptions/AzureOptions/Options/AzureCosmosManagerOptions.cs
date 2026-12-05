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
    internal sealed class AzureCosmosManagerOptions : OptionsNodeBase {

        public AzureCosmosSdkClientOptions CosmosClientOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.Root + ":CosmosManagerOptions";

        public bool Enabled { get; init; }
        public string? AccountEndpoint { get; init; }         // https://{acc}.documents.azure.com:443/
        public string? DatabaseName { get; init; }
        public string? ContainerName { get; init; }
        public SecretReferenceOptions AccountKeySecretReference { get; init; } = new();
        public bool UseManagedIdentity { get; init; } = true;
        public AzureCosmosConsistencyLevel ConsistencyLevel { get; init; } = AzureCosmosConsistencyLevel.Session;
        [Obsolete("Use CosmosClientOptions.AllowBulkExecution.")]
        public bool EnableBulkExecution { get; init; } = true;
        [Obsolete("Use CosmosClientOptions.MaxRetryAttemptsOnRateLimitedRequests.")]
        public int MaxRetryAttemptsOnThrottle { get; init; } = 9;
        [Obsolete("Use CosmosClientOptions.MaxRetryWaitTimeOnRateLimitedRequests.")]
        public int MaxRetryWaitTimeSeconds { get; init; } = 30;
        [Obsolete("Use CosmosClientOptions.ApplicationPreferredRegions.")]
        public string? PreferredRegions { get; init; }        // "East US,West Europe"
        [Obsolete("Use CosmosClientOptions.EnableContentResponseOnWrite.")]
        public bool EnableContentResponseOnWrite { get; init; }
        public bool EnableTtl { get; init; } = true;
        public int? DefaultTtlSeconds { get; init; }
        public CachingOptions CachingOptions { get; init; } = new();
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
    

        public override string SectionKeyName => "CosmosManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(CosmosClientOptions, fullSectionName, nameof(CosmosClientOptions));
            InitializeChild(AccountKeySecretReference, fullSectionName, nameof(AccountKeySecretReference));
            InitializeChild(CachingOptions, fullSectionName, nameof(CachingOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
        }
    }
}
