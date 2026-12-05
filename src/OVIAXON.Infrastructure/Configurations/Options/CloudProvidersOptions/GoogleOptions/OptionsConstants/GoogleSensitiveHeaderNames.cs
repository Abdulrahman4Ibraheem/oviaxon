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

    /// <summary>
    /// 
    /// </summary>
    public static class GoogleSensitiveHeaderNames
    {
        /// <summary>
        /// 
        /// </summary>
        public const string Authorization = "Authorization";

        /// <summary>
        /// 
        /// </summary>
        public const string ProxyAuthorization = "Proxy-Authorization";

        /// <summary>
        /// 
        /// </summary>
        public const string Cookie = "Cookie";

        /// <summary>
        /// 
        /// </summary>
        public const string SetCookie = "Set-Cookie";

        /// <summary>
        /// 
        /// </summary>
        public const string ApiKey = "X-Goog-Api-Key";

        /// <summary>
        /// 
        /// </summary>
        public const string UserProject = "X-Goog-User-Project";

        /// <summary>Canonical frozen set of sensitive header names (case-insensitive).</summary>
        public static readonly FrozenSet<string> Default =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Authorization,
                ProxyAuthorization,
                Cookie,
                SetCookie,
                ApiKey,
                UserProject
            }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

        /// <summary>Returns a fresh mutable copy. Prefer <see cref="Default"/> for read-only use.</summary>
        public static HashSet<string> CreateDefault() =>
            new(StringComparer.OrdinalIgnoreCase)
            {
                Authorization,
                ProxyAuthorization,
                Cookie,
                SetCookie,
                ApiKey,
                UserProject
            };


    }

}
