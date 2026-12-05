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

    internal sealed class GoogleImpersonatedServiceAccountOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.ImpersonatedServiceAccount;

        public override string SectionKeyName => "ImpersonatedServiceAccountOptions";

        public string? TargetPrincipal { get; set; }
        public List<string> DelegateAccounts { get; set; } = [];
        public List<string> Scopes { get; set; } = [];
        public TimeSpan Lifetime { get; set; } = TimeSpan.FromHours(1);
        public bool AllowExtendedLifetime { get; set; }
        public GoogleCredentialSource CredentialSource { get; set; } = GoogleCredentialSource.ApplicationDefault;

    }

}
