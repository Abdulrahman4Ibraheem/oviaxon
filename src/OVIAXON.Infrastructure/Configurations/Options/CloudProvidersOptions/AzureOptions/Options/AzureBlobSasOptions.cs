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
    /// <summary>Application policy for SAS generation; the actual SAS signature is produced by SDK APIs.</summary>
    internal sealed class AzureBlobSasOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SasOptions";
        public AzureBlobSasKind Kind { get; init; } = AzureBlobSasKind.UserDelegation;
        public TimeSpan DefaultExpiry { get; init; } = TimeSpan.FromMinutes(15);
        public TimeSpan? MaximumExpiry { get; init; }
        public TimeSpan? StartTimeOffset { get; init; }
        public bool RequireHttpsOnly { get; init; } = true;
        public bool RequireUserDelegationForProduction { get; init; } = true;
    }
}
