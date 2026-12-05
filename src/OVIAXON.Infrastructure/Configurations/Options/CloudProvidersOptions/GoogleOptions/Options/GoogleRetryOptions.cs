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

    internal sealed class GoogleRetryOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.Retry;

        public override string SectionKeyName => "RetryOptions";

        public bool Enabled { get; set; } = true;
        public bool OverrideServiceDefaults { get; set; }

        [Range(0, 20, ErrorMessage = "MaxRetries must be between 0 and 20.")]
        public int MaxRetries { get; set; } = 3;

        [Range(typeof(TimeSpan), "00:00:00.001", "00:05:00")]
        public TimeSpan InitialDelay { get; set; } = TimeSpan.FromMilliseconds(100);

        [Range(typeof(TimeSpan), "00:00:01", "01:00:00")]
        public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(60);

        // ─────────────────────────────────────────────────────────────
        // ✅ جديد #1: سقف زمني للمحاولة الواحدة (retry domain concern)
        // ─────────────────────────────────────────────────────────────
        [Range(typeof(TimeSpan), "00:00:00.100", "00:05:00")]
        public TimeSpan PerAttemptTimeout { get; set; } = TimeSpan.FromSeconds(5);


        [Range(0.0, 1.0, ErrorMessage = "JitterRatio must be between 0.0 and 1.0.")]
        public double JitterRatio { get; set; } = 0.2;

        public bool RespectRetryAfter { get; set; } = true;

        // ─────────────────────────────────────────────────────────────
        // ✅ جديد #2: سقف لما يمكن أن يطلبه الخادم عبر Retry-After
        // يحمي من خادم خبيث يطلب الانتظار 12 ساعة
        // ─────────────────────────────────────────────────────────────
        [Range(typeof(TimeSpan), "00:00:01", "00:10:00")]
        public TimeSpan MaxRetryAfter { get; set; } = TimeSpan.FromSeconds(60);

    }

}
