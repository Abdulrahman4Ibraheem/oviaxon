#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    /// <summary>Cross-section validation for application-owned Azure configuration.</summary>
    internal sealed class AzureCloudOptionsValidator : IValidateOptions<AzureCloudOptions>
    {
        public ValidateOptionsResult Validate(string? name, AzureCloudOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            if (!options.Enabled) return ValidateOptionsResult.Success;
            var errors = new List<string>();
            static void Positive(TimeSpan value, string path, List<string> list)
            {
                if (value <= TimeSpan.Zero) list.Add($"{path} must be greater than zero.");
            }
            static void Retry(AzureSdkRetryOptions value, string path, List<string> list)
            {
                if (value.MaxRetries is < 0) list.Add($"{path}.MaxRetries cannot be negative.");
                if (value.Delay.HasValue && value.Delay.Value < TimeSpan.Zero) list.Add($"{path}.Delay cannot be negative.");
                if (value.MaxDelay.HasValue && value.MaxDelay.Value < TimeSpan.Zero) list.Add($"{path}.MaxDelay cannot be negative.");
                if (value.NetworkTimeout.HasValue && value.NetworkTimeout.Value <= TimeSpan.Zero) list.Add($"{path}.NetworkTimeout must be positive.");
                if (value.Delay.HasValue && value.MaxDelay.HasValue && value.MaxDelay.Value < value.Delay.Value)
                    list.Add($"{path}.MaxDelay cannot be shorter than Delay.");
                if (value.Mode is not null && value.Mode is not ("Exponential" or "Fixed"))
                    list.Add($"{path}.Mode must be Exponential or Fixed.");
            }

            if (options.KillSwitchOptions.Enabled && options.KillSwitchOptions.EffectiveAt == DateTimeOffset.MinValue)
                errors.Add("KillSwitchOptions.EffectiveAt is required when the kill switch is enabled.");
            Positive(options.TimeoutsOptions.DefaultRequestTimeout, "TimeoutsOptions.DefaultRequestTimeout", errors);
            Positive(options.TimeoutsOptions.CredentialAcquisitionTimeout, "TimeoutsOptions.CredentialAcquisitionTimeout", errors);
            Positive(options.TimeoutsOptions.HealthCheckTimeout, "TimeoutsOptions.HealthCheckTimeout", errors);
            if (double.IsNaN(options.TelemetryOptions.SamplingRatio) || options.TelemetryOptions.SamplingRatio is < 0 or > 1)
                errors.Add("TelemetryOptions.SamplingRatio must be between 0 and 1.");


            var appConfig = options.AppConfigurationOptions;
            if (appConfig.Enabled)
            {
                if (appConfig.RefreshOptions.Enabled && appConfig.RefreshOptions.RefreshInterval is { } interval)
                    Positive(interval, "AppConfigurationOptions.RefreshOptions.RefreshInterval", errors);
                if (appConfig.FeatureFlagOptions.Enabled)
                    Positive(appConfig.FeatureFlagOptions.RefreshInterval, "AppConfigurationOptions.FeatureFlagOptions.RefreshInterval", errors);
                if (appConfig.KeyVaultOptions.SecretRefreshInterval is { } secretInterval && secretInterval < TimeSpan.FromMinutes(1))
                    errors.Add("AppConfigurationOptions.KeyVaultOptions.SecretRefreshInterval must be at least one minute.");
                foreach (var item in appConfig.KeyVaultOptions.PerSecretRefreshIntervals)
                    if (item.Value < TimeSpan.FromMinutes(1))
                        errors.Add($"AppConfigurationOptions.KeyVaultOptions.PerSecretRefreshIntervals['{item.Key}'] must be at least one minute.");
            }

            var blob = options.BlobManagerOptions;
            if (blob.Enabled)
            {
                if (string.IsNullOrWhiteSpace(blob.ServiceUri) && string.IsNullOrWhiteSpace(blob.AccountName) &&
                    string.IsNullOrWhiteSpace(blob.ConnectionStringSecretReference))
                    errors.Add("BlobManagerOptions requires ServiceUri, AccountName, or ConnectionStringSecretReference.");
                Retry(blob.BlobClientOptions.CoreClientOptions.RetryOptions,
                    "BlobManagerOptions.BlobClientOptions.CoreClientOptions.RetryOptions", errors);
                if (blob.TransferOptions.InitialTransferSize is <= 0) errors.Add("BlobManagerOptions.TransferOptions.InitialTransferSize must be positive.");
                if (blob.TransferOptions.MaximumTransferSize is <= 0) errors.Add("BlobManagerOptions.TransferOptions.MaximumTransferSize must be positive.");
                if (blob.TransferOptions.MaximumConcurrency is <= 0) errors.Add("BlobManagerOptions.TransferOptions.MaximumConcurrency must be positive.");
                Positive(blob.SasOptions.DefaultExpiry, "BlobManagerOptions.SasOptions.DefaultExpiry", errors);
                if (blob.SasOptions.MaximumExpiry is { } maxExpiry && maxExpiry <= TimeSpan.Zero)
                    errors.Add("BlobManagerOptions.SasOptions.MaximumExpiry must be positive when specified.");
                if (blob.SasOptions.MaximumExpiry is { } maximum && blob.SasOptions.DefaultExpiry > maximum)
                    errors.Add("BlobManagerOptions.SasOptions.DefaultExpiry cannot exceed MaximumExpiry.");
                if (blob.DataProtectionOptions.EnableSoftDelete && blob.DataProtectionOptions.SoftDeleteRetentionDays <= 0)
                    errors.Add("BlobManagerOptions.DataProtectionOptions.SoftDeleteRetentionDays must be positive when soft delete is enabled.");
            }

            var cosmos = options.CosmosManagerOptions;
            if (cosmos.Enabled)
            {
                if (string.IsNullOrWhiteSpace(cosmos.AccountEndpoint) ||
                    !Uri.TryCreate(cosmos.AccountEndpoint, UriKind.Absolute, out var endpoint) || endpoint.Scheme != Uri.UriSchemeHttps)
                    errors.Add("CosmosManagerOptions.AccountEndpoint must be an absolute HTTPS URI.");
                if (cosmos.CosmosClientOptions.MaxRetryAttemptsOnRateLimitedRequests is < 0)
                    errors.Add("CosmosManagerOptions.CosmosClientOptions.MaxRetryAttemptsOnRateLimitedRequests cannot be negative.");
                if (cosmos.CosmosClientOptions.MaxRetryWaitTimeOnRateLimitedRequests.HasValue &&
                    cosmos.CosmosClientOptions.MaxRetryWaitTimeOnRateLimitedRequests.Value < TimeSpan.Zero)
                    errors.Add("CosmosManagerOptions.CosmosClientOptions.MaxRetryWaitTimeOnRateLimitedRequests cannot be negative.");
                if (cosmos.CosmosClientOptions.RequestTimeout.HasValue &&
                    cosmos.CosmosClientOptions.RequestTimeout.Value <= TimeSpan.Zero)
                    errors.Add("CosmosManagerOptions.CosmosClientOptions.RequestTimeout must be positive.");
            }

            var bus = options.ServiceBusManagerOptions;
            if (bus.Enabled)
            {
                if (string.IsNullOrWhiteSpace(bus.FullyQualifiedNamespace) && string.IsNullOrWhiteSpace(bus.ConnectionStringSecretReference))
                    errors.Add("ServiceBusManagerOptions requires FullyQualifiedNamespace or ConnectionStringSecretReference.");
                if (bus.ProcessorOptions.MaxConcurrentCalls is <= 0) errors.Add("ServiceBusManagerOptions.ProcessorOptions.MaxConcurrentCalls must be positive.");
                if (bus.ProcessorOptions.PrefetchCount is < 0) errors.Add("ServiceBusManagerOptions.ProcessorOptions.PrefetchCount cannot be negative.");
                if (bus.SessionProcessorOptions.MaxConcurrentSessions is <= 0) errors.Add("ServiceBusManagerOptions.SessionProcessorOptions.MaxConcurrentSessions must be positive.");
            }

            var hub = options.EventHubManagerOptions;
            if (hub.Enabled && string.IsNullOrWhiteSpace(hub.FullyQualifiedNamespace) && string.IsNullOrWhiteSpace(hub.ConnectionStringSecretReference))
                errors.Add("EventHubManagerOptions requires FullyQualifiedNamespace or ConnectionStringSecretReference.");
            if (hub.ProcessorClientOptions.PrefetchCount is < 0) errors.Add("EventHubManagerOptions.ProcessorClientOptions.PrefetchCount cannot be negative.");
            if (hub.ProcessorClientOptions.CacheEventCount is < 0) errors.Add("EventHubManagerOptions.ProcessorClientOptions.CacheEventCount cannot be negative.");

            var busRetry = bus.ServiceBusClientOptions.RetryOptions;
            if (busRetry.MaxRetries is < 0) errors.Add("ServiceBusManagerOptions.ServiceBusClientOptions.RetryOptions.MaxRetries cannot be negative.");
            if (busRetry.Delay.HasValue && busRetry.Delay.Value < TimeSpan.Zero) errors.Add("Service Bus retry Delay cannot be negative.");
            if (busRetry.MaxDelay.HasValue && busRetry.MaxDelay.Value < TimeSpan.Zero) errors.Add("Service Bus retry MaxDelay cannot be negative.");
            if (busRetry.TryTimeout.HasValue && busRetry.TryTimeout.Value <= TimeSpan.Zero) errors.Add("Service Bus retry TryTimeout must be positive.");

            foreach (var retry in new[] { hub.ProducerClientOptions.RetryOptions, hub.BufferedProducerOptions.RetryOptions, hub.ProcessorClientOptions.RetryOptions })
            {
                if (retry.MaximumRetries is < 0) errors.Add("Event Hubs MaximumRetries cannot be negative.");
                if (retry.Delay.HasValue && retry.Delay.Value < TimeSpan.Zero) errors.Add("Event Hubs retry Delay cannot be negative.");
                if (retry.MaximumDelay.HasValue && retry.MaximumDelay.Value < TimeSpan.Zero) errors.Add("Event Hubs retry MaximumDelay cannot be negative.");
                if (retry.TryTimeout.HasValue && retry.TryTimeout.Value <= TimeSpan.Zero) errors.Add("Event Hubs retry TryTimeout must be positive.");
            }

            return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
        }
    }
}
