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

    internal sealed class GoogleValidationOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Validation;

        public override string SectionKeyName => "ValidationOptions";

        public GoogleValidationMode Mode { get; set; } = GoogleValidationMode.Strict;
        public GoogleValidationTrigger Trigger { get; set; } = GoogleValidationTrigger.Startup;
        public bool LogValidationResults { get; set; } = true;

        /// <summary>
        /// When true, apply strict shape validation to well-known JSON fields
        /// (e.g., client_email must contain '@', private_key must be PEM).
        /// Default: false to avoid rejecting legacy credentials.
        /// </summary>
        public bool ValidateFieldShapes { get; set; }
    }

}
