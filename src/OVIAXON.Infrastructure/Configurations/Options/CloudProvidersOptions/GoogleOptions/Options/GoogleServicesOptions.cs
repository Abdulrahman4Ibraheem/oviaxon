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

    internal sealed class GoogleServicesOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Services;

        public override string SectionKeyName => "ServicesManagers";


        // ─── Convenience accessors (kept for backward-compat during migration) ────────────────

        // 1 - SecretsManagerOptions Manager
        public GoogleSecretsManagerOptions SecretsManagerOptions { get; set; } = new();

        // 2 - Keys Manager
        public GoogleKeysManagerOptions KeysManagerOptions { get; set; } = new();

        // 3 - CertificatesManagerOptions Manager
        public GoogleCertificatesManagerOptions CertificatesManagerOptions { get; set; } = new();

        // 4 - System Configurations Manager
        public GoogleParameterManagerOptions ParameterManagerOptions { get; set; } = new();

        // 5 - Images Videos Bytes Files Manager
        public GoogleStorageManagerOptions StorageManagerOptions { get; set; } = new();

        // 6 - Structures NoSql Documents Jsons Manager
        public GoogleFirestoreManagerOptions FirestoreManagerOptions { get; set; } = new();
        public GoogleDatastoreManagerOptions DatastoreManagerOptions { get; set; } = new();

        // 7 - Queues Manager
        public GoogleCloudTasksManagerOptions CloudTasksManagerOptions { get; set; } = new();

        // 8 - Events Subscriptions Notifications Manager
        public GooglePubSubManagerOptions PubSubManagerOptions { get; set; } = new();

        // 9 - SecurityOptions Identity Manager
        public GoogleIamCredentialsManagerOptions IamCredentialsManagerOptions { get; set; } = new();
        public GoogleSecurityCommandCenterManagerOptions SecurityCommandCenterManagerOptions { get; set; } = new();
        public GoogleMonitoringManagerOptions MonitoringManagerOptions { get; set; } = new();

        // 10 - NetworkOptions ComputeManagerOptions Manager
        public GoogleComputeManagerOptions ComputeManagerOptions { get; set; } = new();
        public GoogleNetworksManagerOptions NetworksManagerOptions { get; set; } = new();

        // 11 - App Control Resources Manager
        public GoogleResourceManagerOptions ResourceManagerOptions { get; set; } = new();


        protected override void InitializeChildren(string fullSectionName)
        {
            SecretsManagerOptions.Initialize($"{fullSectionName}:{nameof(SecretsManagerOptions)}");
            KeysManagerOptions.Initialize($"{fullSectionName}:{nameof(KeysManagerOptions)}");
            CertificatesManagerOptions.Initialize($"{fullSectionName}:{nameof(CertificatesManagerOptions)}");
            ParameterManagerOptions.Initialize($"{fullSectionName}:{nameof(ParameterManagerOptions)}");
            StorageManagerOptions.Initialize($"{fullSectionName}:{nameof(StorageManagerOptions)}");
            FirestoreManagerOptions.Initialize($"{fullSectionName}:{nameof(FirestoreManagerOptions)}");
            DatastoreManagerOptions.Initialize($"{fullSectionName}:{nameof(DatastoreManagerOptions)}");
            CloudTasksManagerOptions.Initialize($"{fullSectionName}:{nameof(CloudTasksManagerOptions)}");
            PubSubManagerOptions.Initialize($"{fullSectionName}:{nameof(PubSubManagerOptions)}");
            IamCredentialsManagerOptions.Initialize($"{fullSectionName}:{nameof(IamCredentialsManagerOptions)}");
            SecurityCommandCenterManagerOptions.Initialize($"{fullSectionName}:{nameof(SecurityCommandCenterManagerOptions)}");
            MonitoringManagerOptions.Initialize($"{fullSectionName}:{nameof(MonitoringManagerOptions)}");
            ComputeManagerOptions.Initialize($"{fullSectionName}:{nameof(ComputeManagerOptions)}");
            NetworksManagerOptions.Initialize($"{fullSectionName}:{nameof(NetworksManagerOptions)}");
            ResourceManagerOptions.Initialize($"{fullSectionName}:{nameof(ResourceManagerOptions)}");
        }

    }

}
