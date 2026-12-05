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
    internal sealed class AzureCryptographyManagerOptions : OptionsNodeBase {
        /// <summary>Prefer local crypto operations when key material is available locally.</summary>
        public bool PreferLocalCryptography { get; init; } = true;

        /// <summary>Allow remote crypto operations (round-trip to Key Vault).</summary>
        public bool AllowRemoteOperations { get; init; } = true;

        /// <summary>Timeout for a single crypto operation.</summary>
        public TimeSpan OperationTimeout { get; init; } = TimeSpan.FromSeconds(15);

        /// <summary>Enable in-memory caching of public key material.</summary>
        public bool CachePublicKey { get; init; } = true;
    

        public override string SectionKeyName => "CryptographyManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
