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
    internal sealed class AzureKeyVaultCertificateClientSdkOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "CertificateClientOptions";
        public bool? DisableChallengeResourceVerification { get; init; }
        /// <summary>Application selector for the SDK ServiceVersion constructor argument; the SDK Version property is read-only.</summary>
        public string? ServiceVersionName { get; init; }
        public AzureCoreClientOptions CoreClientOptions { get; init; } = new();
        protected override void InitializeChildren(string fullSectionName) =>
            InitializeChild(CoreClientOptions, fullSectionName, nameof(CoreClientOptions));
    }
}
