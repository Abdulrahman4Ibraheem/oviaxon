using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: Protocol Constants (NOT configuration — internal)
    // ==============================================================================================

    internal static class AwsEnvironmentVariables
    {
        public const string AccessKeyId = "AWS_ACCESS_KEY_ID";
        public const string SecretAccessKey = "AWS_SECRET_ACCESS_KEY";
        public const string SessionToken = "AWS_SESSION_TOKEN";
        public const string Region = "AWS_REGION";
        public const string DefaultRegion = "AWS_DEFAULT_REGION";
        public const string Profile = "AWS_PROFILE";
        public const string SharedCredentialsFile = "AWS_SHARED_CREDENTIALS_FILE";
        public const string ConfigFile = "AWS_CONFIG_FILE";
        public const string WebIdentityTokenFile = "AWS_WEB_IDENTITY_TOKEN_FILE";
        public const string RoleArn = "AWS_ROLE_ARN";
        public const string RoleSessionName = "AWS_ROLE_SESSION_NAME";
        public const string ContainerCredentialsRelativeUri = "AWS_CONTAINER_CREDENTIALS_RELATIVE_URI";
        public const string ContainerCredentialsFullUri = "AWS_CONTAINER_CREDENTIALS_FULL_URI";
        public const string ContainerAuthorizationToken = "AWS_CONTAINER_AUTHORIZATION_TOKEN";
        public const string Ec2MetadataDisabled = "AWS_EC2_METADATA_DISABLED";
        public const string Ec2MetadataServiceEndpoint = "AWS_EC2_METADATA_SERVICE_ENDPOINT";
        public const string Ec2MetadataServiceEndpointMode = "AWS_EC2_METADATA_SERVICE_ENDPOINT_MODE";
        public const string ImdsV2Disabled = "AWS_IMDS_V2_DISABLED";
        public const string StsRegionalEndpoints = "AWS_STS_REGIONAL_ENDPOINTS";
        public const string S3UseArnRegion = "AWS_S3_USE_ARN_REGION";
        public const string RetryMode = "AWS_RETRY_MODE";
        public const string MaxAttempts = "AWS_MAX_ATTEMPTS";
    }
}