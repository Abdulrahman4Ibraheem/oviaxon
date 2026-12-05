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
    internal sealed class AzureCredentialFileSecurityOptions : OptionsNodeBase {
        public bool RequireAbsolutePath { get; init; } = true;
        public bool RequireExistingFile { get; init; } = true;
        public bool RequireRegularFile { get; init; } = true;
        public bool RejectDirectoryTraversal { get; init; } = true;
        public bool RejectSymlinks { get; init; } = true;
        public IReadOnlyList<string> AllowedDirectories { get; init; } = Array.Empty<string>();
        public bool RequireAllowedDirectory { get; init; }
        public long? MaxFileSizeBytes { get; init; }
        public bool RequireReadOnlyFile { get; init; }
    

        public override string SectionKeyName => "CredentialFileSecurityOptions";
        protected override void InitializeChildren(string fullSectionName)
        {
        }
    }
}
