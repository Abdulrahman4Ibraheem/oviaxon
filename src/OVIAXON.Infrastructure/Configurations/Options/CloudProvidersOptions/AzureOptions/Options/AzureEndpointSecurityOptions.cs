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
    internal sealed class AzureEndpointSecurityOptions : OptionsNodeBase {
        public bool EnforceAllowedHosts { get; init; } = true;
        public IReadOnlySet<string> GloballyAllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "*.vault.azure.net",
                "*.vault.azure.cn",
                "*.vault.usgovcloudapi.net",
                "*.azconfig.io",
                "*.management.azure.com",
                "login.microsoftonline.com",
                "login.microsoftonline.us",
                "login.microsoftonline.de",
                "login.chinacloudapi.cn"
            };
        public IReadOnlySet<int> AllowedPorts { get; init; } = new HashSet<int> { 443 };
        public bool RejectIpLiterals { get; init; } = true;
        public bool RejectPrivateRanges { get; init; } = true;
    

        public override string SectionKeyName => "EndpointSecurityOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
