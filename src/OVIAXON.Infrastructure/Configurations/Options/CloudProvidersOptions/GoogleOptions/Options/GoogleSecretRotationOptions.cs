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

    internal sealed class GoogleSecretRotationOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SecretRotationOptions";

        public bool Enabled { get; set; }
        public TimeSpan RotationInterval { get; set; } = TimeSpan.FromDays(90);
        public TimeSpan WarningWindow { get; set; } = TimeSpan.FromDays(14);
        public bool NotifyOnRotation { get; set; } = true;
    }

}
