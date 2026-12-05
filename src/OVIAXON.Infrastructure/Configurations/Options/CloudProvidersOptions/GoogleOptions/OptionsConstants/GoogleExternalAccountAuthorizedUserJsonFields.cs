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

    internal static class GoogleExternalAccountAuthorizedUserJsonFields
    {
        public const string Type = "type";
        public const string Audience = "audience";
        public const string RefreshToken = "refresh_token";
        public const string TokenUrl = "token_url";
        public const string TokenInfoUrl = "token_info_url";
        public const string ClientId = "client_id";
        public const string ClientSecret = "client_secret";
        public const string QuotaProjectId = "quota_project_id";
        public const string UniverseDomain = "universe_domain";
    }

}
