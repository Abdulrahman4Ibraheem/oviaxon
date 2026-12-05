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
    internal sealed class AzureAppConfigurationKeyVaultOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "KeyVaultOptions";
        public TimeSpan? SecretRefreshInterval { get; init; }
        public IReadOnlyDictionary<string, TimeSpan> PerSecretRefreshIntervals { get; init; } =
            new Dictionary<string, TimeSpan>(StringComparer.OrdinalIgnoreCase);
        public string? SecretClientRegistrationKey { get; init; }
    }
}
