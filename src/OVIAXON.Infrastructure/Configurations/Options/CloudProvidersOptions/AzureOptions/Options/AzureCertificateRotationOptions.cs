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
    internal sealed class AzureCertificateRotationOptions : OptionsNodeBase {
        public bool Enabled { get; init; }
        public TimeSpan RotationInterval { get; init; } = TimeSpan.FromDays(365);
        public TimeSpan ExpiryWarningWindow { get; init; } = TimeSpan.FromDays(30);
        public bool NotifyBeforeExpiry { get; init; } = true;
        public bool AutoRenew { get; init; }
    

        public override string SectionKeyName => "CertificateRotationOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
