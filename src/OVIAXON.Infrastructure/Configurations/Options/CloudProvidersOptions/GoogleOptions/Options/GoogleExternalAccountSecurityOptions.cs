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

    internal sealed class GoogleExternalAccountSecurityOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.ExternalAccountSecurity;

        public override string SectionKeyName => "ExternalAccountSecurityOptions";

        public bool AllowMetadataEndpoints { get; set; }
        public bool RequireAllowedSourceHost { get; set; } = true;
        
        
        private HashSet<string> _allowedTokenHosts =
            new(StringComparer.OrdinalIgnoreCase) { "sts.googleapis.com" };

        public HashSet<string> AllowedTokenHosts
        {
            get => _allowedTokenHosts;
            set => _allowedTokenHosts = value is null
                ? _allowedTokenHosts
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Required when RequireAllowedSourceHost = true and SourceType = Url.
        /// Seeded with common CI/CD identity providers as safe starting points.
        /// Users MUST explicitly add their own hosts.
        /// </summary>
        private HashSet<string> _allowedSourceHosts =
            new(StringComparer.OrdinalIgnoreCase)
            {
                // Common CI/CD providers — conservative defaults.
                // Users should audit and remove any they don't use.
                "token.actions.githubusercontent.com",         // GitHub Actions
                "gitlab.com",                                  // GitLab CI
                "oidc.azure.com"                               // Azure DevOps
            };

        public HashSet<string> AllowedSourceHosts
        {
            get => _allowedSourceHosts;
            set => _allowedSourceHosts = value is null
                ? _allowedSourceHosts
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        public bool AllowExecutable { get; set; }
        public bool RequireSignedExecutable { get; set; }
        
        public HashSet<string> _allowedExecutablePaths =
            new(StringComparer.OrdinalIgnoreCase);

        public HashSet<string> AllowedExecutablePaths
        {
            get => _allowedExecutablePaths;
            set => _allowedExecutablePaths = value is null
                ? _allowedExecutablePaths
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        public bool ValidateAudienceShape { get; set; } = true;
        public TimeSpan? MaxExecutableRuntime { get; set; } = TimeSpan.FromSeconds(30);
        public bool AllowSandboxStsEndpoint { get; set; }
    }

}
