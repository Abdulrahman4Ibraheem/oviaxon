using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal static class AwsDefaults
    {
        public const string Region = "us-east-1";
        public const string Partition = "aws";
        public const string StsGlobalEndpoint = "https://sts.amazonaws.com";
        public const string StsRegionalEndpointTemplate = "https://sts.{region}.amazonaws.com";
        public const string ImdsEndpoint = "http://169.254.169.254";
        public const string ImdsV2TokenPath = "/latest/api/token";
        public const string ImdsCredentialPath = "/latest/meta-data/iam/security-credentials/";
        public const int ImdsDefaultHopLimit = 1;
        public const int MaxPresignedUrlExpiryDays = 7;
        public const int MinPresignedUrlExpirySeconds = 1;
        public const int MaxRoleSessionDurationSeconds = 43200; // 12 hours
        public const int MinRoleSessionDurationSeconds = 900;   // 15 minutes
    }
}