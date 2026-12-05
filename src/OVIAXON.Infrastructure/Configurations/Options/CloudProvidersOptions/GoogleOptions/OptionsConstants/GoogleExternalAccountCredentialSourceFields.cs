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

    internal static class GoogleExternalAccountCredentialSourceFields
    {

        // File
        public const string File = "file";

        // Url
        public const string Url = "url";
        public const string Headers = "headers";

        // Amazon
        public const string EnvironmentId = "environment_id";
        public const string RegionUrl = "region_url";
        public const string RegionalCredentialVerificationUrl = "regional_cred_verification_url";
        public const string Imdsv2SessionTokenUrl = "imdsv2_session_token_url";

        // Executable
        public const string Command = "command";
        public const string TimeoutMillis = "timeout_millis";
        public const string OutputFile = "output_file";
        public const string InteractiveTimeoutMillis = "interactive_timeout_millis";
        public const string Executable = "executable";

        // Common
        public const string Format = "format";

    }

}
