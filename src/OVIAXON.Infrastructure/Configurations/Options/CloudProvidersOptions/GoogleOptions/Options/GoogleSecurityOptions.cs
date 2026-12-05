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

    internal sealed class GoogleSecurityOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Security;

        public override string SectionKeyName => "SecurityOptions";

        public bool RequireHttps { get; set; } = true;
        public bool AllowInsecureLocalEndpoints { get; set; }
        public GoogleEndpointSecurityOptions EndpointSecurityPolicyOptions { get; set; } = new();
        public GoogleCredentialFileSecurityOptions CredentialFileSecurityPolicyOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            EndpointSecurityPolicyOptions.Initialize($"{fullSectionName}:{nameof(EndpointSecurityPolicyOptions)}");
            CredentialFileSecurityPolicyOptions.Initialize($"{fullSectionName}:{nameof(CredentialFileSecurityPolicyOptions)}");
        }
    }

}
