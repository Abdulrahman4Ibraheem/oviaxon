using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsCredentialFileSecurityOptions : OptionsNodeBase
    {
        public bool RequireAbsolutePath { get; init; } = true;
        public bool RequireExistingFile { get; init; } = true;
        public bool RequireRegularFile { get; init; } = true;
        public bool RejectDirectoryTraversal { get; init; } = true;
        public bool RejectSymlinks { get; init; } = true;

        /// <summary>Restrict credential files to a whitelist of directories.</summary>
        public IReadOnlyList<string> AllowedDirectories { get; init; } = Array.Empty<string>();
        public bool RequireAllowedDirectory { get; init; }

        public long? MaxFileSizeBytes { get; init; }

        /// <summary>Require POSIX read-only permissions (no world/group write).</summary>
        public bool RequireReadOnlyFile { get; init; }

        /// <summary>Reject files with overly-permissive Unix modes (e.g., 0644 on secrets).</summary>
        public bool EnforceStrictUnixPermissions { get; init; }
    }
}