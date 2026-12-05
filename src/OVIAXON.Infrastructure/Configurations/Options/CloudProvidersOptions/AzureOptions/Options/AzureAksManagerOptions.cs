using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{


    // --- AzureAksManagerOptions.cs ---
    internal sealed class AzureAksManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AzureConfigurationPaths.Root + ":AksManagerOptions";
        public bool Enabled { get; init; }
        public string? SubscriptionId { get; init; }
        public string? DefaultResourceGroup { get; init; }
        public string? DefaultClusterName { get; init; }
        public string? DefaultNodePool { get; init; }
        public bool EnablePrivateCluster { get; init; } = true;
        public bool EnableAzureRbac { get; init; } = true;


        public override string SectionKeyName => "AksManagerOptions";
        protected override void InitializeChildren(string fullSectionName)
        {

        }
    }


}
