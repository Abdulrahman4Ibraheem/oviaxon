using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsProxyOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Proxy;
        public bool Enabled { get; init; }
        public string? Host { get; init; }
        public int? Port { get; init; }
        public string? Username { get; init; }
        public SecretReferenceOptions PasswordSecretReference { get; init; } = new();
        public bool BypassOnLocal { get; init; } = true;
        public bool UseDefaultCredentials { get; init; }
        public IReadOnlyList<string> BypassList { get; init; } = Array.Empty<string>();
    }
}