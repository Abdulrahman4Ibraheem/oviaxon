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

    internal sealed class GoogleCloudOptions : OptionsNodeBase
    {

        // ① المسار الثابت (للتوافق مع GoogleConfigurationPaths)
        public const string SectionName = GoogleConfigurationPaths.Root;

        // ② المقطع النسبي
        public override string SectionKeyName => "GoogleCloud";


        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Cloud deployment label ("Production", "Staging", ...). This is a labeling concern only.
        /// The host environment remains authoritative for behavior.
        /// </summary>
        public string? DeploymentLabel { get; set; }
        public GoogleDeploymentEnvironment Environment { get; set; } = GoogleDeploymentEnvironment.Unknown;

        public GoogleDefaultsOptions DefaultsOptions { get; set; } = new();
        public GoogleAuthenticationOptions AuthenticationOptions { get; set; } = new();

        public GoogleClientOptions ClientOptions { get; set; } = new();
        public GoogleRetryOptions RetryOptions { get; set; } = new();
        public GoogleNetworkOptions NetworkOptions { get; set; } = new();
        public GoogleSecurityOptions SecurityOptions { get; set; } = new();
        public GoogleResilienceOptions ResilienceOptions { get; set; } = new();
        public GoogleTimeoutsOptions TimeoutsOptions { get; set; } = new();
        public GoogleDiagnosticsOptions DiagnosticsOptions { get; set; } = new();
        public GoogleTelemetryOptions TelemetryOptions { get; set; } = new();
        public GoogleQuotaOptions QuotaOptions { get; set; } = new();
        public GoogleKillSwitchOptions KillSwitchOptions { get; set; } = new();
        public GoogleValidationOptions ValidationOptions { get; set; } = new();

        public GoogleServicesOptions ServicesManagers { get; set; } = new();


        protected override void InitializeChildren(string fullSectionName)
        {
            DefaultsOptions.Initialize($"{fullSectionName}:{nameof(DefaultsOptions)}");
            AuthenticationOptions.Initialize($"{fullSectionName}:{nameof(AuthenticationOptions)}");
            ClientOptions.Initialize($"{fullSectionName}:{nameof(ClientOptions)}");

            RetryOptions.Initialize($"{fullSectionName}:{nameof(RetryOptions)}");
            NetworkOptions.Initialize($"{fullSectionName}:{nameof(NetworkOptions)}");
            SecurityOptions.Initialize($"{fullSectionName}:{nameof(SecurityOptions)}");
            ResilienceOptions.Initialize($"{fullSectionName}:{nameof(ResilienceOptions)}");
            TimeoutsOptions.Initialize($"{fullSectionName}:{nameof(TimeoutsOptions)}");
            DiagnosticsOptions.Initialize($"{fullSectionName}:{nameof(DiagnosticsOptions)}");
            TelemetryOptions.Initialize($"{fullSectionName}:{nameof(TelemetryOptions)}");
            QuotaOptions.Initialize($"{fullSectionName}:{nameof(QuotaOptions)}");
            KillSwitchOptions.Initialize($"{fullSectionName}:{nameof(KillSwitchOptions)}");
            ValidationOptions.Initialize($"{fullSectionName}:{nameof(ValidationOptions)}");

            ServicesManagers.Initialize($"{fullSectionName}:{nameof(ServicesManagers)}");
        }

    }

}
