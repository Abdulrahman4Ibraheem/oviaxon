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
    internal sealed class AzureSdkRetryOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "RetryOptions";
        /// <summary>Azure.Core.RetryOptions.MaxRetries.</summary>
        public int? MaxRetries { get; init; }
        /// <summary>Azure.Core.RetryOptions.Delay.</summary>
        public TimeSpan? Delay { get; init; }
        /// <summary>Azure.Core.RetryOptions.MaxDelay.</summary>
        public TimeSpan? MaxDelay { get; init; }
        /// <summary>Azure.Core.RetryOptions.Mode.</summary>
        public string? Mode { get; init; } // Official Azure.Core.RetryMode names: Exponential or Fixed.
        /// <summary>Azure.Core.RetryOptions.NetworkTimeout.</summary>
        public TimeSpan? NetworkTimeout { get; init; }
    }
}
