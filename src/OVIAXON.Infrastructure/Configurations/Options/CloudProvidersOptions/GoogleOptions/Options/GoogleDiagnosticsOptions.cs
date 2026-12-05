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

    internal sealed class GoogleDiagnosticsOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Diagnostics;

        public override string SectionKeyName => "DiagnosticsOptions";

        public bool IsLoggingEnabled { get; init; } = true;
        public bool IsGrpcLoggingEnabled { get; set; }
        public bool AllowCredentialPathLogging { get; set; }
        public bool IsLogRequestContentEnabled { get; set; }
        public bool IsLogResponseContentEnabled { get; set; }
        public GoogleLogLevel MinimumLevel { get; set; } = GoogleLogLevel.Information;
        public bool RedactSensitiveHeaders { get; set; } = true;
        public bool RedactSensitiveQueryStrings { get; set; } = true;
        public HashSet<string> _sensitiveHeaders = GoogleSensitiveHeaderNames.CreateDefault();

        public HashSet<string> SensitiveHeaders
        {
            get => _sensitiveHeaders;
            set => _sensitiveHeaders = value is null
                ? _sensitiveHeaders
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        public HashSet<string> _sensitiveQueryParameters =
            new(StringComparer.OrdinalIgnoreCase) 
            {
                "key",
                "access_token" 
            };

        public HashSet<string> SensitiveQueryParameters
        {
            get => _sensitiveQueryParameters;
            set => _sensitiveQueryParameters = value is null
                ? _sensitiveQueryParameters
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        public bool IncludeCorrelationId { get; set; } = true;

    }

}
