using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsMultiRegionOptions : OptionsNodeBase
    {
        public bool Enabled { get; init; }
        public IReadOnlyList<string> Regions { get; init; } = Array.Empty<string>();
        public string? PrimaryRegion { get; init; }
        public bool FailoverOnUnavailable { get; init; } = true;
    }
}