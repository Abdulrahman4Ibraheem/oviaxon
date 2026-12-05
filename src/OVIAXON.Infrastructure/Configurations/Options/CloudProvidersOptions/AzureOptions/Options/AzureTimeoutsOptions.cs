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
    internal sealed class AzureTimeoutsOptions : OptionsNodeBase {
        public const string SectionName = AzureConfigurationPaths.Timeouts;
        public TimeSpan DefaultRequestTimeout { get; init; } = TimeSpan.FromSeconds(100);
        public TimeSpan CredentialAcquisitionTimeout { get; init; } = TimeSpan.FromSeconds(30);
        public TimeSpan HealthCheckTimeout { get; init; } = TimeSpan.FromSeconds(5);
        public TimeSpan ShutdownGracePeriod { get; init; } = TimeSpan.FromSeconds(10);
    

        public override string SectionKeyName => "TimeoutsOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
