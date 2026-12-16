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

    internal sealed class GoogleConcurrencyLimiterOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "ConcurrencyLimiterOptions";

        /// <summary>false = no local limit.</summary>
        public bool Enabled { get; set; } = true;   // كان false: عدم التفعيل افتراضياً يعني بلا حماية

        public int MaxParallelizationConcurrentRequests { get; set; } = 32;   // كان MaxParallelizationConcurrentRequests = 50
        public int MaxQueuedActionsRequests { get; set; } = 100;
        public TimeSpan MaxQueueWait { get; set; } = TimeSpan.FromSeconds(30);
    }

}
