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
    internal sealed class AzureStorageRequest100ContinueOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "Request100ContinueOptions";
        public TimeSpan? AutoInterval { get; init; }
        public long? ContentLengthThreshold { get; init; }
        public string? Mode { get; init; } // Official enum names: Auto, Enabled, Disabled.
    }
}
