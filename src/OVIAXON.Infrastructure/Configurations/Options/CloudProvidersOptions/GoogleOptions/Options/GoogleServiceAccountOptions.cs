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

    internal sealed class GoogleServiceAccountOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.ServiceAccount;

        public override string SectionKeyName => "ServiceAccountOptions";

        public GoogleServiceAccountKeySource KeySource { get; set; } = GoogleServiceAccountKeySource.FilePath;
        public string? FilePath { get; set; }
        public SecretReferenceOptions? JsonSecretReference { get; set; }
        public SecretReferenceOptions? Base64SecretReference { get; set; }
        public bool UseJwtAccessWithScopes { get; set; } = true;
        public GoogleCredentialFileSecurityOptions CredentialFileSecurityOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            JsonSecretReference?.Initialize($"{fullSectionName}:{nameof(JsonSecretReference)}");
            Base64SecretReference?.Initialize($"{fullSectionName}:{nameof(Base64SecretReference)}");
            CredentialFileSecurityOptions.Initialize($"{fullSectionName}:{nameof(CredentialFileSecurityOptions)}");
        }

    }

}
