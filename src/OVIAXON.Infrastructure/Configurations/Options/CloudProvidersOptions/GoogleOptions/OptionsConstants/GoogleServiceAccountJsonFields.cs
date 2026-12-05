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

    internal static class GoogleServiceAccountJsonFields
    {

        // Required
        public const string Type = "type";
        public const string ProjectId = "project_id";
        public const string PrivateKeyId = "private_key_id";
        public const string PrivateKey = "private_key";
        public const string ClientEmail = "client_email";
        public const string ClientId = "client_id";

        // Endpoints (usually present in real credentials)
        public const string AuthUri = "auth_uri";
        public const string TokenUri = "token_uri";
        public const string AuthProviderX509CertUrl = "auth_provider_x509_cert_url";
        public const string ClientX509CertUrl = "client_x509_cert_url";

        // Modern .NET / multi-universe
        public const string UniverseDomain = "universe_domain";

        // Authorized-user specific (used when GoogleServiceAccountOptions is actually AuthorizedUser)
        public const string ClientSecret = "client_secret";
        public const string RefreshToken = "refresh_token";
        public const string QuotaProjectId = "quota_project_id";
    }

}
