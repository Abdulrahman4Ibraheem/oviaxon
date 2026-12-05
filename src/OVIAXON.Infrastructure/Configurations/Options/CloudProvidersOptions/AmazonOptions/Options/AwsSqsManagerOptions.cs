using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{


    
    

    // ==============================================================================================
    // Region: AuthenticationOptions
    // ==============================================================================================

    
    // ==============================================================================================
    // Region: Category 7 — Queues
    // ==============================================================================================

    internal sealed class AwsSqsManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":SqsManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "sqs.amazonaws.com", "sqs.us-east-1.amazonaws.com", "sqs.eu-west-1.amazonaws.com" };

        public string? DefaultQueueUrl { get; init; }
        public string? DefaultQueueName { get; init; }
        public bool UseFifo { get; init; }
        public bool EnableContentBasedDeduplication { get; init; }
        public TimeSpan DefaultVisibilityTimeout { get; init; } = TimeSpan.FromSeconds(30);
        public TimeSpan DefaultMessageRetention { get; init; } = TimeSpan.FromDays(4);
        public TimeSpan DefaultDeliveryDelay { get; init; }
        public int MaxReceiveMessages { get; init; } = 10;
        public int LongPollingWaitSeconds { get; init; } = 20;
        public string? DeadLetterQueueArn { get; init; }
        public int MaxReceiveCountBeforeDlq { get; init; } = 5;
        public bool EnableServerSideEncryption { get; init; } = true;
        public string? KmsMasterKeyId { get; init; }
        public CachingOptions CachingOptions { get; init; } = new();
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}