using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsTimeoutsOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Timeouts;
        public TimeSpan DefaultRequestTimeout { get; init; } = TimeSpan.FromSeconds(100);
        public TimeSpan ReadWriteTimeout { get; init; } = TimeSpan.FromSeconds(300);
        public TimeSpan CredentialAcquisitionTimeout { get; init; } = TimeSpan.FromSeconds(30);
        public TimeSpan HealthCheckTimeout { get; init; } = TimeSpan.FromSeconds(5);
        public TimeSpan ShutdownGracePeriod { get; init; } = TimeSpan.FromSeconds(10);
    }
}