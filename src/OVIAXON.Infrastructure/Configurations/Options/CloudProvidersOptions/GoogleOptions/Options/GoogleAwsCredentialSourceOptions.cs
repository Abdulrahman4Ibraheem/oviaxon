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

    internal sealed class GoogleAwsCredentialSourceOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.AwsCredentialSource;

        public override string SectionKeyName => "AwsCredentialSourceOptions";

        public string EnvironmentId { get; set; } = GoogleExternalAccountDefaults.AwsEnvironmentId;
        public string RegionUrl { get; set; } = GoogleExternalAccountDefaults.AwsRegionUrlDefault;
        public string CredentialUrl { get; set; } = GoogleExternalAccountDefaults.AwsCredentialUrlDefault;
        public string Imdsv2SessionTokenUrl { get; set; } = GoogleExternalAccountDefaults.AwsImdsv2SessionTokenUrlDefault;
        public string RegionalCredentialVerificationUrl { get; set; } =
            GoogleExternalAccountDefaults.AwsRegionalCredentialVerificationUrlDefault;
        public bool RequireImdsv2 { get; set; } = true;

    }

}
