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

    internal sealed class GoogleExternalAccountAuthorizedUserOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.ExternalAccountAuthorizedUser;

        public override string SectionKeyName => "ExternalAccountAuthorizedUserOptions";

        public SecretReferenceOptions? JsonSecretReference { get; set; }
        public string? InlineJson { get; set; }
        public bool AllowInlineJson { get; set; }
        protected override void InitializeChildren(string fullSectionName)
        {
            JsonSecretReference?.Initialize($"{fullSectionName}:{nameof(JsonSecretReference)}");
        }

    }

}
