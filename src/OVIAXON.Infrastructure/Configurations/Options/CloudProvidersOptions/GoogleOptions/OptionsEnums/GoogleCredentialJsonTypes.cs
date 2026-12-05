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

    public static class GoogleCredentialJsonTypes
    {
        public const string ServiceAccount = "service_account";
        public const string AuthorizedUser = "authorized_user";
        public const string ExternalAccount = "external_account";
        public const string ExternalAccountAuthorizedUser = "external_account_authorized_user";
        public const string ImpersonatedServiceAccount = "impersonated_service_account";
    }

}
