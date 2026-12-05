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

        // ── مُوجود مسبقاً — لا تلمسه (يستخدمه 3-4 مواضع أخرى) ──
        public bool? Enabled { get; set; }
        public int? MaxParallelization { get; set; }
        public int? MaxQueuedActions { get; set; }

        // ── جديد: خاص بالـ Manager (والخدمات التي تحتاج timeout) ──
        /// <summary>
        /// أقصى مدة انتظار في الطابور قبل الرفض.
        /// يختلف عن <see cref="MaxQueuedActions"/> (الذي يقيّد عدد العناصر).
        /// </summary>
        public TimeSpan? MaxQueueWait { get; set; }

    }
}
