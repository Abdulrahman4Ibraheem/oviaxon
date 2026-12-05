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

    internal sealed class GoogleKeysManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.KeysManager;

        public override string SectionKeyName => "KeysManagerOptions";

        public string? KeyRingId { get; set; }
        public string? CryptoKeyId { get; set; }
        public string? CryptoKeyVersionId { get; set; }
        public GoogleKmsProtectionLevel ExpectedProtectionLevel { get; set; } = GoogleKmsProtectionLevel.Software;
    }

}
