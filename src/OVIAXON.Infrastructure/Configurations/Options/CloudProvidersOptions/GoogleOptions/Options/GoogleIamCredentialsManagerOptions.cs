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

    internal sealed class GoogleIamCredentialsManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.IamCredentialsManager;

        public override string SectionKeyName => "IamCredentialsManagerOptions";

        public string? DefaultServiceAccount { get; set; }
        public List<string> DefaultScopes { get; set; } = [];
        public TimeSpan DefaultAccessTokenLifetime { get; set; } = TimeSpan.FromHours(1);
        public bool AllowExtendedAccessTokenLifetime { get; set; }
        public bool EnableIdTokenGeneration { get; set; }
        public string? DefaultIdTokenAudience { get; set; }
        public bool IncludeEmail { get; set; }
    }

}
