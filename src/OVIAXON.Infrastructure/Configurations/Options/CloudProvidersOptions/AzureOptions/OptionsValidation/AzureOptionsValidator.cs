using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{

    // ==============================================================================================
    // Region: Options Validator
    // ==============================================================================================

    internal sealed class AzureOptionsValidator : IValidateOptions<AzureCloudOptions>
    {
        public ValidateOptionsResult Validate(string? name, AzureCloudOptions? options)
        {
            if (options is null)
                return ValidateOptionsResult.Fail($"{AzureConfigurationPaths.Root} options are required.");
            if (!options.Enabled)
                return ValidateOptionsResult.Success;

            var errors = new List<string>();
            ValidateRoot(options, errors);
            ValidateAuthentication(options, errors);
            ValidateAppConfiguration(options.AppConfigurationOptions, errors);
            ValidateKeyVaultManager(options.KeyVaultManagerOptions, errors);
            ValidateBlobManager(options.BlobManagerOptions, errors);
            ValidateCosmosManager(options.CosmosManagerOptions, errors);
            ValidateServiceBusManager(options.ServiceBusManagerOptions, errors);
            ValidateEventHubManager(options.EventHubManagerOptions, errors);
            ValidateGraphManager(options.GraphManagerOptions, errors);
            ValidateNetworkManager(options.NetworkManagerOptions, errors);
            ValidateComputeManager(options.ComputeManagerOptions, errors);
            ValidateResourceManager(options.ResourceManagerOptions, errors);

            AzureValidationHelpers.ValidateRetry(options.RetryOptions, AzureConfigurationPaths.Retry, errors);
            ValidateResilience(options.ResilienceOptions, errors);
            ValidateTimeouts(options.TimeoutsOptions, errors);
            ValidateTelemetry(options.TelemetryOptions, errors);
            ValidateSecurity(options.SecurityOptions, errors);
            ValidateKillSwitch(options.KillSwitchOptions, errors);
            return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
        }

        private static void ValidateRoot(AzureCloudOptions options, ICollection<string> errors)
        {
            AzureValidationHelpers.ValidateGuidIfSpecified(options.SubscriptionId, $"{AzureConfigurationPaths.Root}:SubscriptionId", errors);
            AzureValidationHelpers.ValidateGuidIfSpecified(options.TenantId, $"{AzureConfigurationPaths.Root}:TenantId", errors);
        }

        private static void ValidateAuthentication(AzureCloudOptions options, ICollection<string> errors)
        {
            var auth = options.AuthenticationOptions;
            ValidateAuthority(auth.AuthorityOptions, errors);
            AzureValidationHelpers.ValidateOptionalPositive(auth.CredentialProcessTimeout,
                $"{AzureConfigurationPaths.Authentication}:CredentialProcessTimeout", errors);
            AzureValidationHelpers.ValidateOptionalPositive(auth.AcquisitionTimeout,
                $"{AzureConfigurationPaths.Authentication}:AcquisitionTimeout", errors);
            AzureValidationHelpers.ValidateOptionalPositive(auth.RefreshAhead,
                $"{AzureConfigurationPaths.Authentication}:RefreshAhead", errors);
            ValidateAdditionalQueryParameters(auth.AdditionalQueryParameters, errors);

            switch (auth.Source)
            {
                case AzureCredentialSource.Default: ValidateDefault(auth, errors); break;
                case AzureCredentialSource.ManagedIdentity:
                    AzureValidationHelpers.ValidateManagedIdentity(auth.ManagedIdentityOptions,
                        $"{AzureConfigurationPaths.Authentication}:ManagedIdentityOptions", errors); break;
                case AzureCredentialSource.ClientSecret: ValidateClientSecret(options, auth.ClientSecretOptions, errors); break;
                case AzureCredentialSource.ClientCertificate: ValidateClientCertificate(options, auth.ClientCertificateOptions, errors); break;
                case AzureCredentialSource.ClientAssertion: ValidateClientAssertion(options, auth.ClientAssertionOptions, errors); break;
                case AzureCredentialSource.WorkloadIdentity: ValidateWorkloadIdentity(options, auth.WorkloadIdentityOptions, errors); break;
                case AzureCredentialSource.Pipelines: ValidatePipelines(options, auth.PipelinesOptions, errors); break;
                case AzureCredentialSource.DeviceCode: ValidateDeviceCode(auth.DeviceCodeOptions, errors); break;
                case AzureCredentialSource.InteractiveBrowser: ValidateInteractiveBrowser(auth.InteractiveBrowserOptions, errors); break;
                case AzureCredentialSource.Environment:
                case AzureCredentialSource.PowerShell:
                case AzureCredentialSource.Cli:
                case AzureCredentialSource.DeveloperCli:
                case AzureCredentialSource.VisualStudio:
                case AzureCredentialSource.VisualStudioCode:
                    break;
                default:
                    errors.Add($"{AzureConfigurationPaths.Authentication}:Source contains unsupported value '{auth.Source}'.");
                    break;
            }
        }

        private static void ValidateDefault(AzureAuthenticationOptions auth, ICollection<string> errors)
        {
            var hasClientId = !string.IsNullOrWhiteSpace(auth.ManagedIdentityOptions.ClientId);
            var hasResourceId = !string.IsNullOrWhiteSpace(auth.ManagedIdentityOptions.ResourceId);
            if (hasClientId && hasResourceId)
                errors.Add($"{AzureConfigurationPaths.Authentication}:ManagedIdentityOptions cannot specify both ClientId and ResourceId.");
        }

        private static void ValidateAdditionalQueryParameters(
            IReadOnlyDictionary<string, AzureAdditionalQueryParameterOptions> parameters, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(parameters);
            const string path = AzureConfigurationPaths.Authentication + ":AdditionalQueryParameters";
            foreach (var pair in parameters)
            {
                if (string.IsNullOrWhiteSpace(pair.Key))
                { errors.Add($"{path} contains an empty parameter name."); continue; }
                if (pair.Value is null) { errors.Add($"{path}:{pair.Key} cannot be null."); continue; }
                if (string.IsNullOrWhiteSpace(pair.Value.Value))
                    errors.Add($"{path}:{pair.Key}:Value cannot be empty.");
            }
        }

        private static void ValidateAuthority(AzureAuthorityOptions options, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(options);
            const string path = AzureConfigurationPaths.Authority;
            if (string.IsNullOrWhiteSpace(options.AuthorityHost)) return;
            if (!Uri.TryCreate(options.AuthorityHost, UriKind.Absolute, out var uri))
            { errors.Add($"{path}:AuthorityHost must be an absolute URI."); return; }
            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                errors.Add($"{path}:AuthorityHost must use HTTPS.");
            if (!string.IsNullOrEmpty(uri.AbsolutePath) && uri.AbsolutePath != "/")
                errors.Add($"{path}:AuthorityHost must represent an authority host, not a resource path.");
            if (!string.IsNullOrEmpty(uri.Query))
                errors.Add($"{path}:AuthorityHost must not contain a query string.");
            if (!string.IsNullOrEmpty(uri.Fragment))
                errors.Add($"{path}:AuthorityHost must not contain a fragment.");
            AzureValidationHelpers.ValidateTenantSet(options.AdditionallyAllowedTenants,
                $"{path}:AdditionallyAllowedTenants", errors);
        }

        private static void ValidateClientSecret(AzureCloudOptions root, AzureClientSecretOptions options, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.ClientSecret;
            AzureValidationHelpers.Require(options.TenantId ?? root.TenantId, $"{path}:TenantId", errors);
            AzureValidationHelpers.Require(options.ClientId, $"{path}:ClientId", errors);
            AzureValidationHelpers.RequireReference(options.SecretReference, $"{path}:SecretReference", errors);
        }

        private static void ValidateClientCertificate(AzureCloudOptions root, AzureClientCertificateOptions options, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.ClientCertificate;
            AzureValidationHelpers.Require(options.TenantId ?? root.TenantId, $"{path}:TenantId", errors);
            AzureValidationHelpers.Require(options.ClientId, $"{path}:ClientId", errors);
            switch (options.Source)
            {
                case AzureCertificateSource.FilePath:
                    AzureValidationHelpers.Require(options.CertificatePath, $"{path}:CertificatePath", errors);
                    if (!string.IsNullOrWhiteSpace(options.CertificatePath))
                        AzureValidationHelpers.ValidateCredentialFile(options.CertificatePath,
                            options.CredentialFileSecurityOptions, $"{path}:CertificatePath", errors);
                    break;
                case AzureCertificateSource.CertificateStore:
                    AzureValidationHelpers.Require(options.Thumbprint, $"{path}:Thumbprint", errors);
                    break;
                case AzureCertificateSource.Pkcs12Base64:
                case AzureCertificateSource.SecretReference:
                    AzureValidationHelpers.RequireReference(options.CertificateSecretReference, $"{path}:CertificateSecretReference", errors);
                    break;
                default:
                    errors.Add($"{path}:Source contains unsupported value '{options.Source}'.");
                    break;
            }
        }

        private static void ValidateClientAssertion(AzureCloudOptions root, AzureClientAssertionOptions options, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.ClientAssertion;
            AzureValidationHelpers.Require(options.TenantId ?? root.TenantId, $"{path}:TenantId", errors);
            AzureValidationHelpers.Require(options.ClientId, $"{path}:ClientId", errors);
            switch (options.Source)
            {
                case AzureClientAssertionSource.SecretReference:
                    AzureValidationHelpers.RequireReference(options.SecretReference, $"{path}:SecretReference", errors);
                    break;
                case AzureClientAssertionSource.FilePath:
                    AzureValidationHelpers.Require(options.FilePath, $"{path}:FilePath", errors);
                    if (!string.IsNullOrWhiteSpace(options.FilePath))
                        AzureValidationHelpers.ValidateCredentialFile(options.FilePath,
                            options.CredentialFileSecurityOptions, $"{path}:FilePath", errors);
                    break;
                default:
                    errors.Add($"{path}:Source contains unsupported value '{options.Source}'.");
                    break;
            }
        }

        private static void ValidateWorkloadIdentity(AzureCloudOptions root, AzureWorkloadIdentityOptions options, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.WorkloadIdentity;
            AzureValidationHelpers.Require(options.TenantId ?? root.TenantId, $"{path}:TenantId", errors);
            AzureValidationHelpers.Require(options.ClientId, $"{path}:ClientId", errors);
            if (options.MaxApplicationIdLength is <= 0)
                errors.Add($"{path}:MaxApplicationIdLength must be greater than zero.");
            AzureValidationHelpers.ValidateRetry(options.RetryOptions, $"{path}:RetryOptions", errors);
            AzureValidationHelpers.ValidateTenantSet(options.AdditionallyAllowedTenants,
                $"{path}:AdditionallyAllowedTenants", errors);
        }

        private static void ValidatePipelines(AzureCloudOptions root, AzurePipelinesOptions options, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(options);
            const string path = AzureConfigurationPaths.Pipelines;
            AzureValidationHelpers.Require(options.TenantId ?? root.TenantId, $"{path}:TenantId", errors);
            AzureValidationHelpers.Require(options.ClientId, $"{path}:ClientId", errors);
            AzureValidationHelpers.Require(options.ServiceConnectionId, $"{path}:ServiceConnectionId", errors);
            AzureValidationHelpers.RequireReference(options.SystemAccessTokenSecretReference, $"{path}:SystemAccessTokenSecretReference", errors);
        }

        private static void ValidateDeviceCode(AzureDeviceCodeOptions options, ICollection<string> errors)
        {
            AzureValidationHelpers.ValidateGuidIfSpecified(options.TenantId,
                $"{AzureConfigurationPaths.DeviceCode}:TenantId", errors);
            AzureValidationHelpers.ValidateGuidIfSpecified(options.ClientId,
                $"{AzureConfigurationPaths.DeviceCode}:ClientId", errors);
        }

        private static void ValidateInteractiveBrowser(AzureInteractiveBrowserOptions options, ICollection<string> errors)
        {
            ArgumentNullException.ThrowIfNull(options);
            const string path = AzureConfigurationPaths.InteractiveBrowser;
            if (options.TenantId is not null && string.IsNullOrWhiteSpace(options.TenantId))
                errors.Add($"{path}:TenantId cannot be empty.");
            if (options.ClientId is not null && string.IsNullOrWhiteSpace(options.ClientId))
                errors.Add($"{path}:ClientId cannot be empty.");
        }


        // ==============================================================================================
        // Replacement / Extension for AzureOptionsValidator
        // Drop-in: replace ValidateKeyVaultManager and add the methods below.
        // ==============================================================================================

        private static void ValidateKeyVaultManager(AzureKeyVaultManagerOptions options, ICollection<string> errors)
        {
            if (!options.Enabled)
                return;
            const string path = AzureConfigurationPaths.KeyVaultManager;

            AzureValidationHelpers.ValidateHttpsUri(options.ConnectionOptions.VaultUri,
                $"{path}:Connection:VaultBaseUri", errors);

            ValidateSecretsManager(options.SecretsManagerOptions, errors);
            ValidateKeysManager(options.KeysManagerOptions, errors);
            ValidateCertificatesManager(options.CertificatesManagerOptions, errors);

        }

        private static void ValidateSecretsManager(AzureKeyVaultSecretsManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureKeyVaultManagerOptions.SectionName + ":SecretsManagerOptions";
            AzureValidationHelpers.ValidatePositive(o.Timeout, $"{path}:Timeout", errors);
            if (o.MaxRetryAttempts < 0) errors.Add($"{path}:MaxRetryAttempts cannot be negative.");
            if (o.ReloadInterval is TimeSpan ri && ri <= TimeSpan.Zero)
                errors.Add($"{path}:ReloadInterval must be positive.");
            foreach (var s in o.RequiredSecrets)
                if (string.IsNullOrWhiteSpace(s)) errors.Add($"{path}:RequiredSecrets contains an empty entry.");
        }

        private static void ValidateKeysManager(AzureKeyVaultKeysManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureKeyVaultManagerOptions.SectionName + ":Keys";
            AzureValidationHelpers.ValidatePositive(o.Timeout, $"{path}:Timeout", errors);
            if (o.MaxRetryAttempts < 0) errors.Add($"{path}:MaxRetryAttempts cannot be negative.");
            if (o.EnableAutoKeyRotation && o.KeyRotationPeriod is TimeSpan p && p < TimeSpan.FromDays(30))
                errors.Add($"{path}:KeyRotationPeriod must be at least 30 days when auto-rotation is enabled.");
            if (o.AllowedKeySizes.Any(s => s < 2048))
                errors.Add($"{path}:AllowedKeySizes contains values below 2048 (weak keys).");
            if (o.CryptographyManagerOptions.OperationTimeout <= TimeSpan.Zero)
                errors.Add($"{path}:CryptographyManagerOptions:OperationTimeout must be positive.");
        }

        private static void ValidateCertificatesManager(AzureKeyVaultCertificatesManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureKeyVaultManagerOptions.SectionName + ":CertificatesManagerOptions";
            AzureValidationHelpers.ValidatePositive(o.Timeout, $"{path}:Timeout", errors);
            if (o.MaxRetryAttempts < 0) errors.Add($"{path}:MaxRetryAttempts cannot be negative.");
            if (o.RequirePrivateKey && !o.AllowedFormats.Contains(AzureCertificateFormat.Pfx))
                errors.Add($"{path}:RequirePrivateKey requires Pfx in AllowedFormats.");
            if (o.CertificateRotationOptions.Enabled && o.CertificateRotationOptions.RotationInterval <= TimeSpan.Zero)
                errors.Add($"{path}:CertificateRotationOptions:RotationInterval must be positive.");
            if (o.CertificateRotationOptions.AutoRenew && o.CertificateRotationOptions.ExpiryWarningWindow >= o.CertificateRotationOptions.RotationInterval)
                errors.Add($"{path}:ExpiryWarningWindow must be smaller than RotationInterval.");
        }

        // ── New dispatcher entries (add inside Validate(...) before the retry validation) ─────────────

        private static void ValidateBlobManager(AzureBlobManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureConfigurationPaths.Root + ":BlobManagerOptions";
            if (!string.IsNullOrWhiteSpace(o.ServiceUri))
                AzureValidationHelpers.ValidateHttpsUri(o.ServiceUri, $"{path}:ServiceUri", errors);
            if (o.SoftDeleteRetentionDays is < 1 or > 365)
                errors.Add($"{path}:SoftDeleteRetentionDays must be between 1 and 365.");
            if (o.MultipartPartSizeBytes < 4L * 1024 * 1024)
                errors.Add($"{path}:MultipartPartSizeBytes must be at least 4 MiB (Azure minimum).");
            if (o.MultipartThresholdBytes < o.MultipartPartSizeBytes)
                errors.Add($"{path}:MultipartThresholdBytes must be >= MultipartPartSizeBytes.");
        }

        private static void ValidateCosmosManager(AzureCosmosManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureConfigurationPaths.Root + ":CosmosManagerOptions";
            AzureValidationHelpers.ValidateHttpsUri(o.AccountEndpoint, $"{path}:AccountEndpoint", errors);
            AzureValidationHelpers.Require(o.DatabaseName, $"{path}:DatabaseName", errors);
            AzureValidationHelpers.Require(o.ContainerName, $"{path}:ContainerName", errors);
            if (o.MaxRetryAttemptsOnThrottle is < 1 or > 10)
                errors.Add($"{path}:MaxRetryAttemptsOnThrottle must be between 1 and 10.");
            if (!o.UseManagedIdentity)
                AzureValidationHelpers.RequireReference(o.AccountKeySecretReference, $"{path}:AccountKeySecretReference", errors);
        }

        private static void ValidateServiceBusManager(AzureServiceBusManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureConfigurationPaths.Root + ":ServiceBusManagerOptions";
            AzureValidationHelpers.Require(o.FullyQualifiedNamespace, $"{path}:FullyQualifiedNamespace", errors);
            if (o.MaxConcurrentCalls <= 0) errors.Add($"{path}:MaxConcurrentCalls must be positive.");
            if (o.PrefetchCount < 0) errors.Add($"{path}:PrefetchCount cannot be negative.");
            if (!o.UseManagedIdentity)
                AzureValidationHelpers.RequireReference(
                    new SecretReferenceOptions { Reference = o.ConnectionStringSecretReference, Required = true },
                    $"{path}:ConnectionStringSecretReference", errors);

        }

        private static void ValidateEventHubManager(AzureEventHubManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureConfigurationPaths.Root + ":EventHubManagerOptions";
            AzureValidationHelpers.Require(o.FullyQualifiedNamespace, $"{path}:FullyQualifiedNamespace", errors);
            AzureValidationHelpers.Require(o.EventHubName, $"{path}:EventHubName", errors);
            if (o.MaxBatchSizeBytes is < 1024 or > 4 * 1024 * 1024)
                errors.Add($"{path}:MaxBatchSizeBytes must be between 1 KiB and 4 MiB.");
        }

        private static void ValidateGraphManager(AzureGraphManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureConfigurationPaths.Root + ":GraphManagerOptions";
            AzureValidationHelpers.ValidateHttpsUri(o.BaseUrl, $"{path}:BaseUrl", errors);
            AzureValidationHelpers.ValidateGuidIfSpecified(o.TenantId, $"{path}:TenantId", errors);
            AzureValidationHelpers.RequireReference(o.ClientSecretReference, $"{path}:ClientSecretReference", errors);
        }

        private static void ValidateNetworkManager(AzureNetworkManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureConfigurationPaths.Root + ":NetworkManagerOptions";
            AzureValidationHelpers.ValidateGuidIfSpecified(o.SubscriptionId, $"{path}:SubscriptionId", errors);
            foreach (var cidr in o.AllowedVNetAddressSpaces)
                if (!System.Net.IPNetwork.TryParse(cidr, out _))
                    errors.Add($"{path}:AllowedVNetAddressSpaces contains invalid CIDR '{cidr}'.");
        }

        private static void ValidateComputeManager(AzureComputeManagerOptions o, ICollection<string> errors)
        {
            if (!o.Enabled) return;
            const string path = AzureConfigurationPaths.Root + ":ComputeManagerOptions";
            AzureValidationHelpers.ValidateGuidIfSpecified(o.SubscriptionId, $"{path}:SubscriptionId", errors);
            if (o.EnableAutoShutdown && o.AutoShutdownTimeUtc is null)
                errors.Add($"{path}:AutoShutdownTimeUtc is required when EnableAutoShutdown is true.");
        }


        private static void ValidateAppConfiguration(AzureAppConfigurationOptions options, ICollection<string> errors)
        {
            if (!options.Enabled) return;
            const string path = AzureConfigurationPaths.AppConfiguration;

            var hasEndpoint = !string.IsNullOrWhiteSpace(options.Endpoint);
            var hasConnStringRef = options.ConnectionStringSecretReference is { Required: true } &&
                                   !string.IsNullOrWhiteSpace(options.ConnectionStringSecretReference.Reference);

            if (!hasEndpoint && !hasConnStringRef)
                errors.Add($"{path}:Either ServiceEndpointOptions or ConnectionStringSecretReference must be provided.");

            if (hasEndpoint)
                AzureValidationHelpers.ValidateHttpsUri(options.Endpoint, $"{path}:ServiceEndpointOptions", errors);

            if (options.RefreshEnabled)
            {
                AzureValidationHelpers.Require(options.SentinelKey, $"{path}:SentinelKey", errors);
                if (options.RefreshInterval < TimeSpan.FromSeconds(1))
                    errors.Add($"{path}:RefreshInterval must be at least 1 second.");
            }

            if (options.UseFeatureFlags && options.FeatureFlagRefreshInterval < TimeSpan.FromSeconds(1))
                errors.Add($"{path}:FeatureFlagRefreshInterval must be at least 1 second.");
        }

        private static void ValidateResourceManager(AzureResourceManagerOptions options, ICollection<string> errors)
        {
            if (!options.Enabled) return;
            const string path = AzureConfigurationPaths.ResourceManager;
            AzureValidationHelpers.ValidateGuidIfSpecified(options.DefaultSubscriptionId, $"{path}:DefaultSubscriptionId", errors);
            AzureValidationHelpers.ValidateGuidIfSpecified(options.DefaultTenantId, $"{path}:DefaultTenantId", errors);
        }

        private static void ValidateResilience(AzureResilienceOptions r, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.Resilience;
            if (r.CircuitBreakerFailureThreshold <= 0) errors.Add($"{path}:CircuitBreakerFailureThreshold must be positive.");
            if (r.CircuitBreakerMinimumThroughput < 0) errors.Add($"{path}:CircuitBreakerMinimumThroughput cannot be negative.");
            if (r.CircuitBreakerSamplingWindow <= TimeSpan.Zero) errors.Add($"{path}:CircuitBreakerSamplingWindow must be positive.");
            if (r.CircuitBreakerBreakDuration <= TimeSpan.Zero) errors.Add($"{path}:CircuitBreakerBreakDuration must be positive.");
            if (r.RateLimiterPermitLimit <= 0) errors.Add($"{path}:RateLimiterPermitLimit must be positive.");
            if (r.RateLimiterWindow <= TimeSpan.Zero) errors.Add($"{path}:RateLimiterWindow must be positive.");
            if (r.RateLimiterQueueLimit < 0) errors.Add($"{path}:RateLimiterQueueLimit cannot be negative.");
            if (r.BulkheadMaxParallelization <= 0) errors.Add($"{path}:BulkheadMaxParallelization must be positive.");
            if (r.BulkheadMaxQueuedActions < 0) errors.Add($"{path}:BulkheadMaxQueuedActions cannot be negative.");
        }

        private static void ValidateTimeouts(AzureTimeoutsOptions t, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.Timeouts;
            AzureValidationHelpers.ValidatePositive(t.DefaultRequestTimeout, $"{path}:DefaultRequestTimeout", errors);
            AzureValidationHelpers.ValidatePositive(t.CredentialAcquisitionTimeout, $"{path}:CredentialAcquisitionTimeout", errors);
            AzureValidationHelpers.ValidatePositive(t.HealthCheckTimeout, $"{path}:HealthCheckTimeout", errors);
            AzureValidationHelpers.ValidatePositive(t.ShutdownGracePeriod, $"{path}:ShutdownGracePeriod", errors);
        }

        private static void ValidateTelemetry(AzureTelemetryOptions t, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.Telemetry;
            if (t.SamplingStrategy == AzureSamplingStrategy.TraceIdRatio &&
                (t.SamplingRatio < 0 || t.SamplingRatio > 1))
                errors.Add($"{path}:SamplingRatio must be within [0,1] when SamplingStrategy is TraceIdRatio.");
        }

        private static void ValidateSecurity(AzureSecurityOptions s, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.Security;
            foreach (var port in s.EndpointSecurityOptions.AllowedPorts)
                if (port < 1 || port > 65535)
                    errors.Add($"{path}:EndpointsOptions:AllowedPorts contains invalid port {port}.");
        }

        private static void ValidateKillSwitch(AzureKillSwitchOptions k, ICollection<string> errors)
        {
            const string path = AzureConfigurationPaths.KillSwitch;
            if (k.Enabled && k.EffectiveAt == DateTimeOffset.MinValue)
                errors.Add($"{path}:EffectiveAt must be set when KillSwitchOptions is Enabled.");
        }

    }


}
