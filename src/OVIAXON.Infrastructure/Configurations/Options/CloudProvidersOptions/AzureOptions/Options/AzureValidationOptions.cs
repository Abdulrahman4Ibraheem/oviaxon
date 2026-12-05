#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    internal sealed class AzureValidationOptions : OptionsNodeBase
    {
        public const string SectionName = AzureConfigurationPaths.Validation;
        public override string SectionKeyName => "ValidationOptions";
        public AzureValidationMode Mode { get; init; } = AzureValidationMode.Strict;
        public AzureValidationTrigger Trigger { get; init; } = AzureValidationTrigger.Startup;
        public bool LogValidationResults { get; init; } = true;
        public bool ValidateFieldShapes { get; init; } = true;
        public bool ValidateOnStart { get; init; } = true;

    }
}
