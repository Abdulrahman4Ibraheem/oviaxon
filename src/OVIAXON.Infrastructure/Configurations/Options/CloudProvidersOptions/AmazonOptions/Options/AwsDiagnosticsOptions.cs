using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions;
using OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    // ==============================================================================================
    // Region: DiagnosticsOptions / TelemetryOptions / NetworkOptions / ClientOptions / ProxyOptions / SecurityOptions
    // ==============================================================================================

    internal sealed class AwsDiagnosticsOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Diagnostics;
        public override string SectionKeyName => "DiagnosticsOptions";
        public bool Enabled { get; set; } = true;
        public string? ApplicationId { get; set; }
        public bool IsLoggingEnabled { get; set; } = true;
        public bool IsGrpcLoggingEnabled { get; set; }
        public bool IsTelemetryEnabled { get; set; } = true;
        public bool AllowCredentialPathLogging { get; set; }
        // تسجيل معرّف الحساب في سجلات الـ Token/AuthenticationOptions
        public bool IsAccountIdentifierLoggingEnabled { get; set; }
        public bool IncludeCorrelationId { get; set; } = true;
        public bool LogCredentialPaths { get; set; } = false;
        public bool IsLoggingContentEnabled { get; set; }
        public bool IsLogRequestContentEnabled { get; set; }
        public bool IsLogResponseContentEnabled { get; set; }

        
        
        public bool IsDistributedTracingEnabled { get; set; } = true;
        public bool IsLogSensitiveData { get; set; } = false;

        // تسجيل بيانات الهوية الحساسة في الـ HTTP Logs
        public bool IsIncludeIdentityInformation { get; set; }
        
        public AwsLogLevel MinimumLevel { get; set; } = AwsLogLevel.Information;
        public bool RedactSensitiveHeaders { get; set; } = true;
        public bool RedactSensitiveQueryStrings { get; set; } = true;

        
        private HashSet<string> _sensitiveHeaders = AwsSensitiveHeaderNames.CreateDefault();
        public HashSet<string> SensitiveHeaders
        {
            get => _sensitiveHeaders;
            set => _sensitiveHeaders = value is null
                ? _sensitiveHeaders
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        private HashSet<string> _loggedHeaderNames = AwsLoggedHeaderNames.CreateDefault();
        public HashSet<string> LoggedHeaderNames
        {
            get => _loggedHeaderNames;
            set => _loggedHeaderNames = value is null
                ? _loggedHeaderNames
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }

        private HashSet<string> _loggedQueryParameters = AwsLoggedQueryParameters.CreateDefault();
        public HashSet<string> LoggedQueryParameters
        {
            get => _loggedQueryParameters;
            set => _loggedQueryParameters = value is null
                ? _loggedQueryParameters
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }


        private HashSet<string> _sensitiveQueryParameters = AwsSensitiveQueryParameters.CreateDefault();
        public HashSet<string> SensitiveQueryParameters
        {
            get => _sensitiveQueryParameters;
            set => _sensitiveQueryParameters = value is null
                ? _sensitiveQueryParameters
                : new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
        }


    }










    
    
    


    public interface IRetryOptions<T, T2, T3, T4, T5>
    {
        bool Enabled { get; }
        T Mode { get; }
        TimeSpan BaseDelay { get; }
        TimeSpan MaxDelay { get; }
        TimeSpan NetworkTimeout { get; }
        int MaxRetries { get; }
        bool UseExponentialBackoff { get; }
        bool UseCircuitBreaker { get; }
        int ExceptionsAllowedBeforeBreaking { get; }
        TimeSpan DurationOfBreak { get; }
        double BackoffFactor { get; }
        double JitterFactor { get; }
        bool LogRetries { get; }
        bool UseJitter { get; }
    }

    class RETRY
    {

        // ================================== Public ================================
        public CloudRetryMode Mode { get; init; } = CloudRetryMode.Exponential;
        public bool Enabled { get; init; } = true;
        public TimeSpan InitialDelay { get; init; } = TimeSpan.FromSeconds(0.8);
        public TimeSpan MaxDelay { get; init; } = TimeSpan.FromSeconds(15);
        public TimeSpan NetworkTimeout { get; init; } = TimeSpan.FromSeconds(100);
        public int MaxRetries { get; init; } = 3;
        public bool UseExponentialBackoff { get; init; } = true;
        public bool UseCircuitBreaker { get; init; } = true;
        public int ExceptionsAllowedBeforeBreaking { get; init; } = 5;
        public TimeSpan DurationOfBreak { get; init; } = TimeSpan.FromSeconds(30);
        public double BackoffFactor { get; init; } = 2.0;
        public double JitterFactor { get; init; } = 0.1;
        public bool LogRetries { get; init; } = true;
        public bool UseJitter { get; init; } = true;
        // ================================== Amazon ================================
        public bool Enabled { get; init; } = true;
        public AwsRequestRetryMode Mode { get; init; } = AwsRequestRetryMode.Standard;
        public int? MaxErrorRetry { get; init; }
        public bool ThrottleRetries { get; init; } = true;
        public bool OverrideServiceDefaults { get; init; }
        public TimeSpan InitialBackoff { get; init; } = TimeSpan.FromMilliseconds(100);
        public TimeSpan MaxBackoff { get; init; } = TimeSpan.FromSeconds(20);
        public double BackoffFactor { get; init; } = 2.0;
        public double JitterFactor { get; init; } = 0.1;
        public bool UseJitter { get; init; } = true;
        public bool LogRetries { get; init; } = true;
        // ================================== Google ================================


        public bool Enabled { get; set; } = true;
        public bool OverrideServiceDefaults { get; set; }
        public TimeSpan BaseDelay { get; init; } = TimeSpan.FromSeconds(0.8);

        public int MaxRetries { get; set; } = 3;

        public TimeSpan InitialBackoff { get; set; } = TimeSpan.FromMilliseconds(100);

        public TimeSpan MaxBackoff { get; set; } = TimeSpan.FromSeconds(60);

        public TimeSpan PerAttemptTimeout { get; set; } = TimeSpan.FromSeconds(5);

        public double JitterRatio { get; set; } = 0.2;

        public bool RespectRetryAfter { get; set; } = true;

        public TimeSpan MaxRetryAfter { get; set; } = TimeSpan.FromSeconds(60);
        // ================================== Azure ================================

    }

}