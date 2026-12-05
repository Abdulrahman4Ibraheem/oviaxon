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
    internal sealed class AzureBlobSdkClientOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "BlobClientOptions";
        public string? Audience { get; init; }
        public bool? EnableTenantDiscovery { get; init; }
        public string? GeoRedundantSecondaryUri { get; init; }
        public string? EncryptionScope { get; init; }
        /// <summary>CustomerProvidedKey is a runtime SDK object; resolve it from a protected provider.</summary>
        public string? CustomerProvidedKeyRegistrationKey { get; init; }
        public bool? TrimBlobNameSlashes { get; init; }
        /// <summary>Application-side selector for the SDK ServiceVersion constructor argument; the SDK Version property is read-only.</summary>
        public string? ServiceVersionName { get; init; }
        public AzureStorageRequest100ContinueOptions Request100ContinueOptions { get; init; } = new();
        public AzureStorageTransferValidationOptions TransferValidation { get; init; } = new();
        public AzureCoreClientOptions CoreClientOptions { get; init; } = new();
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(Request100ContinueOptions, fullSectionName, nameof(Request100ContinueOptions));
            InitializeChild(TransferValidation, fullSectionName, nameof(TransferValidation));
            InitializeChild(CoreClientOptions, fullSectionName, nameof(CoreClientOptions));
        }
    }
}
