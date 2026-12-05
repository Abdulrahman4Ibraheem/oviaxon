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
    internal sealed class AzureHealthCheckOptions : OptionsNodeBase {
        public AzureHealthCheckMode Mode { get; init; } = AzureHealthCheckMode.None;
        public TimeSpan Interval { get; init; } = TimeSpan.FromSeconds(30);
        public int FailureThreshold { get; init; } = 3;
    

        public override string SectionKeyName => "HealthCheckOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
