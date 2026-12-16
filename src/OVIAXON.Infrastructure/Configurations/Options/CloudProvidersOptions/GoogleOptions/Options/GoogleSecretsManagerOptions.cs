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

    internal sealed class GoogleSecretsManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.SecretsManager;

        public override string SectionKeyName => "SecretsManagerOptions";

        public TimeSpan? ReloadInterval { get; set; }
        public GoogleSecretAccessOptions SecretAccessOptions { get; set; } = new();
        public GoogleSecretRotationOptions SecretRotationOptions { get; set; } = new();
        public GoogleSecretFailoverOptions SecretFailoverOptions { get; set; } = new();
        public GoogleSecretsManagerTuningOptions SecretManagerTuningOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            base.InitializeChildren(fullSectionName);
            SecretAccessOptions.Initialize($"{fullSectionName}:{nameof(SecretAccessOptions)}");
            SecretRotationOptions.Initialize($"{fullSectionName}:{nameof(SecretRotationOptions)}");
            SecretFailoverOptions.Initialize($"{fullSectionName}:{nameof(SecretFailoverOptions)}");
            SecretManagerTuningOptions.Initialize($"{fullSectionName}:{nameof(SecretManagerTuningOptions)}"); // جديد
        }


    }


}
