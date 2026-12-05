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

    internal static class GoogleExternalAccountJsonFields
    {

        public const string TokenLifetimeSeconds = "token_lifetime_seconds";

        public const string Type = "type";
        public const string Audience = "audience";
        public const string SubjectTokenType = "subject_token_type";
        public const string TokenUrl = "token_url";
        public const string TokenInfoUrl = "token_info_url";                 // ← جديد
        public const string CredentialSource = "credential_source";
        public const string ServiceAccountImpersonationUrl = "service_account_impersonation_url";
        public const string ServiceAccountImpersonation = "service_account_impersonation";  // ← جديد (object)
        public const string WorkforcePoolUserProject = "workforce_pool_user_project";
        public const string QuotaProjectId = "quota_project_id";              // ← جديد
        public const string UniverseDomain = "universe_domain";
    }

}
