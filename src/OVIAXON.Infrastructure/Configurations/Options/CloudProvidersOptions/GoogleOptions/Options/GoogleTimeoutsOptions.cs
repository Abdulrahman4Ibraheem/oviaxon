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

    internal sealed class GoogleTimeoutsOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Timeouts;

        public override string SectionKeyName => "TimeoutsOptions";

        public TimeSpan DefaultRequestTimeout { get; set; } = TimeSpan.FromSeconds(30);
        public TimeSpan CredentialAcquisitionTimeout { get; set; } = TimeSpan.FromSeconds(15);
        public TimeSpan MetadataServerTimeout { get; set; } = TimeSpan.FromSeconds(3);
        public TimeSpan HealthCheckTimeout { get; set; } = TimeSpan.FromSeconds(5);
        public TimeSpan ShutdownGracePeriod { get; set; } = TimeSpan.FromSeconds(10);

    }

}
