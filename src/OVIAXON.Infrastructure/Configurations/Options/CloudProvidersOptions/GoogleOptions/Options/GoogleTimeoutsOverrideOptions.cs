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

    internal sealed class GoogleTimeoutsOverrideOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "TimeoutsOverrideOptions";

        public TimeSpan? DefaultRequestTimeout { get; set; }
        public TimeSpan? CredentialAcquisitionTimeout { get; set; }
        public TimeSpan? MetadataServerTimeout { get; set; }
        public TimeSpan? HealthCheckTimeout { get; set; }
        public TimeSpan CleanupTimeout { get; set; }
        public TimeSpan? ShutdownGracePeriod { get; set; }

    }

}
