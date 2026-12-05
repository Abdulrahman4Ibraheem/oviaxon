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
    /// <summary>Configuration projection of the documented Microsoft.Azure.Cosmos.CosmosClientOptions members.</summary>
    internal sealed class AzureCosmosSdkClientOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "CosmosClientOptions";
        public IReadOnlyList<string> AccountInitializationCustomEndpoints { get; init; } = Array.Empty<string>();
        public bool? AllowBulkExecution { get; init; }
        public string? ApplicationName { get; init; }
        public IReadOnlyList<string> ApplicationPreferredRegions { get; init; } = Array.Empty<string>();
        public string? ApplicationRegion { get; init; }
        public string? AvailabilityStrategy { get; init; }
        public string? ConnectionMode { get; init; }
        public AzureCosmosConsistencyLevel? ConsistencyLevel { get; init; }
        public bool? EnableContentResponseOnWrite { get; init; }
        public bool? EnableRemoteRegionPreferredForSessionRetry { get; init; }
        public bool? EnableTcpConnectionEndpointRediscovery { get; init; }
        public int? GatewayModeMaxConnectionLimit { get; init; }
        public TimeSpan? IdleTcpConnectionTimeout { get; init; }
        public string? LimitToEndpoint { get; init; }
        public int? MaxRequestsPerTcpConnection { get; init; }
        public int? MaxRetryAttemptsOnRateLimitedRequests { get; init; }
        public TimeSpan? MaxRetryWaitTimeOnRateLimitedRequests { get; init; }
        public int? MaxTcpConnectionsPerEndpoint { get; init; }
        public TimeSpan? OpenTcpConnectionTimeout { get; init; }
        public string? PortReuseMode { get; init; }
        public string? PriorityLevel { get; init; }
        public string? ReadConsistencyStrategy { get; init; }
        public TimeSpan? RequestTimeout { get; init; }
        public int? ThroughputBucket { get; init; }
        public TimeSpan? TokenCredentialBackgroundRefreshInterval { get; init; }
        /// <summary>UseSystemTextJsonSerializerWithOptions is a runtime JsonSerializerOptions object; resolve it through DI.</summary>
        public string? SystemTextJsonSerializerOptionsRegistrationKey { get; init; }
        public AzureCosmosSerializationOptions SerializerOptions { get; init; } = new();
        public AzureCosmosClientTelemetryOptions CosmosClientTelemetryOptions { get; init; } = new();
        /// <summary>Custom CosmosSerializer is a runtime object; resolve it through DI.</summary>
        public string? SerializerRegistrationKey { get; init; }
        /// <summary>CustomHandlers are runtime SDK instances; resolve them through DI.</summary>
        public string? CustomHandlersRegistrationKey { get; init; }
        /// <summary>HttpClientFactory is a runtime delegate; resolve it through DI.</summary>
        public string? HttpClientFactoryRegistrationKey { get; init; }
        /// <summary>FaultInjector is supplied by the Cosmos DB fault-injection library at runtime.</summary>
        public string? FaultInjectorRegistrationKey { get; init; }
        /// <summary>ServerCertificateCustomValidationCallback is a runtime delegate; resolve it through DI.</summary>
        public string? CertificateValidationCallbackRegistrationKey { get; init; }
        /// <summary>WebProxy is a runtime networking object; resolve it through DI.</summary>
        public string? WebProxyRegistrationKey { get; init; }
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(SerializerOptions, fullSectionName, nameof(SerializerOptions));
            InitializeChild(CosmosClientTelemetryOptions, fullSectionName, nameof(CosmosClientTelemetryOptions));
        }
    }
}
