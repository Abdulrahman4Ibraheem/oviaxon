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

    public static class GoogleSubjectTokenTypes
    {
        public const string Jwt = "urn:ietf:params:oauth:token-type:jwt";
        public const string IdToken = "urn:ietf:params:oauth:token-type:id_token";
        public const string Saml2 = "urn:ietf:params:oauth:token-type:saml2";
        public const string Aws4Request = "urn:ietf:params:aws:token-type:aws4_request";

        public static bool IsKnown(string value)
            => value switch
            {
                Jwt or IdToken or Saml2 or Aws4Request => true,
                _ => false
            };
    }

}
