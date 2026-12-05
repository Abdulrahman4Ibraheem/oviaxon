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

    internal sealed class GoogleFirestoreManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.FirestoreManager;

        public override string SectionKeyName => "FirestoreManagerOptions";

        public string DatabaseId { get; set; } = "(default)";
        public bool EnableDeleteProtection { get; set; } = true;
        public GoogleEmulatorMode EmulatorMode { get; set; } = GoogleEmulatorMode.Disabled;
        public GoogleFirestoreClientOptions FirestoreClientOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            base.InitializeChildren(fullSectionName);
            FirestoreClientOptions.Initialize($"{fullSectionName}:{nameof(FirestoreClientOptions)}");
        }
    }

}
