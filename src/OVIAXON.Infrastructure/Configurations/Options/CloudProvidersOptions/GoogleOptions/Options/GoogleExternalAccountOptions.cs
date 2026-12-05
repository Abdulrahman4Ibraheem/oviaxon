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

    internal sealed class GoogleExternalAccountOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.ExternalAccount;

        public override string SectionKeyName => "ExternalAccountOptions";

        public GoogleExternalAccountKind Kind { get; set; } = GoogleExternalAccountKind.Workload;
        public string? Audience { get; set; }
        public string SubjectTokenType { get; set; } = GoogleSubjectTokenTypes.Jwt;
        public GoogleStsEndpointOptions StsEndpointOptions { get; set; } = new();

        public GoogleExternalAccountSourceType SourceType { get; set; } = GoogleExternalAccountSourceType.File;
        public GoogleExternalAccountCredentialFormat Format { get; set; } = GoogleExternalAccountCredentialFormat.Text;
        public string? SubjectTokenFieldName { get; set; }

        public string? SourceFilePath { get; set; }
        public string? SourceUrl { get; set; }
        public Dictionary<string, string> SourceUrlHeaders { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);

        public GoogleAwsCredentialSourceOptions AwsCredentialSourceOptions { get; set; } = new();

        public string? ExecutablePath { get; set; }
        public List<string> ExecutableArguments { get; set; } = [];
        public TimeSpan? ExecutableTimeout { get; set; }
        public string? ExecutableOutputFile { get; set; }
        public TimeSpan? ExecutableInteractiveTimeout { get; set; }

        public string? ServiceAccountImpersonationUrl { get; set; }
        public TimeSpan? ServiceAccountTokenLifetime { get; set; }
        public string? WorkforcePoolUserProject { get; set; }

        public GoogleExternalAccountSecurityOptions SecurityOptions { get; set; } = new();
        public GoogleCredentialFileSecurityOptions CredentialFileSecurityOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            StsEndpointOptions.Initialize($"{fullSectionName}:{nameof(StsEndpointOptions)}");
            AwsCredentialSourceOptions.Initialize($"{fullSectionName}:{nameof(AwsCredentialSourceOptions)}");
            SecurityOptions.Initialize($"{fullSectionName}:{nameof(SecurityOptions)}");
            CredentialFileSecurityOptions.Initialize($"{fullSectionName}:{nameof(CredentialFileSecurityOptions)}");
        }

    }

}
