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

    internal sealed class GoogleBatchOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "BatchOptions";

        /// <summary>Global default; per-service hard limits still apply.</summary>
        public int MaxBatchSize { get; set; } = 1000;

        /// <summary>Must not exceed the service's MaxConcurrentRequests.</summary>
        public int MaxBatchConcurrency { get; set; } = 16;
    }

}
