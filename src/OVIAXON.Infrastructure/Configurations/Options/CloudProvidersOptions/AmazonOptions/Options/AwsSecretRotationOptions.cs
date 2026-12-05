using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsSecretRotationOptions : OptionsNodeBase
    {
        public bool Enabled { get; init; }
        public TimeSpan RotationInterval { get; init; } = TimeSpan.FromDays(90);
        public TimeSpan WarningWindow { get; init; } = TimeSpan.FromDays(14);
        public bool NotifyOnRotation { get; init; } = true;
    }
}