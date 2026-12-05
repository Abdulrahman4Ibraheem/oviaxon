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

    internal static class GoogleManagedServiceHostRegistry
    {
        private static readonly FrozenDictionary<string, FrozenSet<string>> Hosts =
            new Dictionary<string, FrozenSet<string>>(StringComparer.OrdinalIgnoreCase)
            {
                [nameof(GoogleSecretsManagerOptions)] = Set("secretmanager.googleapis.com", "secretmanager.sandbox.googleapis.com", "secretmanager.googleapis.com.cn", "secretmanager.*.rep.googleapis.com"),
                [nameof(GoogleParameterManagerOptions)] = Set("parametermanager.googleapis.com", "parametermanager.*.rep.googleapis.com"),
                [nameof(GoogleKeysManagerOptions)] = Set("cloudkms.googleapis.com", "cloudkms.sandbox.googleapis.com"),
                [nameof(GoogleCertificatesManagerOptions)] = Set("certificatemanager.googleapis.com", "certificatemanager.sandbox.googleapis.com"),
                [nameof(GoogleStorageManagerOptions)] = Set("storage.googleapis.com", "storage.sandbox.googleapis.com"),
                [nameof(GoogleFirestoreManagerOptions)] = Set("firestore.googleapis.com", "firestore.sandbox.googleapis.com"),
                [nameof(GoogleDatastoreManagerOptions)] = Set("datastore.googleapis.com"),
                [nameof(GoogleCloudTasksManagerOptions)] = Set("cloudtasks.googleapis.com"),
                [nameof(GooglePubSubManagerOptions)] = Set("pubsub.googleapis.com", "pubsub.sandbox.googleapis.com"),
                [nameof(GoogleIamCredentialsManagerOptions)] = Set("iamcredentials.googleapis.com"),
                [nameof(GoogleSecurityCommandCenterManagerOptions)] = Set("securitycenter.googleapis.com"),
                [nameof(GoogleMonitoringManagerOptions)] = Set("monitoring.googleapis.com"),
                [nameof(GoogleComputeManagerOptions)] = Set("compute.googleapis.com"),
                [nameof(GoogleNetworksManagerOptions)] = Set("compute.googleapis.com"),
                [nameof(GoogleResourceManagerOptions)] = Set("cloudresourcemanager.googleapis.com")
            }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

        public static FrozenSet<string> GetHosts(string serviceName) =>
            Hosts.TryGetValue(serviceName, out FrozenSet<string>? hosts)
                ? hosts
                : Array.Empty<string>().ToFrozenSet(StringComparer.OrdinalIgnoreCase);

        private static FrozenSet<string> Set(params string[] values) =>
            values.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
    }

}
