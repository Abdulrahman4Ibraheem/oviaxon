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

    internal sealed class GoogleComputeEngineOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.ComputeEngine;

        public override string SectionKeyName => "ComputeEngineOptions";

        public static readonly TimeSpan DefaultMetadataServerTimeout = TimeSpan.FromSeconds(3);
        public TimeSpan MetadataServerTimeout { get; set; } = DefaultMetadataServerTimeout;
        public int MetadataServerRetryCount { get; set; } = 3;

    }

}
