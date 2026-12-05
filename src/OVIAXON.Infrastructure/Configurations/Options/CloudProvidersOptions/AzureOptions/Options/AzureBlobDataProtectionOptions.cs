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
    /// <summary>Storage-account data-protection controls; these are management-plane policies, not BlobClientOptions.</summary>
    internal sealed class AzureBlobDataProtectionOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "DataProtectionOptions";
        public bool EnableSoftDelete { get; init; } = true;
        public int SoftDeleteRetentionDays { get; init; } = 7;
        public bool EnableContainerSoftDelete { get; init; } = true;
        public int? ContainerSoftDeleteRetentionDays { get; init; }
        public bool EnableVersioning { get; init; } = true;
        public bool EnableBlobChangeFeed { get; init; }
        public bool EnablePointInTimeRestore { get; init; }
        public bool EnableContainerVersioning { get; init; }
    }
}
