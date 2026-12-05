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
    internal sealed class AzureCoreClientOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "CoreClientOptions";
        public int? MaxApplicationIdLength { get; init; }
        public AzureSdkRetryOptions RetryOptions { get; init; } = new();
        public AzureSdkDiagnosticsOptions DiagnosticsOptions { get; init; } = new();
        /// <summary>Transport and RetryPolicy are runtime objects and are intentionally injected through code.</summary>
        public string? TransportRegistrationKey { get; init; }
        public string? RetryPolicyRegistrationKey { get; init; }
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
            InitializeChild(DiagnosticsOptions, fullSectionName, nameof(DiagnosticsOptions));
        }


    }
}
