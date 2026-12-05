#nullable enable

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Binary;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal sealed class GoogleStorageManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.StorageManager;

        public override string SectionKeyName => "StorageManagerOptions";

        public string? DefaultBucket { get; set; }
        public List<string> RequiredBuckets { get; set; } = [];
        public string? DefaultStorageClass { get; set; } = "STANDARD";
        public string? DefaultLocation { get; set; }
        public bool EnableVersioning { get; set; } = true;
        public bool EnableUniformBucketLevelAccess { get; set; } = true;
        public bool EnablePublicAccessPrevention { get; set; } = true;
        public int SoftDeleteRetentionDays { get; set; } = 7;
        public string? DefaultKmsKeyName { get; set; }
        public bool EnableAutoclass { get; set; }
        public bool EnableRequesterPays { get; set; }
        public GoogleBucketRetentionOptions BucketRetentionOptions { get; set; } = new();
        public GoogleStorageIpFilterOptions StorageIpFilterOptions { get; set; } = new();
        public TimeSpan? DefaultPresignedUrlExpiry { get; set; } = TimeSpan.FromMinutes(15);
        public long ResumableUploadThresholdBytes { get; set; } = 16L * 1024 * 1024;
        public int MaxConcurrentUploads { get; set; } = 8;

        protected override void InitializeChildren(string fullSectionName)
        {
            base.InitializeChildren(fullSectionName);
            BucketRetentionOptions.Initialize($"{fullSectionName}:{nameof(BucketRetentionOptions)}");
            StorageIpFilterOptions.Initialize($"{fullSectionName}:{nameof(StorageIpFilterOptions)}");
        }
    }

}
