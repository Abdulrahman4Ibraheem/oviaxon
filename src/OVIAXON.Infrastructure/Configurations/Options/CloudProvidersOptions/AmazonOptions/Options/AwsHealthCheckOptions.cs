using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{


    internal sealed class AwsHealthCheckOptions : OptionsNodeBase
    {
        public AwsHealthCheckMode Mode { get; init; } = AwsHealthCheckMode.None;
        public TimeSpan Interval { get; init; } = TimeSpan.FromSeconds(30);
        public int FailureThreshold { get; init; } = 3;
    }
}