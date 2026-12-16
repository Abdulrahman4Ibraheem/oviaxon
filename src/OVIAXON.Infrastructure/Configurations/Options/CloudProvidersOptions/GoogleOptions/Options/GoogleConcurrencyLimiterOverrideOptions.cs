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

    
    internal sealed class GoogleConcurrencyLimiterOverrideOptions : OptionsNodeBase
    {
        
        public override string SectionKeyName => "ConcurrencyLimiterOverrideOptions";

        public bool? Enabled { get; set; }
        public int? MaxParallelizationConcurrentRequests { get; set; }      // كان MaxParallelization
        public int? MaxQueuedActionsRequests { get; set; }          // كان MaxQueuedActionsRequests
        public TimeSpan? MaxQueueWait { get; set; }

    }
}
