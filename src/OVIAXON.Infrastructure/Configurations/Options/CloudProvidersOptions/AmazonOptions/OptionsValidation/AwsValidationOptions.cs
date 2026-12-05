using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsValidationOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Validation;
        public bool FailFast { get; init; }
        public bool WarnOnly { get; init; }
        public bool ValidateOnStart { get; init; } = true;
        public bool LogValidationResults { get; init; } = true;

        /// <summary>Enable online validation (e.g., StsManagerOptions GetCallerIdentity) at startup.</summary>
        public bool EnableOnlineValidation { get; init; }
    }
}