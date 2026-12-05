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
    public enum AzureKeyVaultAuthMode
    {
        /// <summary>Inherit the credential from AzureCloudOptions.AuthenticationOptions.</summary>
        InheritFromRoot = 0,

        /// <summary>Use a dedicated credential just for KeyVault Vault.</summary>
        Dedicated = 1,

        /// <summary>Use Managed Identity explicitly for KeyVault Vault.</summary>
        ManagedIdentity = 2
    }
}
