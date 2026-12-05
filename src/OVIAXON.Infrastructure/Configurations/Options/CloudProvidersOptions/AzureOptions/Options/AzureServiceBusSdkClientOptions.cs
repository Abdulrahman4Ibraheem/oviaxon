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
    internal sealed class AzureServiceBusSdkClientOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "ServiceBusClientOptions";
        public TimeSpan? ConnectionIdleTimeout { get; init; }
        public string? CustomEndpointAddress { get; init; }
        public bool? EnableCrossEntityTransactions { get; init; }
        public string? Identifier { get; init; }
        /// <summary>ServiceBus transport enum name (AmqpTcp or AmqpWebSockets).</summary>
        public string? TransportType { get; init; }
        /// <summary>CertificateValidationCallback is a runtime delegate; resolve it through DI.</summary>
        public string? CertificateValidationCallbackRegistrationKey { get; init; }
        /// <summary>WebProxy is a runtime object; resolve it through DI.</summary>
        public string? WebProxyRegistrationKey { get; init; }
        public AzureServiceBusSdkRetryOptions RetryOptions { get; init; } = new();
        protected override void InitializeChildren(string fullSectionName) =>
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
    }
}
