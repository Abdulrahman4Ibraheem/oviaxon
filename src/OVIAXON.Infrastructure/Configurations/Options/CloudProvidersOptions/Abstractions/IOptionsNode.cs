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

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{

    /// <summary>
    /// عقد كل عقدة Options في شجرة Cloud.
    /// </summary>
    public interface IOptionsNode
    {
        /// <summary>
        /// المقطع النسبي الثابت — لا يعتمد على موقع الكلاس.
        /// مثال: "RetryOptions"، "AuthenticationOptions".
        /// </summary>
        string SectionKeyName { get; }

        /// <summary>
        /// المسار الكامل — يُملأ مرة واحدة عبر Initialize().
        /// قراءته O(1) — لا حساب، لا reflection، لا تخصيص ذاكرة.
        /// </summary>
        string FullSectionName { get; }

        /// <summary>
        /// يُهيّئ هذه العقدة وأبناءها بالمسار الكامل.
        /// يُستدعى مرة واحدة فقط. أي استدعاء ثانٍ بمسار مختلف يرمي استثناء.
        /// </summary>
        void Initialize(string fullSectionName);
    }

}
