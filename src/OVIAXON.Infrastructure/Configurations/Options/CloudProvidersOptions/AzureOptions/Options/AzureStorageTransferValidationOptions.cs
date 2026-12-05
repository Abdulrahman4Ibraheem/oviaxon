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
    internal sealed class AzureStorageTransferValidationOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "TransferValidation";
        public AzureStorageUploadTransferValidationOptions Upload { get; init; } = new();
        public AzureStorageDownloadTransferValidationOptions Download { get; init; } = new();
        protected override void InitializeChildren(string fullSectionName)
        {
            InitializeChild(Upload, fullSectionName, nameof(Upload));
            InitializeChild(Download, fullSectionName, nameof(Download));
        }
    }
}
