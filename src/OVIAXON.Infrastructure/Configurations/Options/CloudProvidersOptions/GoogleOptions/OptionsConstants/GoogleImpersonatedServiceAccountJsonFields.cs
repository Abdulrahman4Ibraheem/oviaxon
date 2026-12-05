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

    internal static class GoogleImpersonatedServiceAccountJsonFields
    {
        public const string Type = "type";
        public const string ServiceAccountImpersonationUrl = "service_account_impersonation_url";
        public const string SourceCredentials = "source_credentials";   // ← object
        public const string Delegates = "delegates";            // ← array
        public const string UniverseDomain = "universe_domain";
    }

}
