#nullable enable

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Binary;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;


namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal sealed class GoogleCredentialFileSecurityOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "CredentialFileSecurityOptions";

        public bool RequireAbsolutePath { get; set; } = true;
        public bool RequireExistingFile { get; set; } = true;
        public bool RequireRegularFile { get; set; } = true;
        public bool RejectDirectoryTraversal { get; set; } = true;
        public bool RejectSymlinks { get; set; } = true;
        public List<string> AllowedDirectories { get; set; } = [];
        public long? MaxFileSizeBytes { get; set; } = 10L * 1024 * 1024;
        public bool ValidateJsonContent { get; set; } = true;
        public bool RequireReadOnlyFile { get; set; } = true;
        public bool RequireOwnerOnlyPermissions { get; set; }

    }

}
