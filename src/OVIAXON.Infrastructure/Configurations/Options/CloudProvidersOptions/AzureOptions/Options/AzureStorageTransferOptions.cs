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
    /// <summary>Azure.Storage.StorageTransferOptions names and semantics.</summary>
    internal sealed class AzureStorageTransferOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "TransferOptions";
        public long? InitialTransferSize { get; init; }
        public long? MaximumTransferSize { get; init; }
        public int? MaximumConcurrency { get; init; }
    }
}
