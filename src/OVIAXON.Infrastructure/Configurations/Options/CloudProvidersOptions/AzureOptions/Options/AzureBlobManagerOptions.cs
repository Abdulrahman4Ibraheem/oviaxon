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
    internal sealed class AzureBlobManagerOptions : OptionsNodeBase {

        public AzureBlobSdkClientOptions BlobClientOptions { get; init; } = new();
        public AzureStorageTransferOptions TransferOptions { get; init; } = new();
        public AzureBlobSasOptions SasOptions { get; init; } = new();
        public AzureBlobDataProtectionOptions DataProtectionOptions { get; init; } = new();

        public const string SectionName = AzureConfigurationPaths.Root + ":BlobManagerOptions";

        public bool Enabled { get; init; } = true;
        public string? AccountName { get; init; }
        public string? ServiceUri { get; init; }              // https://{account}.blob.core.windows.net
        public string? ConnectionStringSecretReference { get; init; }
        public string? Region { get; init; }
        public bool UseManagedIdentity { get; init; } = true;
        public AzureBlobAccessTier DefaultAccessTier { get; init; } = AzureBlobAccessTier.Hot;
        [Obsolete("Move storage-account retention policy to DataProtectionOptions.")]
        public bool EnableSoftDelete { get; init; } = true;
        [Obsolete("Move storage-account retention policy to DataProtectionOptions.")]
        public int SoftDeleteRetentionDays { get; init; } = 7;
        [Obsolete("Move storage-account versioning policy to DataProtectionOptions.")]
        public bool EnableVersioning { get; init; } = true;
        [Obsolete("Move storage-account change-feed policy to DataProtectionOptions.")]
        public bool EnableBlobChangeFeed { get; init; }
        [Obsolete("Use SasOptions.DefaultExpiry. Azure Storage uses SAS, not S3-style presigned URLs.")]
        public TimeSpan? DefaultPresignedUrlExpiry { get; init; } = TimeSpan.FromMinutes(15);
        [Obsolete("Use TransferOptions.InitialTransferSize and MaximumTransferSize.")]
        public long MultipartThresholdBytes { get; init; } = 64L * 1024 * 1024;
        [Obsolete("Use TransferOptions.MaximumTransferSize.")]
        public long MultipartPartSizeBytes { get; init; } = 8L * 1024 * 1024;
        public int MaxConcurrentTransfers { get; init; } = 8;
        public CachingOptions CachingOptions { get; init; } = new();
        public AzureHealthCheckOptions HealthCheckOptions { get; init; } = new();
        public AzureRetryOptions RetryOptions { get; init; } = new();
    

        public override string SectionKeyName => "BlobManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(BlobClientOptions, fullSectionName, nameof(BlobClientOptions));
            InitializeChild(TransferOptions, fullSectionName, nameof(TransferOptions));
            InitializeChild(SasOptions, fullSectionName, nameof(SasOptions));
            InitializeChild(DataProtectionOptions, fullSectionName, nameof(DataProtectionOptions));
            InitializeChild(CachingOptions, fullSectionName, nameof(CachingOptions));
            InitializeChild(HealthCheckOptions, fullSectionName, nameof(HealthCheckOptions));
            InitializeChild(RetryOptions, fullSectionName, nameof(RetryOptions));
        }
    }
}
