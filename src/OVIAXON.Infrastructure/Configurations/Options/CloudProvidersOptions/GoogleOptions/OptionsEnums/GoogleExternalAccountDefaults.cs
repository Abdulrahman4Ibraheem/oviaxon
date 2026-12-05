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

    public static class GoogleExternalAccountDefaults
    {
        public const string GlobalStsTokenUrl = "https://sts.googleapis.com/v1/token";
        public const string AwsEnvironmentId = "aws1";
        public const string AwsMetadataBaseUrl = "http://169.254.169.254";
        public const string AwsRegionUrlDefault = "http://169.254.169.254/latest/meta-data/placement/availability-zone";
        public const string AwsCredentialUrlDefault = "http://169.254.169.254/latest/meta-data/iam/security-credentials";
        public const string AwsImdsv2SessionTokenUrlDefault = "http://169.254.169.254/latest/api/token";
        public const string AwsRegionalCredentialVerificationUrlDefault =
            "https://sts.{region}.amazonaws.com?Action=GetCallerIdentity&Version=2011-06-15";
    }

}
