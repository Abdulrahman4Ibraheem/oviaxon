using System.Collections.Frozen;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal sealed partial class GoogleOptionsValidator : IValidateOptions<GoogleCloudOptions>
    {
        public ValidateOptionsResult Validate(string? name, GoogleCloudOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            GoogleValidationReport report = Validate(options);
            if (report.IsValid)
                return ValidateOptionsResult.Success;

            string message = string.Join(
                Environment.NewLine,
                report.Errors.Select(static e => $"[{e.Path}] {e.Message}"));

            return ValidateOptionsResult.Fail(message);
        }

        public static GoogleValidationReport Validate(GoogleCloudOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            GoogleValidationContext context = new(options);
            GoogleValidationCollector report = new(options.ValidationOptions.Mode);

            if (!options.Enabled)
                return report.Build();

            GoogleValidationHelpers.ValidateEnum(options.Environment, GoogleConfigurationPaths.Root + ":Environment", report);
            GoogleValidationHelpers.ValidateRequiredLength(options.DeploymentLabel, 1, 128, GoogleConfigurationPaths.Root + ":DeploymentLabel", report);

            ValidateDefaults(options.DefaultsOptions, report);
            ValidateAuthentication(options.AuthenticationOptions, options.SecurityOptions, report);
            ValidateClient(options.ClientOptions, options.SecurityOptions, report);
            ValidateNetwork(options.NetworkOptions, options.SecurityOptions, report);
            ValidateSecurity(options.SecurityOptions, report);
            ValidateRetry(options.RetryOptions, GoogleConfigurationPaths.Retry, report);
            ValidateResilience(options.ResilienceOptions, report);
            ValidateTimeouts(options.TimeoutsOptions, report);
            ValidateDiagnostics(options.DiagnosticsOptions, report);
            ValidateTelemetry(options.TelemetryOptions, report);
            ValidateQuota(options.QuotaOptions, options.SecurityOptions, report);
            ValidateKillSwitch(options.KillSwitchOptions, report);
            ValidateValidationOptions(options.ValidationOptions, report);

            ValidateServices(options.ServicesManagers, context, report);
            return report.Build();
        }

        public static void ValidateDefaults(GoogleDefaultsOptions o, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.ApplicationName, 1, 256, GoogleConfigurationPaths.Defaults + ":ApplicationName", report);
            GoogleValidationHelpers.ValidateProjectReference(o.ProjectId, GoogleConfigurationPaths.Defaults + ":ProjectId", report);
            GoogleValidationHelpers.ValidateProjectReference(o.QuotaProjectId, GoogleConfigurationPaths.Defaults + ":QuotaProjectId", report);
            GoogleValidationHelpers.ValidateRegion(o.Region, GoogleConfigurationPaths.Defaults + ":Region", report);
            GoogleValidationHelpers.ValidateLocation(o.Location, GoogleConfigurationPaths.Defaults + ":Location", report);
            GoogleValidationHelpers.ValidateUniverseDomain(o.UniverseDomain, GoogleConfigurationPaths.Defaults + ":UniverseDomain", report);
            GoogleValidationHelpers.ValidateEnum(o.Transport, GoogleConfigurationPaths.Defaults + ":Transport", report, allowNull: true);
            GoogleValidationHelpers.ValidateTimeout(o.AcquisitionTimeout, GoogleConfigurationPaths.Defaults + ":AcquisitionTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidateTimeout(o.RequestTimeout, GoogleConfigurationPaths.Defaults + ":RequestTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidateCaching(o.DefaultCachingOptions, GoogleConfigurationPaths.Defaults + ":DefaultCachingOptions", report);
            GoogleValidationHelpers.ValidateLabels(o.ApplicationLabels, GoogleConfigurationPaths.Defaults + ":ApplicationLabels", report);
        }

        public static void ValidateAuthentication(
            GoogleAuthenticationOptions o,
            GoogleSecurityOptions security,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Source, GoogleConfigurationPaths.Authentication + ":Source", report);
            GoogleValidationHelpers.ValidateTimeout(o.AcquisitionTimeout, GoogleConfigurationPaths.Authentication + ":AcquisitionTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.RefreshAhead, GoogleConfigurationPaths.Authentication + ":RefreshAhead", report, allowNull: true);
            GoogleValidationHelpers.ValidateScopes(o.Scopes, GoogleConfigurationPaths.Authentication + ":Scopes", report);
            GoogleValidationHelpers.ValidateUniverseDomain(o.UniverseDomainOverride, GoogleConfigurationPaths.Authentication + ":UniverseDomainOverride", report);
            ValidateRetry(o.CredentialRetryOptions, GoogleConfigurationPaths.Authentication + ":CredentialRetryOptions", report);

            switch (o.Source)
            {
                case GoogleCredentialSource.ServiceAccount:
                    ValidateServiceAccount(o.ServiceAccountOptions, security, report);
                    break;
                case GoogleCredentialSource.ExternalAccount:
                    ValidateExternalAccount(o.ExternalAccountOptions, security, report);
                    break;
                case GoogleCredentialSource.ExternalAccountAuthorizedUser:
                    ValidateExternalAccountAuthorizedUser(o.ExternalAccountAuthorizedUserOptions, report);
                    break;
                case GoogleCredentialSource.ImpersonatedServiceAccount:
                    ValidateImpersonation(o.ImpersonatedServiceAccountOptions, report);
                    break;
                case GoogleCredentialSource.AuthorizedUser:
                    ValidateAuthorizedUser(o.AuthorizedUserOptions, report);
                    break;
                case GoogleCredentialSource.ComputeEngine:
                    GoogleValidationHelpers.ValidateTimeout(
                        o.ComputeEngineOptions.MetadataServerTimeout,
                        GoogleConfigurationPaths.ComputeEngine + ":MetadataServerTimeout",
                        report,
                        false);
                    GoogleValidationHelpers.ValidateRange(o.ComputeEngineOptions.MetadataServerRetryCount, 0, 10, GoogleConfigurationPaths.ComputeEngine + ":MetadataServerRetryCount", report);
                    break;
                case GoogleCredentialSource.AccessToken:
                    ValidateAccessToken(o.AccessTokenOptions, report);
                    break;
                case GoogleCredentialSource.ApplicationDefault:
                    break;
                default:
                    report.Error(GoogleConfigurationPaths.Authentication + ":Source", "Unsupported credential source.");
                    break;
            }

            if (o.DomainWideDelegationOptions.Enabled)
            {
                ValidateDomainWideDelegation(o.DomainWideDelegationOptions, report);
                if (o.Source != GoogleCredentialSource.ServiceAccount)
                    report.Error(GoogleConfigurationPaths.Authentication + ":DomainWideDelegationOptions", "Domain-Wide Delegation requires ServiceAccountOptions credential source.");
            }
        }

        public static void ValidateServiceAccount(
            GoogleServiceAccountOptions o,
            GoogleSecurityOptions security,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.KeySource, GoogleConfigurationPaths.ServiceAccount + ":KeySource", report);

            switch (o.KeySource)
            {
                case GoogleServiceAccountKeySource.FilePath:
                    if (string.IsNullOrWhiteSpace(o.FilePath))
                        report.Error(GoogleConfigurationPaths.ServiceAccount + ":FilePath", "FilePath is required when KeySource is FilePath.", true);
                    else
                        ValidateCredentialFilePath(o.FilePath, o.CredentialFileSecurityOptions, GoogleConfigurationPaths.ServiceAccount + ":FilePath", report, GoogleCredentialJsonTypes.ServiceAccount, validateJsonContent: true);
                    break;
                case GoogleServiceAccountKeySource.JsonReference:
                    GoogleValidationHelpers.RequireConfiguredReference(o.JsonSecretReference, GoogleConfigurationPaths.ServiceAccount + ":JsonSecretReference", report);
                    ValidateSecretReference(o.JsonSecretReference, GoogleConfigurationPaths.ServiceAccount + ":JsonSecretReference", report);
                    break;
                case GoogleServiceAccountKeySource.Base64Reference:
                    GoogleValidationHelpers.RequireConfiguredReference(o.Base64SecretReference, GoogleConfigurationPaths.ServiceAccount + ":Base64SecretReference", report);
                    ValidateSecretReference(o.Base64SecretReference, GoogleConfigurationPaths.ServiceAccount + ":Base64SecretReference", report);
                    break;
            }
        }

        public static void ValidateExternalAccount(
            GoogleExternalAccountOptions o,
            GoogleSecurityOptions security,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Kind, GoogleConfigurationPaths.ExternalAccount + ":Kind", report);
            GoogleValidationHelpers.ValidateEnum(o.SourceType, GoogleConfigurationPaths.ExternalAccount + ":SourceType", report);
            GoogleValidationHelpers.ValidateEnum(o.Format, GoogleConfigurationPaths.ExternalAccount + ":Format", report);

            GoogleValidationHelpers.ValidateNonEmpty(o.Audience, GoogleConfigurationPaths.ExternalAccount + ":Audience", report);
            if (o.SecurityOptions.ValidateAudienceShape && !string.IsNullOrWhiteSpace(o.Audience) &&
                !GoogleValidationHelpers.IsAudienceShapeValid(o.Audience, o.Kind))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":Audience", "Audience does not match the expected workload/workforce resource shape.");

            if (!GoogleSubjectTokenTypes.IsKnown(o.SubjectTokenType))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":SubjectTokenType", "Unsupported subject token type.");

            ValidateSts(o.StsEndpointOptions, o.SecurityOptions, report);

            switch (o.SourceType)
            {
                case GoogleExternalAccountSourceType.File:
                    if (string.IsNullOrWhiteSpace(o.SourceFilePath))
                        report.Error(GoogleConfigurationPaths.ExternalAccount + ":SourceFilePath", "SourceFilePath is required for File source.", true);
                    else
                        ValidateCredentialFilePath(o.SourceFilePath, o.CredentialFileSecurityOptions, GoogleConfigurationPaths.ExternalAccount + ":SourceFilePath", report, null, validateJsonContent: o.Format == GoogleExternalAccountCredentialFormat.Json);
                    if (o.Format == GoogleExternalAccountCredentialFormat.Json && string.IsNullOrWhiteSpace(o.SubjectTokenFieldName))
                        report.Error(GoogleConfigurationPaths.ExternalAccount + ":SubjectTokenFieldName", "SubjectTokenFieldName is required for JSON subject tokens.");
                    break;

                case GoogleExternalAccountSourceType.Url:
                    ValidateExternalSourceUrl(o.SourceUrl, o.SourceUrlHeaders, o.SecurityOptions, security, report);
                    if (o.Format == GoogleExternalAccountCredentialFormat.Json && string.IsNullOrWhiteSpace(o.SubjectTokenFieldName))
                        report.Error(GoogleConfigurationPaths.ExternalAccount + ":SubjectTokenFieldName", "SubjectTokenFieldName is required for JSON subject tokens.");
                    ValidateHeaders(o.SourceUrlHeaders, GoogleConfigurationPaths.ExternalAccount + ":SourceUrlHeaders", report);
                    break;

                case GoogleExternalAccountSourceType.Aws:
                    ValidateAwsSource(o.AwsCredentialSourceOptions, o.SecurityOptions, report);
                    if (!string.Equals(o.SubjectTokenType, GoogleSubjectTokenTypes.Aws4Request, StringComparison.Ordinal))
                        report.Error(GoogleConfigurationPaths.ExternalAccount + ":SubjectTokenType", "AWS credential source requires AWS4 subject token type.");
                    break;

                case GoogleExternalAccountSourceType.Executable:
                    ValidateExecutableSource(o, report);
                    break;
            }

            if (o.ServiceAccountTokenLifetime is not null && string.IsNullOrWhiteSpace(o.ServiceAccountImpersonationUrl))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":ServiceAccountTokenLifetime", "ServiceAccountTokenLifetime requires ServiceAccountImpersonationUrl.");
            if (!string.IsNullOrWhiteSpace(o.ServiceAccountImpersonationUrl))
                GoogleValidationHelpers.ValidateHttpsUri(o.ServiceAccountImpersonationUrl, GoogleConfigurationPaths.ExternalAccount + ":ServiceAccountImpersonationUrl", report);
            ValidateLifetime(o.ServiceAccountTokenLifetime, GoogleConfigurationPaths.ExternalAccount + ":ServiceAccountTokenLifetime", allowExtended: true, report);
            if (o.Kind == GoogleExternalAccountKind.Workforce)
                GoogleValidationHelpers.ValidateProjectReference(o.WorkforcePoolUserProject, GoogleConfigurationPaths.ExternalAccount + ":WorkforcePoolUserProject", report, required: true);
            else if (!string.IsNullOrWhiteSpace(o.WorkforcePoolUserProject))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":WorkforcePoolUserProject", "WorkforcePoolUserProject is only valid for Workforce Identity Federation.");
        }

        public static void ValidateSts(GoogleStsEndpointOptions o, GoogleExternalAccountSecurityOptions security, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Mode, GoogleConfigurationPaths.ExternalAccount + ":StsEndpointOptions:Mode", report);
            switch (o.Mode)
            {
                case GoogleStsEndpointMode.Global:
                    if (!string.IsNullOrWhiteSpace(o.CustomTokenUrl) || !string.IsNullOrWhiteSpace(o.Region))
                        report.Error(GoogleConfigurationPaths.ExternalAccount + ":StsEndpointOptions", "Region and CustomTokenUrl must be empty when STS mode is Global.");
                    break;
                case GoogleStsEndpointMode.Regional:
                    GoogleValidationHelpers.ValidateRegion(o.Region, GoogleConfigurationPaths.ExternalAccount + ":StsEndpointOptions:Region", report, required: true);
                    if (!string.IsNullOrWhiteSpace(o.CustomTokenUrl))
                        report.Error(GoogleConfigurationPaths.ExternalAccount + ":StsEndpointOptions:CustomTokenUrl", "CustomTokenUrl must be empty when STS mode is Regional.");
                    break;
                case GoogleStsEndpointMode.Custom:
                    if (!string.IsNullOrWhiteSpace(o.Region))
                        report.Error(GoogleConfigurationPaths.ExternalAccount + ":StsEndpointOptions:Region", "Region must be empty when STS mode is Custom.");
                    GoogleValidationHelpers.ValidateHttpsUri(o.CustomTokenUrl, GoogleConfigurationPaths.ExternalAccount + ":StsEndpointOptions:CustomTokenUrl", report);
                    if (!string.IsNullOrWhiteSpace(o.CustomTokenUrl) && Uri.TryCreate(o.CustomTokenUrl, UriKind.Absolute, out Uri? uri))
                    {
                        if (!security.AllowedTokenHosts.Contains(uri.Host) && security.AllowedTokenHosts.Count > 0)
                            report.Error(GoogleConfigurationPaths.ExternalAccount + ":StsEndpointOptions:CustomTokenUrl", "Custom STS host is not in AllowedTokenHosts.", true);
                        if (GoogleHostMatcher.IsSandboxLabel(uri.Host) && !security.AllowSandboxStsEndpoint)
                            report.Error(GoogleConfigurationPaths.ExternalAccount + ":StsEndpointOptions:CustomTokenUrl", "Sandbox STS is disabled by policy.", true);
                    }
                    break;
            }
        }

        public static void ValidateAwsSource(GoogleAwsCredentialSourceOptions o, GoogleExternalAccountSecurityOptions security, GoogleValidationCollector report)
        {
            if (!string.Equals(o.EnvironmentId, GoogleExternalAccountDefaults.AwsEnvironmentId, StringComparison.Ordinal))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":AwsCredentialSourceOptions:EnvironmentId", "Only aws1 is supported by Google's external account schema.");

            ValidateAwsMetadataUrl(o.RegionUrl, security, GoogleConfigurationPaths.ExternalAccount + ":AwsCredentialSourceOptions:RegionUrl", report);
            ValidateAwsMetadataUrl(o.CredentialUrl, security, GoogleConfigurationPaths.ExternalAccount + ":AwsCredentialSourceOptions:CredentialUrl", report);
            ValidateAwsMetadataUrl(o.Imdsv2SessionTokenUrl, security, GoogleConfigurationPaths.ExternalAccount + ":AwsCredentialSourceOptions:Imdsv2SessionTokenUrl", report);

            if (!string.IsNullOrWhiteSpace(o.RegionalCredentialVerificationUrl))
            {
                if (!o.RegionalCredentialVerificationUrl.Contains("{region}", StringComparison.Ordinal))
                    report.Error(GoogleConfigurationPaths.ExternalAccount + ":AwsCredentialSourceOptions:RegionalCredentialVerificationUrl", "URL must contain the {region} placeholder.");
                if (!o.RegionalCredentialVerificationUrl.Contains("Action=GetCallerIdentity", StringComparison.OrdinalIgnoreCase))
                    report.Error(GoogleConfigurationPaths.ExternalAccount + ":AwsCredentialSourceOptions:RegionalCredentialVerificationUrl", "URL must target AWS GetCallerIdentity.");
                GoogleValidationHelpers.ValidateHttpsUri(o.RegionalCredentialVerificationUrl.Replace("{region}", "us-east-1", StringComparison.Ordinal), GoogleConfigurationPaths.ExternalAccount + ":AwsCredentialSourceOptions:RegionalCredentialVerificationUrl", report);
            }
        }

        public static void ValidateExecutableSource(GoogleExternalAccountOptions o, GoogleValidationCollector report)
        {
            if (!o.SecurityOptions.AllowExecutable)
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":SecurityOptions:AllowExecutable", "Executable credential sources are disabled by policy.", true);
            if (string.IsNullOrWhiteSpace(o.ExecutablePath))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":ExecutablePath", "ExecutablePath is required.", true);
            else if (Path.IsPathRooted(o.ExecutablePath) == false)
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":ExecutablePath", "ExecutablePath must be absolute.", true);

            GoogleValidationHelpers.ValidatePositive(o.ExecutableTimeout, GoogleConfigurationPaths.ExternalAccount + ":ExecutableTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.ExecutableInteractiveTimeout, GoogleConfigurationPaths.ExternalAccount + ":ExecutableInteractiveTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.SecurityOptions.MaxExecutableRuntime, GoogleConfigurationPaths.ExternalAccount + ":SecurityOptions:MaxExecutableRuntime", report, allowNull: true);

            if (!string.IsNullOrWhiteSpace(o.ExecutablePath) && o.SecurityOptions.AllowedExecutablePaths.Count > 0 &&
                !o.SecurityOptions.AllowedExecutablePaths.Contains(Path.GetFullPath(o.ExecutablePath)))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":ExecutablePath", "ExecutablePath is not in AllowedExecutablePaths.", true);

            if (o.SecurityOptions.RequireSignedExecutable)
                report.Warning(GoogleConfigurationPaths.ExternalAccount + ":SecurityOptions:RequireSignedExecutable", "Code-signature verification is runtime/OS-specific and must be enforced by the executable launcher.");
        }

        public static void ValidateExternalAccountAuthorizedUser(GoogleExternalAccountAuthorizedUserOptions o, GoogleValidationCollector report)
        {
            ValidateSecretReference(o.JsonSecretReference, GoogleConfigurationPaths.ExternalAccountAuthorizedUser + ":JsonSecretReference", report);
            ValidateInlineJson(o.InlineJson, o.AllowInlineJson, GoogleCredentialJsonTypes.ExternalAccountAuthorizedUser, GoogleConfigurationPaths.ExternalAccountAuthorizedUser + ":InlineJson", report);
            if (o.JsonSecretReference is null && string.IsNullOrWhiteSpace(o.InlineJson))
                report.Error(GoogleConfigurationPaths.ExternalAccountAuthorizedUser, "Either JsonSecretReference or InlineJson must be configured.", true);
        }

        public static void ValidateImpersonation(GoogleImpersonatedServiceAccountOptions o, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateServiceAccountEmail(o.TargetPrincipal, GoogleConfigurationPaths.ImpersonatedServiceAccount + ":TargetPrincipal", report, required: true);
            GoogleValidationHelpers.ValidateServiceAccountEmails(o.DelegateAccounts, GoogleConfigurationPaths.ImpersonatedServiceAccount + ":DelegateAccounts", report);
            GoogleValidationHelpers.ValidateScopes(o.Scopes, GoogleConfigurationPaths.ImpersonatedServiceAccount + ":Scopes", report, required: true);
            GoogleValidationHelpers.ValidateEnum(o.CredentialSource, GoogleConfigurationPaths.ImpersonatedServiceAccount + ":CredentialSource", report);
            ValidateLifetime(o.Lifetime, GoogleConfigurationPaths.ImpersonatedServiceAccount + ":Lifetime", o.AllowExtendedLifetime, report);
        }

        public static void ValidateAuthorizedUser(GoogleAuthorizedUserOptions o, GoogleValidationCollector report)
        {
            ValidateSecretReference(o.JsonSecretReference, GoogleConfigurationPaths.AuthorizedUser + ":JsonSecretReference", report);
            ValidateInlineJson(o.InlineJson, o.AllowInlineJson, GoogleCredentialJsonTypes.AuthorizedUser, GoogleConfigurationPaths.AuthorizedUser + ":InlineJson", report);
            if (o.JsonSecretReference is null && string.IsNullOrWhiteSpace(o.InlineJson))
                report.Error(GoogleConfigurationPaths.AuthorizedUser, "Either JsonSecretReference or InlineJson must be configured.", true);
        }

        public static void ValidateAccessToken(GoogleAccessTokenOptions o, GoogleValidationCollector report)
        {
            ValidateSecretReference(o.TokenSecretReference, GoogleConfigurationPaths.AccessToken + ":TokenSecretReference", report);
            if (o.RequireExplicitReference &&
                (o.TokenSecretReference is null || string.IsNullOrWhiteSpace(o.TokenSecretReference.Reference)))
                report.Error(GoogleConfigurationPaths.AccessToken + ":TokenSecretReference:Reference", "A token secret reference is required.", true);
            if (o.ExpiresAt is not null && o.ExpiresAt <= DateTimeOffset.UtcNow)
                report.Warning(GoogleConfigurationPaths.AccessToken + ":ExpiresAt", "Configured token expiry is already in the past.");
        }

        public static void ValidateDomainWideDelegation(GoogleDomainWideDelegationOptions o, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEmail(o.Subject, GoogleConfigurationPaths.DomainWideDelegation + ":Subject", report, required: true);
            if (!string.IsNullOrWhiteSpace(o.Subject) && o.Subject.EndsWith("gserviceaccount.com", StringComparison.OrdinalIgnoreCase))
                report.Error(GoogleConfigurationPaths.DomainWideDelegation + ":Subject", "Domain-Wide Delegation Subject must be a Workspace user identity, not a service-account principal.");
            GoogleValidationHelpers.ValidateScopes(o.Scopes, GoogleConfigurationPaths.DomainWideDelegation + ":Scopes", report, required: true);
            if (!o.RequireServiceAccountKeyMaterial)
                report.Warning(
                    GoogleConfigurationPaths.DomainWideDelegation + ":RequireServiceAccountKeyMaterial",
                    "Domain-Wide Delegation is enabled without requiring service-account key material; ensure the runtime credential source supports the delegation flow.");
        }

        public static void ValidateClient(
            GoogleClientOptions o,
            GoogleSecurityOptions security,
            GoogleValidationCollector report)
        {
            if (!string.IsNullOrWhiteSpace(o.Endpoint))
                ValidateEndpointAddress(o.Endpoint, GoogleConfigurationPaths.Client + ":Endpoint", security, null, report);
        }

        public static void ValidateNetwork(GoogleNetworkOptions o, GoogleSecurityOptions security, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRange(o.HttpTransportOptions.MaxConnectionsPerServer, 1, 100000, GoogleConfigurationPaths.Network + ":HttpTransportOptions:MaxConnectionsPerServer", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.HttpTransportOptions.PooledConnectionLifetime, GoogleConfigurationPaths.Network + ":HttpTransportOptions:PooledConnectionLifetime", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.HttpTransportOptions.PooledConnectionIdleTimeout, GoogleConfigurationPaths.Network + ":HttpTransportOptions:PooledConnectionIdleTimeout", report, allowNull: true);
            if (o.HttpTransportOptions.EnableHttp3MultipleConnections && !o.HttpTransportOptions.EnableHttp2MultipleConnections)
                report.Warning(GoogleConfigurationPaths.Network + ":HttpTransportOptions", "HTTP/3 is enabled while HTTP/2 is disabled. This can be intentional but should be tested against the deployed proxy/network path.");

            ValidateHeaders(o.HttpTransportOptions.DefaultHeaders, GoogleConfigurationPaths.Network + ":HttpTransportOptions:DefaultHeaders", report);
            GoogleValidationHelpers.ValidatePositive(o.GrpcTransportOptions.KeepAliveTime, GoogleConfigurationPaths.Network + ":GrpcTransportOptions:KeepAliveTime", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.GrpcTransportOptions.KeepAliveTimeout, GoogleConfigurationPaths.Network + ":GrpcTransportOptions:KeepAliveTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidateRange(o.GrpcTransportOptions.MaxReceiveMessageSizeBytes, 1, int.MaxValue, GoogleConfigurationPaths.Network + ":GrpcTransportOptions:MaxReceiveMessageSizeBytes", report, allowNull: true);
            GoogleValidationHelpers.ValidateRange(o.GrpcTransportOptions.MaxSendMessageSizeBytes, 1, int.MaxValue, GoogleConfigurationPaths.Network + ":GrpcTransportOptions:MaxSendMessageSizeBytes", report, allowNull: true);
            GoogleValidationHelpers.ValidateEnum(o.GrpcTransportOptions.Adapter, GoogleConfigurationPaths.Network + ":GrpcTransportOptions:Adapter", report, allowNull: true);
            GoogleValidationHelpers.ValidateEnum(o.RestTransportOptions.Adapter, GoogleConfigurationPaths.Network + ":RestTransportOptions:Adapter", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.RestTransportOptions.HttpClientTimeout, GoogleConfigurationPaths.Network + ":RestTransportOptions:HttpClientTimeout", report, allowNull: true);
            if (o.RestTransportOptions.BaseUri is not null)
                ValidateAbsoluteUriSecurity(o.RestTransportOptions.BaseUri, GoogleConfigurationPaths.Network + ":RestTransportOptions:BaseUri", security, report);
            if (o.RestTransportOptions.BaseUri is not null && o.RestTransportOptions.BaseUri.AbsoluteUri.Length > o.RestTransportOptions.MaxUrlLength)
                report.Error(GoogleConfigurationPaths.Network + ":RestTransportOptions:BaseUri", "BaseUri length exceeds MaxUrlLength.");
        }

        public static void ValidateSecurity(GoogleSecurityOptions o, GoogleValidationCollector report)
        {
            foreach (int port in o.EndpointSecurityPolicyOptions.AllowedPorts)
                if (port is < 1 or > 65535)
                    report.Error(GoogleConfigurationPaths.Security + ":EndpointSecurityPolicyOptions:AllowedPorts", $"Port {port} is outside 1-65535.", true);

            foreach (string host in o.EndpointSecurityPolicyOptions.GloballyAllowedHosts)
                if (!GoogleHostMatcher.IsValidPattern(host))
                    report.Error(GoogleConfigurationPaths.Security + ":EndpointSecurityPolicyOptions:GloballyAllowedHosts", $"Invalid hostname pattern '{host}'.", true);

            GoogleValidationHelpers.ValidateCredentialFilePolicy(o.CredentialFileSecurityPolicyOptions, GoogleConfigurationPaths.Security + ":CredentialFileSecurityPolicyOptions", report);
        }

        public static void ValidateRetry(GoogleRetryOptions o, string path, GoogleValidationCollector report)
        {
            if (!o.Enabled)
                return;
            if (o.MaxRetries < 0 || o.MaxRetries > 100)
                report.Error(path + ":MaxRetries", "MaxRetries must be between 0 and 100.");
            GoogleValidationHelpers.ValidatePositive(o.InitialDelay, path + ":InitialDelay", report);
            GoogleValidationHelpers.ValidatePositive(o.MaxDelay, path + ":MaxDelay", report);
            if (o.MaxDelay < o.InitialDelay)
                report.Error(path + ":MaxDelay", "MaxDelay must be greater than or equal to InitialDelay.");
            if (o.JitterRatio is < 0 or > 1 || double.IsNaN(o.JitterRatio) || double.IsInfinity(o.JitterRatio))
                report.Error(path + ":JitterRatio", "JitterRatio must be finite and between 0 and 1.");

            //

        }

        public static void ValidateResilience(GoogleResilienceOptions o, GoogleValidationCollector report)
        {
            GoogleCircuitBreakerOptions circuit = o.CircuitBreakerOptions;
            if (circuit.FailureRatio is <= 0 or > 1 || double.IsNaN(circuit.FailureRatio) || double.IsInfinity(circuit.FailureRatio))
                report.Error(GoogleConfigurationPaths.Resilience + ":CircuitBreakerOptions:FailureRatio", "FailureRatio must be finite and in (0,1].");
            GoogleValidationHelpers.ValidateRange(circuit.MinimumThroughput, 1, 1000000, GoogleConfigurationPaths.Resilience + ":CircuitBreakerOptions:MinimumThroughput", report);
            GoogleValidationHelpers.ValidatePositive(circuit.SamplingWindowDuration, GoogleConfigurationPaths.Resilience + ":CircuitBreakerOptions:SamplingWindowDuration", report);
            GoogleValidationHelpers.ValidatePositive(circuit.BreakDuration, GoogleConfigurationPaths.Resilience + ":CircuitBreakerOptions:BreakDuration", report);

            GoogleValidationHelpers.ValidateEnum(o.RateLimiterOptions.Strategy, GoogleConfigurationPaths.Resilience + ":RateLimiterOptions:Strategy", report);
            GoogleValidationHelpers.ValidateRange(o.RateLimiterOptions.PermitLimit, 1, 100000000, GoogleConfigurationPaths.Resilience + ":RateLimiterOptions:PermitLimit", report);
            GoogleValidationHelpers.ValidatePositive(o.RateLimiterOptions.Window, GoogleConfigurationPaths.Resilience + ":RateLimiterOptions:Window", report);
            GoogleValidationHelpers.ValidateRange(o.RateLimiterOptions.QueueLimit, 0, 100000000, GoogleConfigurationPaths.Resilience + ":RateLimiterOptions:QueueLimit", report);

            GoogleValidationHelpers.ValidateRange(o.ConcurrencyLimiterOptions.MaxParallelizationConcurrentRequests, 1, 1000000, GoogleConfigurationPaths.Resilience + ":ConcurrencyLimiterOptions:MaxParallelizationConcurrentRequests", report);
            GoogleValidationHelpers.ValidateRange(o.ConcurrencyLimiterOptions.MaxQueuedActionsRequests, 0, 100000000, GoogleConfigurationPaths.Resilience + ":ConcurrencyLimiterOptions:MaxQueuedActionsRequests", report);
        }

        public static void ValidateTimeouts(GoogleTimeoutsOptions o, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidatePositive(o.DefaultRequestTimeout, GoogleConfigurationPaths.Timeouts + ":DefaultRequestTimeout", report);
            GoogleValidationHelpers.ValidatePositive(o.CredentialAcquisitionTimeout, GoogleConfigurationPaths.Timeouts + ":CredentialAcquisitionTimeout", report);
            GoogleValidationHelpers.ValidatePositive(o.MetadataServerTimeout, GoogleConfigurationPaths.Timeouts + ":MetadataServerTimeout", report);
            GoogleValidationHelpers.ValidatePositive(o.HealthCheckTimeout, GoogleConfigurationPaths.Timeouts + ":HealthCheckTimeout", report);
            GoogleValidationHelpers.ValidatePositive(o.ShutdownGracePeriod, GoogleConfigurationPaths.Timeouts + ":ShutdownGracePeriod", report);
        }

        internal static void ValidateDiagnostics(GoogleDiagnosticsOptions o, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.MinimumLevel, GoogleConfigurationPaths.Diagnostics + ":MinimumLevel", report);
            ValidateHeadersAsNames(o.SensitiveHeaders, GoogleConfigurationPaths.Diagnostics + ":SensitiveHeaders", report);
            GoogleValidationHelpers.ValidateStrings(o.SensitiveQueryParameters, GoogleConfigurationPaths.Diagnostics + ":SensitiveQueryParameters", report, allowEmpty: false);
            
            if(o.IsLoggingEnabled)
            {
                if (o.MinimumLevel == GoogleLogLevel.None)
                    report.Warning(GoogleConfigurationPaths.Diagnostics + ":MinimumLevel", "Logging is enabled but MinimumLevel is set to None.");

                if ((o.IsLogRequestContentEnabled || o.IsLogResponseContentEnabled) && !o.RedactSensitiveHeaders)
                    report.Error(GoogleConfigurationPaths.Diagnostics, "Request/response content logging requires sensitive-header redaction to remain enabled.", true);
                
            }
            
            if (o.AllowCredentialPathLogging)
                report.Warning(GoogleConfigurationPaths.Diagnostics + ":AllowCredentialPathLogging", "Credential paths may reveal filesystem layout and should only be enabled in controlled diagnostics.");
        }

        public static void ValidateTelemetry(GoogleTelemetryOptions o, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.SamplingOptions.RootSamplingType, GoogleConfigurationPaths.Telemetry + ":SamplingOptions:RootSamplingType", report);
            if (o.SamplingOptions.RootSamplingRatio is < 0 or > 1 || double.IsNaN(o.SamplingOptions.RootSamplingRatio) || double.IsInfinity(o.SamplingOptions.RootSamplingRatio))
                report.Error(GoogleConfigurationPaths.Telemetry + ":SamplingOptions:RootSamplingRatio", "RootSamplingRatio must be finite and between 0 and 1.");
            if (o.SamplingOptions.RootSamplingType != GoogleSamplingType.TraceIdRatio && o.SamplingOptions.RootSamplingRatio != 0.1)
                report.Warning(GoogleConfigurationPaths.Telemetry + ":SamplingOptions:RootSamplingRatio", "RootSamplingRatio has no effect unless RootSamplingType is TraceIdRatio.");
            GoogleValidationHelpers.ValidateRequiredLength(o.ServiceName, 1, 256, GoogleConfigurationPaths.Telemetry + ":ServiceName", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.ServiceVersion, 1, 128, GoogleConfigurationPaths.Telemetry + ":ServiceVersion", report);
            GoogleValidationHelpers.ValidateLabels(o.ResourceAttributes, GoogleConfigurationPaths.Telemetry + ":ResourceAttributes", report);
        }

        public static void ValidateQuota(GoogleQuotaOptions o, GoogleSecurityOptions security, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateProjectReference(o.DefaultQuotaProjectId, GoogleConfigurationPaths.Quota + ":DefaultQuotaProjectId", report);
            _ = security;
        }

        public static void ValidateKillSwitch(GoogleKillSwitchOptions o, GoogleValidationCollector report)
        {
            if (o.Enabled)
            {
                if (o.EffectiveAt is null)
                    report.Error(GoogleConfigurationPaths.KillSwitch + ":EffectiveAt", "EffectiveAt is required when kill switch is enabled.", true);
                GoogleValidationHelpers.ValidateRequiredLength(o.Reason, 1, 512, GoogleConfigurationPaths.KillSwitch + ":Reason", report);
            }
        }

        public static void ValidateValidationOptions(GoogleValidationOptions o, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Mode, GoogleConfigurationPaths.Validation + ":Mode", report);
            GoogleValidationHelpers.ValidateEnum(o.Trigger, GoogleConfigurationPaths.Validation + ":Trigger", report);
            if (o.Mode == GoogleValidationMode.Disabled)
                report.Warning(GoogleConfigurationPaths.Validation + ":Mode", "ValidationOptions is disabled. This should only be used in tightly controlled tooling/tests.");
        }

        public static void ValidateServices(GoogleServicesOptions services, GoogleValidationContext context, GoogleValidationCollector report)
        {
            ValidateService(services.SecretsManagerOptions, nameof(GoogleSecretsManagerOptions), GoogleConfigurationPaths.SecretsManager, context, report, ValidateSecretsManager);
            ValidateService(services.ParameterManagerOptions, nameof(GoogleParameterManagerOptions), GoogleConfigurationPaths.ParameterManager, context, report, ValidateParameterManager);
            ValidateService(services.KeysManagerOptions, nameof(GoogleKeysManagerOptions), GoogleConfigurationPaths.KeysManager, context, report, ValidateKeysManager);
            ValidateService(services.CertificatesManagerOptions, nameof(GoogleCertificatesManagerOptions), GoogleConfigurationPaths.CertificatesManager, context, report, ValidateCertificatesManager);
            ValidateService(services.StorageManagerOptions, nameof(GoogleStorageManagerOptions), GoogleConfigurationPaths.StorageManager, context, report, ValidateStorageManager);
            ValidateService(services.FirestoreManagerOptions, nameof(GoogleFirestoreManagerOptions), GoogleConfigurationPaths.FirestoreManager, context, report, ValidateFirestoreManager);
            ValidateService(services.DatastoreManagerOptions, nameof(GoogleDatastoreManagerOptions), GoogleConfigurationPaths.DatastoreManager, context, report, ValidateDatastoreManager);
            ValidateService(services.CloudTasksManagerOptions, nameof(GoogleCloudTasksManagerOptions), GoogleConfigurationPaths.CloudTasksManager, context, report, ValidateCloudTasksManager);
            ValidateService(services.PubSubManagerOptions, nameof(GooglePubSubManagerOptions), GoogleConfigurationPaths.PubSubManager, context, report, ValidatePubSubManager);
            ValidateService(services.IamCredentialsManagerOptions, nameof(GoogleIamCredentialsManagerOptions), GoogleConfigurationPaths.IamCredentialsManager, context, report, ValidateIamCredentialsManager);
            ValidateService(services.SecurityCommandCenterManagerOptions, nameof(GoogleSecurityCommandCenterManagerOptions), GoogleConfigurationPaths.SecurityCommandCenterManager, context, report, ValidateSecurityCommandCenterManager);
            ValidateService(services.MonitoringManagerOptions, nameof(GoogleMonitoringManagerOptions), GoogleConfigurationPaths.MonitoringManager, context, report, ValidateMonitoringManager);
            ValidateService(services.ComputeManagerOptions, nameof(GoogleComputeManagerOptions), GoogleConfigurationPaths.ComputeManager, context, report, ValidateComputeManager);
            ValidateService(services.NetworksManagerOptions, nameof(GoogleNetworksManagerOptions), GoogleConfigurationPaths.NetworksManager, context, report, ValidateNetworksManager);
            ValidateService(services.ResourceManagerOptions, nameof(GoogleResourceManagerOptions), GoogleConfigurationPaths.ResourceManager, context, report, ValidateResourceManager);
        }

        public delegate void ServiceValidator<T>(T service, string path, GoogleValidationContext context, GoogleValidationCollector report) where T : GoogleServiceOptionsBase;

        public static void ValidateService<T>(T service, string serviceName, string path, GoogleValidationContext context, GoogleValidationCollector report, ServiceValidator<T> serviceValidator)
            where T : GoogleServiceOptionsBase
        {
            ArgumentNullException.ThrowIfNull(service);
            ArgumentNullException.ThrowIfNull(serviceValidator);

            if (!service.Enabled)
                return;

            ValidateCommonService(service, serviceName, path, context, report);
            serviceValidator(service, path, context, report);
        }

        public static void ValidateCommonService(GoogleServiceOptionsBase service, string serviceName, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(service.FailurePolicy, path + ":FailurePolicy", report);
            GoogleValidationHelpers.ValidateProjectReference(service.ProjectIdOverride, path + ":ProjectIdOverride", report);
            GoogleValidationHelpers.ValidateLocation(service.LocationOverride, path + ":LocationOverride", report);
            GoogleValidationHelpers.ValidateProjectReference(service.QuotaProjectIdOverride, path + ":QuotaProjectIdOverride", report);
            ValidateServiceEndpoint(service.ServiceEndpointOptions, serviceName, path, context.SecurityOptions, report);
            if (service.TransportOverride is not null)
                GoogleValidationHelpers.ValidateEnum(service.TransportOverride, path + ":TransportOverride", report);
            if (service.GrpcTransportOverrideOptions is not null)
                ValidateGrpcTransportOverride(service.GrpcTransportOverrideOptions, path + ":GrpcTransportOverrideOptions", report);
            if (service.RestTransportOverrideOptions is not null)
                ValidateRestTransportOverride(service.RestTransportOverrideOptions, path + ":RestTransportOverrideOptions", context.SecurityOptions, report);
            if (service.RetryOverrideOptions is not null)
                ValidateRetryOverride(service.RetryOverrideOptions, path + ":RetryOverrideOptions", report);
            if (service.TimeoutsOverrideOptions is not null)
                ValidateTimeoutOverride(service.TimeoutsOverrideOptions, path + ":TimeoutsOverrideOptions", report);
            if (service.ResilienceOverrideOptions is not null)
                ValidateResilienceOverride(service.ResilienceOverrideOptions, path + ":ResilienceOverrideOptions", report);
            if (service.CachingOverrideOptions is not null)
                ValidateCachingOverride(service.CachingOverrideOptions, path + ":CachingOverrideOptions", report);
            if (service.HealthCheckOverrideOptions is not null)
                ValidateHealthOverride(service.HealthCheckOverrideOptions, path + ":HealthCheckOverrideOptions", report);
            if (service.TimeoutsOverrideOptions?.DefaultRequestTimeout is not null)
                GoogleValidationHelpers.ValidatePositive(service.TimeoutsOverrideOptions.DefaultRequestTimeout, path + ":DefaultRequestTimeout", report);
        }

        public static void ValidateGrpc(GoogleGrpcTransportOptions o, string path, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Adapter, path + ":Adapter", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.KeepAliveTime, path + ":KeepAliveTime", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.KeepAliveTimeout, path + ":KeepAliveTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidateRange(o.MaxReceiveMessageSizeBytes, 1, int.MaxValue, path + ":MaxReceiveMessageSizeBytes", report, allowNull: true);
            GoogleValidationHelpers.ValidateRange(o.MaxSendMessageSizeBytes, 1, int.MaxValue, path + ":MaxSendMessageSizeBytes", report, allowNull: true);
        }

        public static void ValidateRest(GoogleRestTransportOptions o, string path, GoogleSecurityOptions security, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Adapter, path + ":Adapter", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.HttpClientTimeout, path + ":HttpClientTimeout", report, allowNull: true);
            if (o.MaxUrlLength is < 256 or > 65536)
                report.Error(path + ":MaxUrlLength", "MaxUrlLength must be between 256 and 65536.");
            if (o.BaseUri is not null)
                ValidateAbsoluteUriSecurity(o.BaseUri, path + ":BaseUri", security, report);
        }

        public static void ValidateHealth(GoogleHealthCheckOptions o, string path, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Mode, path + ":Mode", report);
            if (o.Mode != GoogleHealthCheckMode.None)
            {
                GoogleValidationHelpers.ValidatePositive(o.Interval, path + ":Interval", report);
                GoogleValidationHelpers.ValidateRange(o.FailureThreshold, 1, 1000, path + ":FailureThreshold", report);
            }
        }


        public static void ValidateGrpcTransportOverride(GoogleGrpcTransportOverrideOptions o, string path, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Adapter, path + ":Adapter", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.KeepAliveTime, path + ":KeepAliveTime", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.KeepAliveTimeout, path + ":KeepAliveTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidateRange(o.MaxReceiveMessageSizeBytes, 1, int.MaxValue, path + ":MaxReceiveMessageSizeBytes", report, allowNull: true);
            GoogleValidationHelpers.ValidateRange(o.MaxSendMessageSizeBytes, 1, int.MaxValue, path + ":MaxSendMessageSizeBytes", report, allowNull: true);
        }

        public static void ValidateRestTransportOverride(GoogleRestTransportOverrideOptions o, string path, GoogleSecurityOptions security, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Adapter, path + ":Adapter", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.HttpClientTimeout, path + ":HttpClientTimeout", report, allowNull: true);
            if (o.MaxUrlLength is < 256 or > 65536)
                report.Error(path + ":MaxUrlLength", "MaxUrlLength must be between 256 and 65536.");
            if (o.BaseUri is not null)
                ValidateAbsoluteUriSecurity(o.BaseUri, path + ":BaseUri", security, report);
        }

        public static void ValidateRetryOverride(GoogleRetryOverrideOptions o, string path, GoogleValidationCollector report)
        {
            if (o.MaxRetries is < 0 or > 100)
                report.Error(path + ":MaxRetries", "MaxRetries must be between 0 and 100.");
            GoogleValidationHelpers.ValidatePositive(o.InitialBackoff, path + ":InitialDelay", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.MaxBackoff, path + ":MaxDelay", report, allowNull: true);
            if (o.InitialBackoff is not null && o.MaxBackoff is not null && o.MaxBackoff < o.InitialBackoff)
                report.Error(path + ":MaxDelay", "MaxDelay must be >= InitialDelay.");
            if (o.JitterRatio is < 0 or > 1 || (o.JitterRatio is not null && (double.IsNaN(o.JitterRatio.Value) || double.IsInfinity(o.JitterRatio.Value))))
                report.Error(path + ":JitterRatio", "JitterRatio must be finite and between 0 and 1.");
        }

        public static void ValidateTimeoutOverride(GoogleTimeoutsOverrideOptions o, string path, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidatePositive(o.DefaultRequestTimeout, path + ":DefaultRequestTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.CredentialAcquisitionTimeout, path + ":CredentialAcquisitionTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.MetadataServerTimeout, path + ":MetadataServerTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.HealthCheckTimeout, path + ":HealthCheckTimeout", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.ShutdownGracePeriod, path + ":ShutdownGracePeriod", report, allowNull: true);
        }

        public static void ValidateResilienceOverride(GoogleResilienceOverrideOptions o, string path, GoogleValidationCollector report)
        {
            if (o.CircuitBreakerOverrideOptions is not null)
            {
                GoogleCircuitBreakerOverrideOptions c = o.CircuitBreakerOverrideOptions;
                if (c.FailureRatio is <= 0 or > 1 || (c.FailureRatio is not null && (double.IsNaN(c.FailureRatio.Value) || double.IsInfinity(c.FailureRatio.Value))))
                    report.Error(path + ":CircuitBreakerOptions:FailureRatio", "FailureRatio must be finite and in (0,1].");
                GoogleValidationHelpers.ValidateRange(c.MinimumThroughput, 1, 1000000, path + ":CircuitBreakerOptions:MinimumThroughput", report, allowNull: true);
                GoogleValidationHelpers.ValidatePositive(c.SamplingWindowDuration, path + ":CircuitBreakerOptions:SamplingWindowDuration", report, allowNull: true);
                GoogleValidationHelpers.ValidatePositive(c.BreakDuration, path + ":CircuitBreakerOptions:BreakDuration", report, allowNull: true);
            }
            if (o.RateLimiterOverrideOptions is not null)
            {
                GoogleRateLimiterOverrideOptions r = o.RateLimiterOverrideOptions;
                GoogleValidationHelpers.ValidateEnum(r.Strategy, path + ":RateLimiterOptions:Strategy", report, allowNull: true);
                GoogleValidationHelpers.ValidateRange(r.PermitLimit, 1, 100000000, path + ":RateLimiterOptions:PermitLimit", report, allowNull: true);
                GoogleValidationHelpers.ValidatePositive(r.Window, path + ":RateLimiterOptions:Window", report, allowNull: true);
                GoogleValidationHelpers.ValidateRange(r.QueueLimit, 0, 100000000, path + ":RateLimiterOptions:QueueLimit", report, allowNull: true);
            }
            if (o.ConcurrencyLimiterOverrideOptions is not null)
            {
                GoogleConcurrencyLimiterOverrideOptions c = o.ConcurrencyLimiterOverrideOptions;
                GoogleValidationHelpers.ValidateRange(c.MaxParallelizationConcurrentRequests, 1, 1000000, path + ":ConcurrencyLimiterOptions:MaxParallelizationConcurrentRequests", report, allowNull: true);
                GoogleValidationHelpers.ValidateRange(c.MaxQueuedActionsRequests, 0, 100000000, path + ":ConcurrencyLimiterOptions:MaxQueuedActionsRequests", report, allowNull: true);
            }
        }

        public static void ValidateCachingOverride(GoogleCachingOverrideOptions o, string path, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidatePositive(o.DefaultTtl, path + ":DefaultTtl", report, allowNull: true);
            GoogleValidationHelpers.ValidateRange(o.MaxEntries, 1, 100000000, path + ":MaxEntries", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.AbsoluteExpiration, path + ":AbsoluteExpiration", report, allowNull: true);
        }

        public static void ValidateHealthOverride(GoogleHealthCheckOverrideOptions o, string path, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Mode, path + ":Mode", report, allowNull: true);
            GoogleValidationHelpers.ValidatePositive(o.Interval, path + ":Interval", report, allowNull: true);
            GoogleValidationHelpers.ValidateRange(o.FailureThreshold, 1, 1000, path + ":FailureThreshold", report, allowNull: true);
        }

        public static void ValidateSecretsManager(GoogleSecretsManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidatePositive(o.ReloadInterval, path + ":ReloadInterval", report, allowNull: true);
            ValidateSecretReference(o.SecretAccessOptions.SecretReference, path + ":SecretAccessOptions:SecretReference", report);
            if (o.SecretFailoverOptions.Enabled)
            {
                GoogleValidationHelpers.ValidateRegions(o.SecretFailoverOptions.Regions, path + ":SecretFailoverOptions:Regions", report);
                GoogleValidationHelpers.ValidateRegion(o.SecretFailoverOptions.PrimaryRegion, path + ":SecretFailoverOptions:PrimaryRegion", report, required: true);
                if (o.SecretFailoverOptions.Regions.Count < 2)
                    report.Warning(path + ":SecretFailoverOptions:Regions", "SecretFailoverOptions requires at least two candidate regions to provide an actual alternate path.");
                if (!string.IsNullOrWhiteSpace(o.SecretFailoverOptions.PrimaryRegion) && o.SecretFailoverOptions.Regions.Count > 0 &&
                    !o.SecretFailoverOptions.Regions.Contains(o.SecretFailoverOptions.PrimaryRegion, StringComparer.OrdinalIgnoreCase))
                    report.Error(path + ":SecretFailoverOptions:PrimaryRegion", "PrimaryRegion must be present in Regions.");
            }
            if (o.SecretRotationOptions.Enabled)
            {
                GoogleValidationHelpers.ValidatePositive(o.SecretRotationOptions.RotationInterval, path + ":SecretRotationOptions:RotationInterval", report);
                GoogleValidationHelpers.ValidatePositive(o.SecretRotationOptions.WarningWindow, path + ":SecretRotationOptions:WarningWindow", report);
                if (o.SecretRotationOptions.WarningWindow >= o.SecretRotationOptions.RotationInterval)
                    report.Error(path + ":SecretRotationOptions:WarningWindow", "WarningWindow must be smaller than RotationInterval.");
            }
        }

        public static void ValidateParameterManager(GoogleParameterManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.DefaultParameterId, 1, 255, path + ":DefaultParameterId", report);
            GoogleValidationHelpers.ValidatePositive(o.ReloadInterval, path + ":ReloadInterval", report, allowNull: true);
        }

        public static void ValidateKeysManager(GoogleKeysManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.KeyRingId, 1, 63, path + ":KeyRingId", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.CryptoKeyId, 1, 63, path + ":CryptoKeyId", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.CryptoKeyVersionId, 1, 63, path + ":CryptoKeyVersionId", report);
            GoogleValidationHelpers.ValidateEnum(o.ExpectedProtectionLevel, path + ":ExpectedProtectionLevel", report);
        }

        public static void ValidateCertificatesManager(GoogleCertificatesManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.DefaultCertificateMapId, 1, 63, path + ":DefaultCertificateMapId", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.DefaultCertificateId, 1, 63, path + ":DefaultCertificateId", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.DefaultDnsAuthorizationId, 1, 63, path + ":DefaultDnsAuthorizationId", report);
        }

        public static void ValidateStorageManager(GoogleStorageManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            if (o.RequiredBuckets.Any(string.IsNullOrWhiteSpace))
                report.Error(path + ":RequiredBuckets", "Required bucket names cannot be empty.");
            if (o.SoftDeleteRetentionDays != 0 && o.SoftDeleteRetentionDays is < 7 or > 90)
                report.Error(path + ":SoftDeleteRetentionDays", "Value must be 0 or between 7 and 90 days.");
            GoogleValidationHelpers.ValidatePositive(o.ResumableUploadThresholdBytes, path + ":ResumableUploadThresholdBytes", report);
            GoogleValidationHelpers.ValidateRange(o.MaxConcurrentUploads, 1, 10000, path + ":MaxConcurrentUploads", report);
            GoogleValidationHelpers.ValidatePositive(o.DefaultPresignedUrlExpiry, path + ":DefaultPresignedUrlExpiry", report, allowNull: true);
            if (o.DefaultPresignedUrlExpiry > TimeSpan.FromDays(7))
                report.Error(path + ":DefaultPresignedUrlExpiry", "V4 signed URL expiry cannot exceed 7 days.");
            if (o.BucketRetentionOptions.LockRetentionPolicy)
            {
                if (o.BucketRetentionOptions.RetentionPeriod is null)
                    report.Error(path + ":BucketRetentionOptions:RetentionPeriod", "RetentionPeriod is required when LockRetentionPolicy is enabled.", true);
                if (!o.BucketRetentionOptions.ConfirmIrreversibleLock)
                    report.Error(path + ":BucketRetentionOptions:ConfirmIrreversibleLock", "BucketRetentionOptions-policy locking is irreversible; explicit confirmation is required.", true);
            }
            if (o.BucketRetentionOptions.RetentionPeriod < TimeSpan.Zero)
                report.Error(path + ":BucketRetentionOptions:RetentionPeriod", "RetentionPeriod cannot be negative.");
            if (o.StorageIpFilterOptions.Enabled && o.StorageIpFilterOptions.AllowedCidrRanges.Count == 0 && o.StorageIpFilterOptions.AllowedVpcSources.Count == 0)
                report.Error(path + ":StorageIpFilterOptions", "At least one CIDR range or VPC source is required when the IP filter is enabled.");
            foreach (string cidr in o.StorageIpFilterOptions.AllowedCidrRanges)
                if (!MyIPNetwork.TryParse(cidr, out _))
                    report.Error(path + ":StorageIpFilterOptions:AllowedCidrRanges", $"Invalid CIDR range '{cidr}'.");
            if (!string.IsNullOrWhiteSpace(o.DefaultKmsKeyName) && !GoogleCryptoKeyName.TryParse(o.DefaultKmsKeyName, out _))
                report.Error(path + ":DefaultKmsKeyName", "DefaultKmsKeyName must be a full Google KMS CryptoKey resource name.");
        }

        public static void ValidateFirestoreManager(GoogleFirestoreManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            if (!GoogleResourceNameValidators.IsValidFirestoreDatabaseId(o.DatabaseId))
                report.Error(path + ":DatabaseId", "DatabaseId must be '(default)' or a valid FirestoreManagerOptions database ID and must not be UUID-like.");
            GoogleValidationHelpers.ValidateEnum(o.EmulatorMode, path + ":EmulatorMode", report);
            GoogleValidationHelpers.ValidateRange(o.FirestoreClientOptions.BulkWriterMaxConcurrentOperations, 1, 100000, path + ":FirestoreClientOptions:BulkWriterMaxConcurrentOperations", report);
            if (o.EmulatorMode == GoogleEmulatorMode.DevelopmentOnly && context.Environment == GoogleDeploymentEnvironment.Production)
                report.Error(path + ":EmulatorMode", "DevelopmentOnly emulator mode is not permitted in Production.", true);
        }

        public static void ValidateDatastoreManager(GoogleDatastoreManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            if (!string.IsNullOrWhiteSpace(o.DatabaseId) && !GoogleResourceNameValidators.IsValidDatastoreDatabaseId(o.DatabaseId))
                report.Error(path + ":DatabaseId", "DatabaseId contains invalid characters.");
            GoogleValidationHelpers.ValidateRequiredLength(o.Namespace, 1, 100, path + ":Namespace", report);
            GoogleValidationHelpers.ValidateEnum(o.EmulatorMode, path + ":DatastoreManagerOptions:EmulatorMode", report);
            if (o.EmulatorMode == GoogleEmulatorMode.DevelopmentOnly && context.Environment == GoogleDeploymentEnvironment.Production)
                report.Error(path + ":DatastoreManagerOptions:EmulatorMode", "DevelopmentOnly emulator mode is not permitted in Production.", true);
        }

        public static void ValidateCloudTasksManager(GoogleCloudTasksManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRange(o.MaxDispatchesPerSecond, 0.000001, 1000000, path + ":MaxDispatchesPerSecond", report);
            GoogleValidationHelpers.ValidateRange(o.MaxConcurrentDispatches, 1, 1000000, path + ":MaxConcurrentDispatches", report);
            if (o.MaxAttempts != -1 && o.MaxAttempts is < 1 or > 100)
                report.Error(path + ":MaxAttempts", "MaxAttempts must be -1 (unlimited) or between 1 and 100.");
            GoogleValidationHelpers.ValidatePositive(o.MinBackoff, path + ":MinBackoff", report);
            GoogleValidationHelpers.ValidatePositive(o.MaxBackoff, path + ":MaxDelay", report);
            if (o.MaxBackoff < o.MinBackoff)
                report.Error(path + ":MaxDelay", "MaxDelay must be >= MinBackoff.");
            GoogleValidationHelpers.ValidatePositive(o.MaxRetryDuration, path + ":MaxRetryDuration", report);
            GoogleValidationHelpers.ValidateRange(o.MaxDoublings, 0, 16, path + ":MaxDoublings", report);
        }

        public static void ValidatePubSubManager(GooglePubSubManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.DefaultTopicId, 1, 255, path + ":DefaultTopicId", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.DefaultSubscriptionId, 1, 255, path + ":DefaultSubscriptionId", report);
            if (o.RequiredTopics.Any(string.IsNullOrWhiteSpace))
                report.Error(path + ":RequiredTopics", "Required topic IDs cannot be empty.");
            if (o.RequiredSubscriptions.Any(string.IsNullOrWhiteSpace))
                report.Error(path + ":RequiredSubscriptions", "Required subscription IDs cannot be empty.");

            ValidatePubSubPublisher(o.PubSubPublisherOptions, path + ":PubSubPublisherOptions", report);
            ValidatePubSubSubscription(o.PubSubSubscriptionOptions, path + ":PubSubSubscriptionOptions", report);
        }

        public static void ValidatePubSubPublisher(GooglePubSubPublisherOptions o, string path, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRange(o.MaxOutstandingMessages, 1, 10000000, path + ":MaxOutstandingMessages", report);
            GoogleValidationHelpers.ValidateRange(o.MaxOutstandingBytes, 1, long.MaxValue, path + ":MaxOutstandingBytes", report);
        }

        public static void ValidatePubSubSubscription(GooglePubSubSubscriptionOptions o, string path, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.DeliveryType, path + ":DeliveryType", report);
            GoogleValidationHelpers.ValidateRange(o.AckDeadline.TotalSeconds, 10D, 600D, path + ":AckDeadline", report);
            if (o.EnableMessageRetention)
            {
                GoogleValidationHelpers.ValidateRange(o.MessageRetentionDuration.TotalMinutes, 10D, 31 * 24 * 60, path + ":MessageRetentionDuration", report);
            }
            if (o.MinRetryDelay is not null)
                GoogleValidationHelpers.ValidateRange(o.MinRetryDelay.Value.TotalSeconds, 0D, 600D, path + ":MinRetryDelay", report);
            if (o.MaxRetryDelay is not null)
                GoogleValidationHelpers.ValidateRange(o.MaxRetryDelay.Value.TotalSeconds, 0D, 600D, path + ":MaxRetryDelay", report);
            if (o.MinRetryDelay is not null && o.MaxRetryDelay is not null && o.MaxRetryDelay < o.MinRetryDelay)
                report.Error(path + ":MaxRetryDelay", "MaxRetryDelay must be >= MinRetryDelay.");

            if (o.EnableExactlyOnceDelivery && o.DeliveryType != GooglePubSubDeliveryType.Pull)
                report.Error(path + ":EnableExactlyOnceDelivery", "Exactly-once delivery is supported only for pull subscriptions.");
            if (o.EnableDeadLetterPolicy)
            {
                GoogleValidationHelpers.ValidateRequiredLength(o.DeadLetterTopic, 1, 255, path + ":DeadLetterTopic", report);
                GoogleValidationHelpers.ValidateRange(o.MaxDeliveryAttempts, 5, 100, path + ":MaxDeliveryAttempts", report);
            }
            GoogleValidationHelpers.ValidateRange(o.MaxOutstandingMessages, 1, 10000000, path + ":MaxOutstandingMessages", report);
            GoogleValidationHelpers.ValidateRange(o.MaxOutstandingBytes, 1, long.MaxValue, path + ":MaxOutstandingBytes", report);
        }

        public static void ValidateIamCredentialsManager(GoogleIamCredentialsManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateServiceAccountEmail(o.DefaultServiceAccount, path + ":DefaultServiceAccount", report, required: false);
            GoogleValidationHelpers.ValidateScopes(o.DefaultScopes, path + ":DefaultScopes", report);
            ValidateLifetime(o.DefaultAccessTokenLifetime, path + ":DefaultAccessTokenLifetime", o.AllowExtendedAccessTokenLifetime, report);
            if (o.EnableIdTokenGeneration)
                GoogleValidationHelpers.ValidateRequiredLength(o.DefaultIdTokenAudience, 1, 2048, path + ":DefaultIdTokenAudience", report);
            if (o.AllowExtendedAccessTokenLifetime && o.DefaultAccessTokenLifetime <= TimeSpan.FromHours(1))
                report.Warning(path + ":AllowExtendedAccessTokenLifetime", "Extended-lifetime policy is enabled but the configured lifetime is not above one hour.");
        }

        public static void ValidateSecurityCommandCenterManager(GoogleSecurityCommandCenterManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateDigits(o.OrganizationId, path + ":OrganizationId", report, required: false);
            GoogleValidationHelpers.ValidateDigits(o.FolderId, path + ":FolderId", report, required: false);
            if (o.SccContinuousExportOptions.Enabled)
                GoogleValidationHelpers.ValidateRequiredLength(o.SccContinuousExportOptions.PubSubTopic, 1, 1024, path + ":SccContinuousExportOptions:PubSubTopic", report);
        }

        public static void ValidateMonitoringManager(
            GoogleMonitoringManagerOptions o,
            string path,
            GoogleValidationContext context,
            GoogleValidationCollector report)
        {
            ValidateNotificationChannels(o.NotificationChannelOptions, path + ":NotificationChannelOptions", report);
            ValidateUptimeCheck(o.UptimeCheckOptions, path + ":UptimeCheckOptions", report);
            ValidateAlertPolicy(o.AlertPolicyOptions, path + ":AlertPolicyOptions", report);
            ValidateSlo(o.SloOptions, path + ":SloOptions", report);
        }

        public static void ValidateNotificationChannels(
            GoogleNotificationChannelOptions o,
            string path,
            GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(o.DefaultChannelId))
                return;

            GoogleValidationHelpers.ValidateRequiredLength(o.DefaultChannelId, 1, 255, path + ":DefaultChannelId", report);
            ValidateNotificationChannelReference(o.DefaultChannelId, path + ":DefaultChannelId", report, false);

        }

        public static void ValidateUptimeCheck(
            GoogleUptimeCheckOptions o,
            string path,
            GoogleValidationCollector report)
        {
            if (!o.Enabled)
                return;

            GoogleValidationHelpers.ValidateRequiredLength(o.DisplayName, 1, 512, path + ":DisplayName", report);

            if (!IsOneOfSeconds(o.Period, 60, 300, 600, 900))
                report.Error(path + ":Period", "Period must be exactly 60s, 300s, 600s, or 900s.");

            if (o.Timeout < TimeSpan.FromSeconds(1) || o.Timeout > TimeSpan.FromSeconds(60))
                report.Error(path + ":Timeout", "Timeout must be between 1s and 60s.");

            ValidateUptimeTarget(o.UptimeTargetOptions, path + ":UptimeTargetOptions", report);
            ValidateUptimeRequest(
                o.UptimeHttpCheckOptions,
                o.UptimeTcpCheckOptions,
                path,
                o.UptimeTargetOptions.Type,
                o.UptimeTargetOptions.UptimeMonitoredResourceOptions?.Type,
                report);
            ValidateUptimeRegions(o.SelectedRegions, path + ":SelectedRegions", report);
            ValidateMonitoringUserLabels(o.UserLabels, path + ":UserLabels", report);

            if (o.SelectedRegions.Count > 0 && MinimumDistinctUptimeLocations(o.SelectedRegions) < 3)
                report.Warning(
                    path + ":SelectedRegions",
                    "The selected regions may cover fewer than the minimum three checker locations required by Cloud Monitoring. Omit the list to use all available regions or select enough coverage.");
        }

        public static void ValidateUptimeTarget(
            GoogleUptimeTargetOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Type, path + ":Type", report);

            int configured = 0;
            if (o.UptimeMonitoredResourceOptions is not null) configured++;
            if (o.UptimeResourceGroupOptions is not null) configured++;
            if (o.UptimeSyntheticMonitorOptions is not null) configured++;

            if (configured != 1)
            {
                report.Error(path, "Exactly one uptime target must be configured: MonitoredResourceOptions, ResourceGroupOptions, or SyntheticMonitorOptions.");
                return;
            }

            switch (o.Type)
            {
                case GoogleUptimeTargetType.MonitoredResource:
                    if (o.UptimeMonitoredResourceOptions is null)
                        report.Error(path + ":UptimeMonitoredResourceOptions", "MonitoredResourceOptions is required when Type is MonitoredResource.");
                    else
                        ValidateUptimeMonitoredResource(o.UptimeMonitoredResourceOptions, path + ":UptimeMonitoredResourceOptions", report);
                    if (o.UptimeResourceGroupOptions is not null || o.UptimeSyntheticMonitorOptions is not null)
                        report.Error(path, "Only MonitoredResourceOptions may be configured when Type is MonitoredResource.");
                    break;

                case GoogleUptimeTargetType.ResourceGroup:
                    if (o.UptimeResourceGroupOptions is null)
                        report.Error(path + ":UptimeResourceGroupOptions", "ResourceGroupOptions is required when Type is ResourceGroup.");
                    else
                        ValidateUptimeResourceGroup(o.UptimeResourceGroupOptions, path + ":UptimeResourceGroupOptions", report);
                    if (o.UptimeMonitoredResourceOptions is not null || o.UptimeSyntheticMonitorOptions is not null)
                        report.Error(path, "Only ResourceGroupOptions may be configured when Type is ResourceGroup.");
                    break;

                case GoogleUptimeTargetType.SyntheticMonitor:
                    if (o.UptimeSyntheticMonitorOptions is null)
                        report.Error(path + ":UptimeSyntheticMonitorOptions", "SyntheticMonitorOptions is required when Type is SyntheticMonitor.");
                    else
                        ValidateUptimeSyntheticMonitor(o.UptimeSyntheticMonitorOptions, path + ":UptimeSyntheticMonitorOptions", report);
                    if (o.UptimeMonitoredResourceOptions is not null || o.UptimeResourceGroupOptions is not null)
                        report.Error(path, "Only SyntheticMonitorOptions may be configured when Type is SyntheticMonitor.");
                    break;

                default:
                    report.Error(path + ":Type", "Unsupported uptime target type.");
                    break;
            }
        }

        public static void ValidateUptimeMonitoredResource(
            GoogleUptimeMonitoredResourceOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Type, path + ":Type", report);
            ValidateMonitoringResourceLabels(o.Type, o.Labels, path + ":Labels", report);

            if (o.Type == GoogleUptimeMonitoredResourceType.UptimeUrl &&
                !o.Labels.ContainsKey("host"))
                report.Error(path + ":Labels", "The uptime_url monitored resource requires a host label.");
        }

        public static void ValidateUptimeResourceGroup(
            GoogleUptimeResourceGroupOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.GroupId, 1, 255, path + ":GroupId", report);
            GoogleValidationHelpers.ValidateEnum(o.ResourceType, path + ":ResourceType", report);

            if (!string.IsNullOrWhiteSpace(o.GroupId) &&
                (o.GroupId.Contains("/groups/", StringComparison.OrdinalIgnoreCase) ||
                 o.GroupId.Contains("projects/", StringComparison.OrdinalIgnoreCase)))
                report.Error(path + ":GroupId", "GroupId must be the group identifier, not a full resource name.");

            if (o.ResourceType is GoogleUptimeGroupResourceType.Unspecified)
                report.Error(path + ":ResourceType", "ResourceType must be specified.");
        }

        public static void ValidateUptimeSyntheticMonitor(
            GoogleUptimeSyntheticMonitorOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.CloudFunctionV2Name, 1, 1024, path + ":CloudFunctionV2Name", report);

            if (!string.IsNullOrWhiteSpace(o.CloudFunctionV2Name) &&
                !o.CloudFunctionV2Name.StartsWith("projects/", StringComparison.Ordinal) &&
                !o.CloudFunctionV2Name.StartsWith("projects\\", StringComparison.Ordinal))
                report.Error(path + ":CloudFunctionV2Name", "CloudFunctionV2Name must be a fully-qualified Cloud Functions v2 resource name.");
        }

        public static void ValidateUptimeRequest(
            GoogleUptimeHttpCheckOptions? http,
            GoogleUptimeTcpCheckOptions? tcp,
            string path,
            GoogleUptimeTargetType targetType,
            GoogleUptimeMonitoredResourceType? monitoredResourceType,
            GoogleValidationCollector report)
        {
            int configured = (http is not null ? 1 : 0) + (tcp is not null ? 1 : 0);
            if (configured != 1)
            {
                report.Error(path, "Exactly one request must be configured: UptimeHttpCheckOptions or UptimeTcpCheckOptions.");
                return;
            }

            if (http is not null)
                ValidateUptimeHttp(http, path + ":UptimeHttpCheckOptions", targetType, monitoredResourceType, report);

            if (tcp is not null)
                ValidateUptimeTcp(tcp, path + ":UptimeTcpCheckOptions", report);
        }

        public static void ValidateUptimeHttp(
            GoogleUptimeHttpCheckOptions o,
            string path,
            GoogleUptimeTargetType targetType,
            GoogleUptimeMonitoredResourceType? monitoredResourceType,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.RequestMethod, path + ":RequestMethod", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.Path, 1, 4096, path + ":Path", report);

            if (!string.IsNullOrWhiteSpace(o.Path) &&
                (o.Path.Contains("://", StringComparison.Ordinal) ||
                 o.Path.Contains('?', StringComparison.Ordinal) ||
                 o.Path.Contains('#', StringComparison.Ordinal)))
                report.Error(path + ":Path", "Path must contain an HTTP path only, without scheme, query string, or fragment.");

            if (o.Port is < 1 or > 65535)
                report.Error(path + ":Port", "Port must be between 1 and 65535 when specified.");

            if ((o.BasicAuthenticationOptions is not null) &&
                o.UptimeServiceAgentAuthenticationOptions is not null)
                report.Error(path, "BasicAuthenticationOptions and UptimeServiceAgentAuthenticationOptions are mutually exclusive.");

            if (o.BasicAuthenticationOptions is not null)
            {
                GoogleValidationHelpers.ValidateRequiredLength(o.BasicAuthenticationOptions.Username, 1, 256, path + ":BasicAuthenticationOptions:Username", report);
                GoogleValidationHelpers.ValidateRequiredLength(o.BasicAuthenticationOptions.Password, 1, 1024, path + ":BasicAuthenticationOptions:Password", report);
            }

            ValidateUptimeHeaders(o.Headers, o.MaskHeaders, path + ":Headers", report);

            GoogleUptimeHttpRequestMethod effectiveMethod =
                o.RequestMethod == GoogleUptimeHttpRequestMethod.Unspecified
                    ? GoogleUptimeHttpRequestMethod.Get
                    : o.RequestMethod;

            if (effectiveMethod == GoogleUptimeHttpRequestMethod.Get)
            {
                if (o.ContentType != GoogleUptimeContentType.Unspecified)
                    report.Error(path + ":ContentType", "GET requests must not specify ContentType.");

                if (o.Body is { Length: > 0 })
                    report.Error(path + ":Body", "GET requests must not specify a request body.");
            }
            else if (effectiveMethod == GoogleUptimeHttpRequestMethod.Post)
            {
                if (o.ContentType == GoogleUptimeContentType.Unspecified)
                    report.Error(path + ":ContentType", "POST requests require an explicit ContentType.");
            }

            GoogleValidationHelpers.ValidateEnum(o.ContentType, path + ":ContentType", report);

            switch (o.ContentType)
            {
                case GoogleUptimeContentType.UrlEncoded:
                    if (!string.IsNullOrWhiteSpace(o.CustomContentType))
                        report.Error(path + ":CustomContentType", "CustomContentType must be empty when ContentType is UrlEncoded.");
                    break;

                case GoogleUptimeContentType.UserProvided:
                    GoogleValidationHelpers.ValidateRequiredLength(o.CustomContentType, 1, 255, path + ":CustomContentType", report);
                    break;

                case GoogleUptimeContentType.Unspecified:
                    if (!string.IsNullOrWhiteSpace(o.CustomContentType))
                        report.Error(path + ":CustomContentType", "CustomContentType requires ContentType.UserProvided.");
                    break;
            }

            if (o.Headers.Keys.Any(static k => k.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)))
                report.Error(path + ":Headers", "Content-Type must not be supplied manually; use ContentType/CustomContentType.");

            if (o.Body is { Length: > 1024 * 1024 })
                report.Error(path + ":Body", "HTTP request body must not exceed 1 MiB.");

            if (o.ValidateSsl && !o.UseSsl)
                report.Warning(path + ":ValidateSsl", "ValidateSsl has no effect when UseSsl is false.");

            if (o.ValidateSsl &&
                (targetType != GoogleUptimeTargetType.MonitoredResource ||
                 monitoredResourceType != GoogleUptimeMonitoredResourceType.UptimeUrl))
                report.Warning(
                    path + ":ValidateSsl",
                    "ValidateSsl only applies to monitoredResource type uptime_url.");

            if (o.UptimePingOptions is not null)
                ValidateUptimePing(o.UptimePingOptions, path + ":UptimePingOptions", report);

            if (o.UptimeServiceAgentAuthenticationOptions is not null)
            {
                GoogleValidationHelpers.ValidateEnum(
                    o.UptimeServiceAgentAuthenticationOptions.Type,
                    path + ":UptimeServiceAgentAuthenticationOptions:Type",
                    report);
            }

            ValidateAcceptedStatusCodes(o.AcceptedResponseStatusCodes, path + ":AcceptedResponseStatusCodes", report);
        }

        public static void ValidateUptimeTcp(
            GoogleUptimeTcpCheckOptions o,
            string path,
            GoogleValidationCollector report)
        {
            if (o.Port is < 1 or > 65535)
                report.Error(path + ":Port", "Port must be between 1 and 65535.");

            if (o.UptimePingOptions is not null)
                ValidateUptimePing(o.UptimePingOptions, path + ":UptimePingOptions", report);
        }

        public static void ValidateUptimePing(
            GoogleUptimePingOptions o,
            string path,
            GoogleValidationCollector report)
        {
            if (o.PingsCount < 1 || o.PingsCount > 3)
                report.Error(path + ":PingsCount", "PingsCount must be between 1 and 3.");
        }

        public static void ValidateAcceptedStatusCodes(
            IEnumerable<GoogleUptimeResponseStatusCodeOptions> values,
            string path,
            GoogleValidationCollector report)
        {
            foreach (GoogleUptimeResponseStatusCodeOptions value in values)
            {
                bool hasValue = value.StatusValue.HasValue;
                bool hasClass = value.StatusClass.HasValue;

                if (hasValue == hasClass)
                {
                    report.Error(path, "Each response-status entry must specify exactly one of StatusValue or StatusClass.");
                    continue;
                }

                if (hasValue && (value.StatusValue!.Value < 100 || value.StatusValue.Value > 599))
                    report.Error(path, "StatusValue must be between 100 and 599.");

                if (hasClass)
                    GoogleValidationHelpers.ValidateEnum(value.StatusClass, path + ":StatusClass", report);
            }
        }

        public static void ValidateUptimeHeaders(
            IDictionary<string, string> headers,
            bool maskHeaders,
            string path,
            GoogleValidationCollector report)
        {
            if (headers.Count > 100)
                report.Error(path, "Uptime HTTP checks support at most 100 headers.");

            foreach (KeyValuePair<string, string> header in headers)
            {
                if (!GoogleValidationHelpers.IsHttpHeaderName(header.Key))
                    report.Error(path, $"Invalid HTTP header name '{header.Key}'.", true);

                if (header.Value is null)
                    report.Error(path, $"Header '{header.Key}' has a null value.");

                if (GoogleSensitiveHeaderNames.CreateDefault().Contains(header.Key) && !maskHeaders)
                    report.Error(path, $"Sensitive header '{header.Key}' requires MaskHeaders=true.", true);
            }
        }

        public static void ValidateUptimeRegions(
            IEnumerable<GoogleUptimeCheckRegion> regions,
            string path,
            GoogleValidationCollector report)
        {
            foreach (GoogleUptimeCheckRegion region in regions)
                GoogleValidationHelpers.ValidateEnum(region, path, report);

            if (regions.Contains(GoogleUptimeCheckRegion.RegionUnspecified))
                report.Error(path, "RegionUnspecified must not be combined with explicit regions.");
        }

        public static void ValidateMonitoringResourceLabels(
            GoogleUptimeMonitoredResourceType type,
            IDictionary<string, string> labels,
            string path,
            GoogleValidationCollector report)
        {
            if (labels.Count == 0)
            {
                report.Error(path, "MonitoredResource labels are required.");
                return;
            }

            foreach (KeyValuePair<string, string> label in labels)
            {
                if (string.IsNullOrWhiteSpace(label.Key))
                    report.Error(path, "MonitoredResource label key cannot be empty.");

                if (label.Key.Length > 256)
                    report.Error(path, $"MonitoredResource label key '{label.Key}' exceeds 256 characters.");

                if (label.Value is null || label.Value.Length > 1024)
                    report.Error(path, $"MonitoredResource label '{label.Key}' has an invalid value.");
            }

            if (type == GoogleUptimeMonitoredResourceType.Unspecified)
                report.Error(path + ":Type", "MonitoredResource Type must be specified.");
        }

        public static void ValidateMonitoringUserLabels(
            IDictionary<string, string> labels,
            string path,
            GoogleValidationCollector report)
        {
            if (labels.Count > 64)
                report.Error(path, "Monitoring user labels support at most 64 entries.");

            Regex keyRegex = GoogleMonitoringLabelKeyRegex();
            foreach (KeyValuePair<string, string> label in labels)
            {
                if (!keyRegex.IsMatch(label.Key) || label.Key.Length > 63 || Encoding.UTF8.GetByteCount(label.Key) > 128)
                    report.Error(path, $"Invalid monitoring user-label key '{label.Key}'.");

                if (label.Value is null ||
                    label.Value.Length > 63 ||
                    Encoding.UTF8.GetByteCount(label.Value) > 128 ||
                    !GoogleMonitoringLabelValueRegex().IsMatch(label.Value))
                    report.Error(path, $"Invalid monitoring user-label value for key '{label.Key}'.");
            }
        }

        public static void ValidateNotificationChannelReference(
            string channelId,
            string path,
            GoogleValidationCollector report,
            bool requireFullResourceName)
        {
            if (string.IsNullOrWhiteSpace(channelId))
                return;

            if (channelId.Length > 255)
                report.Error(path, "Notification channel reference exceeds 255 characters.");

            if (channelId.StartsWith("projects/", StringComparison.Ordinal))
            {
                if (!Regex.IsMatch(
                        channelId,
                        @"^projects/[^/]+/notificationChannels/[^/]+$",
                        RegexOptions.CultureInvariant))
                    report.Error(path, "Invalid notification channel resource name.");
            }
            else
            {
                if (requireFullResourceName)
                {
                    report.Error(
                        path,
                        "AlertPolicy notification channels must use the full projects/{project}/notificationChannels/{id} resource name.",
                        true);
                }
                else if (!Regex.IsMatch(channelId, @"^[A-Za-z0-9._-]+$", RegexOptions.CultureInvariant))
                {
                    report.Error(path, "Notification channel ID contains unsupported characters.");
                }
            }
        }

        public static void ValidateAlertPolicy(
            GoogleAlertPolicyOptions o,
            string path,
            GoogleValidationCollector report)
        {
            if (!o.Enabled)
                return;

            GoogleValidationHelpers.ValidateRequiredLength(o.DisplayName, 1, 512, path + ":DisplayName", report);

            GoogleValidationHelpers.ValidateEnum(o.Severity, path + ":Severity", report);
            GoogleValidationHelpers.ValidateEnum(o.Combiner, path + ":Combiner", report);

            ValidateMonitoringUserLabels(o.UserLabels, path + ":UserLabels", report);

            ValidateNotificationChannelIds(
                o.NotificationChannelIds,
                path + ":NotificationChannelIds",
                report);

            if (o.Conditions.Count < 1 || o.Conditions.Count > 6)
                report.Error(path + ":Conditions", "An alert policy must contain between 1 and 6 conditions.");

            ValidateAlertConditions(o.Conditions, path + ":Conditions", report);

            if (o.Conditions.Count > 1 && o.Combiner == GoogleAlertConditionCombiner.Unspecified)
                report.Error(path + ":Combiner", "Combiner must be explicitly configured when more than one condition is present.");

            if (o.AlertDocumentationOptions is not null)
                ValidateAlertDocumentation(o.AlertDocumentationOptions, path + ":AlertDocumentationOptions", report);

            if (o.AlertStrategyOptions is not null)
                ValidateAlertStrategy(
                    o.AlertStrategyOptions,
                    o.Conditions,
                    o.NotificationChannelIds,
                    path + ":AlertStrategyOptions",
                    report);

            // Current Monitoring API rules for MQL/PromQL/LogMatch are single-condition policies.
            GoogleAlertConditionType[] types = o.Conditions
                .Select(c => c.Type)
                .ToArray();

            if (types.Contains(GoogleAlertConditionType.MonitoringQueryLanguage) && o.Conditions.Count != 1)
                report.Error(path + ":Conditions", "MQL alert policies must contain exactly one condition.");

            if (types.Contains(GoogleAlertConditionType.PrometheusQueryLanguage) && o.Conditions.Count != 1)
                report.Error(path + ":Conditions", "PromQL alert policies must contain exactly one condition.");

            if (types.Contains(GoogleAlertConditionType.LogMatch) && o.Conditions.Count != 1)
                report.Error(path + ":Conditions", "Log-match alert policies must contain exactly one condition.");
        }

        public static void ValidateNotificationChannelIds(
            IEnumerable<string> ids,
            string path,
            GoogleValidationCollector report)
        {
            HashSet<string> seen = new(StringComparer.Ordinal);
            int index = 0;
            foreach (string id in ids)
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    report.Error($"{path}[{index}]", "Notification channel reference cannot be empty.");
                }
                else
                {
                    ValidateNotificationChannelReference(id, $"{path}[{index}]", report, requireFullResourceName: true);
                    if (!seen.Add(id))
                        report.Error($"{path}[{index}]", "Duplicate notification channel reference.");
                }
                index++;
            }
        }

        public static void ValidateAlertConditions(
            IEnumerable<GoogleAlertConditionOptions> conditions,
            string path,
            GoogleValidationCollector report)
        {
            int index = 0;
            foreach (GoogleAlertConditionOptions condition in conditions)
            {
                ValidateAlertCondition(condition, $"{path}[{index}]", report);
                index++;
            }
        }

        public static void ValidateAlertCondition(
            GoogleAlertConditionOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Type, path + ":Type", report);

            int configured = CountNonNull(
                o.MetricThresholdConditionOptions,
                o.MetricAbsenceConditionOptions,
                o.LogMatchConditionOptions,
                o.MonitoringQueryLanguageConditionOptions,
                o.PrometheusQueryLanguageConditionOptions,
                o.SqlConditionOptions);

            if (configured != 1)
            {
                report.Error(path, "Exactly one condition payload must be configured.");
                return;
            }

            switch (o.Type)
            {
                case GoogleAlertConditionType.MetricThreshold:
                    if (o.MetricThresholdConditionOptions is null)
                        report.Error(path + ":MetricThresholdConditionOptions", "MetricThresholdConditionOptions is required.");
                    else
                        ValidateMetricThreshold(o.MetricThresholdConditionOptions, path + ":MetricThresholdConditionOptions", report);
                    break;

                case GoogleAlertConditionType.MetricAbsence:
                    if (o.MetricAbsenceConditionOptions is null)
                        report.Error(path + ":MetricAbsenceConditionOptions", "MetricAbsenceConditionOptions is required.");
                    else
                        ValidateMetricAbsence(o.MetricAbsenceConditionOptions, path + ":MetricAbsenceConditionOptions", report);
                    break;

                case GoogleAlertConditionType.LogMatch:
                    if (o.LogMatchConditionOptions is null)
                        report.Error(path + ":LogMatchConditionOptions", "LogMatchConditionOptions is required.");
                    else
                        ValidateLogMatch(o.LogMatchConditionOptions, path + ":LogMatchConditionOptions", report);
                    break;

                case GoogleAlertConditionType.MonitoringQueryLanguage:
                    if (o.MonitoringQueryLanguageConditionOptions is null)
                        report.Error(path + ":MonitoringQueryLanguageConditionOptions", "MonitoringQueryLanguageConditionOptions is required.");
                    else
                        ValidateMql(o.MonitoringQueryLanguageConditionOptions, path + ":MonitoringQueryLanguageConditionOptions", report);
                    break;

                case GoogleAlertConditionType.PrometheusQueryLanguage:
                    if (o.PrometheusQueryLanguageConditionOptions is null)
                        report.Error(path + ":PrometheusQueryLanguageConditionOptions", "PrometheusQueryLanguageConditionOptions is required.");
                    else
                        ValidatePql(o.PrometheusQueryLanguageConditionOptions, path + ":PrometheusQueryLanguageConditionOptions", report);
                    break;

                case GoogleAlertConditionType.Sql:
                    if (o.SqlConditionOptions is null)
                        report.Error(path + ":SqlConditionOptions", "SqlConditionOptions is required.");
                    else
                        ValidateSqlCondition(o.SqlConditionOptions, path + ":SqlConditionOptions", report);
                    break;

                default:
                    report.Error(path + ":Type", "Unsupported alert condition type.");
                    break;
            }

            GoogleValidationHelpers.ValidateRequiredLength(o.DisplayName, 1, 1024, path + ":DisplayName", report);
        }

        public static void ValidateMetricThreshold(
            GoogleMetricThresholdConditionOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.Filter, 1, 2048, path + ":Filter", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.DenominatorFilter, 1, 2048, path + ":DenominatorFilter", report);

            if (o.Comparison is not GoogleComparisonType.GreaterThan and not GoogleComparisonType.LessThan)
                report.Error(path + ":Comparison", "Current Cloud Monitoring AlertPolicy supports only GreaterThan and LessThan comparisons for metric-threshold conditions.");

            if (double.IsNaN(o.ThresholdValue) || double.IsInfinity(o.ThresholdValue))
                report.Error(path + ":Threshold", "Threshold must be finite.");

            ValidateConditionDuration(o.Duration, path + ":Duration", report, minimum: TimeSpan.Zero, minuteGranularity: true);

            GoogleValidationHelpers.ValidateEnum(o.EvaluationMissingData, path + ":EvaluationMissingData", report);
            if (o.EvaluationMissingData != GoogleEvaluationMissingData.Unspecified &&
                o.Duration < TimeSpan.FromMinutes(1))
            {
                report.Error(
                    path + ":Duration",
                    "EvaluationMissingData requires a duration of at least 60 seconds.");
            }


            ValidateAggregationList(
                o.Aggregations,
                path + ":Aggregations",
                report,
                requireAlignmentForReducer: true);

            ValidateAggregationList(
                o.DenominatorAggregations,
                path + ":DenominatorAggregations",
                report,
                requireAlignmentForReducer: true);

            ValidateTrigger(o.TriggerOptions, path + ":TriggerOptions", report);
            if (o.ForecastOptions is not null)
                ValidateForecast(o.ForecastOptions, path + ":ForecastOptions", report);

            if (!string.IsNullOrWhiteSpace(o.DenominatorFilter))
                ValidateRatioAggregationPeriods(
                    o.Aggregations,
                    o.DenominatorAggregations,
                    path,
                    report);
        }

        public static void ValidateForecast(
            GoogleForecastOptions o,
            string path,
            GoogleValidationCollector report)
        {
            if (o.ForecastHorizon < TimeSpan.FromHours(1) || o.ForecastHorizon > TimeSpan.FromHours(60))
                report.Error(path + ":ForecastHorizon", "ForecastHorizon must be between 1 hour and 60 hours.");
        }

        public static void ValidateMetricAbsence(
            GoogleMetricAbsenceConditionOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.Filter, 1, 2048, path + ":Filter", report);

            if (o.Duration < TimeSpan.FromMinutes(2))
                report.Error(path + ":Duration", "Metric absence duration must be at least 120 seconds.");
            ValidateConditionDuration(o.Duration, path + ":Duration", report, minimum: TimeSpan.FromMinutes(2), minuteGranularity: true);

            ValidateAggregationList(
                o.Aggregations,
                path + ":Aggregations",
                report,
                requireAlignmentForReducer: true);
        }

        public static void ValidateLogMatch(
            GoogleLogMatchConditionOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateNonEmpty(o.Filter, path + ":Filter", report);
            if (o.LabelExtractors.Any(kvp => string.IsNullOrWhiteSpace(kvp.Key)))
                report.Error(path + ":LabelExtractors", "Label extractor keys cannot be empty.");
        }

        public static void ValidateMql(
            GoogleMonitoringQueryLanguageConditionOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateNonEmpty(o.Query, path + ":Query", report);
            ValidateConditionDuration(o.Duration, path + ":Duration", report, TimeSpan.Zero, minuteGranularity: true);
            ValidateTrigger(o.TriggerOptions, path + ":TriggerOptions", report);
            GoogleValidationHelpers.ValidateEnum(o.EvaluationMissingData, path + ":EvaluationMissingData", report);
            if (o.EvaluationMissingData != GoogleEvaluationMissingData.Unspecified &&
                o.Duration is not null &&
                o.Duration < TimeSpan.FromMinutes(1))
                report.Error(path + ":Duration", "EvaluationMissingData requires a duration of at least 60 seconds.");
        }

        public static void ValidatePql(
            GooglePrometheusQueryLanguageConditionOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateNonEmpty(o.Query, path + ":Query", report);
            ValidateConditionDuration(o.Duration, path + ":Duration", report, TimeSpan.Zero, minuteGranularity: true);

            if (o.EvaluationInterval is not null)
            {
                if (o.EvaluationInterval <= TimeSpan.Zero)
                    report.Error(path + ":EvaluationInterval", "EvaluationInterval must be positive.");
                else if (o.EvaluationInterval.Value.TotalSeconds % 30 != 0)
                    report.Error(path + ":EvaluationInterval", "EvaluationInterval must be a multiple of 30 seconds.");
            }

            GoogleValidationHelpers.ValidateRequiredLength(o.RuleGroup, 1, 2048, path + ":RuleGroup", report);
            GoogleValidationHelpers.ValidateRequiredLength(o.AlertRule, 1, 2048, path + ":AlertRule", report);

            if (!string.IsNullOrWhiteSpace(o.AlertRule) &&
                !PrometheusLabelNameRegex().IsMatch(o.AlertRule))
                report.Error(path + ":AlertRule", "AlertRule must be a valid Prometheus label name.");

            foreach (KeyValuePair<string, string> label in o.Labels)
            {
                if (!PrometheusLabelNameRegex().IsMatch(label.Key))
                    report.Error(path + ":Labels", $"Invalid Prometheus label name '{label.Key}'.");
                if (label.Value is null || label.Value.Length > 2048)
                    report.Error(path + ":Labels", $"Prometheus label '{label.Key}' has an invalid value.");
            }
        }

        public static void ValidateAggregation(
            GoogleAggregationOptions? o,
            string path,
            GoogleValidationCollector report,
            bool requireAlignmentForReducer)
        {
            if (o is null)
                return;

            GoogleValidationHelpers.ValidateEnum(o.PerSeriesAligner, path + ":PerSeriesAligner", report);
            GoogleValidationHelpers.ValidateEnum(o.CrossSeriesReducer, path + ":CrossSeriesReducer", report);
            ValidateAlignmentPeriod(o.AlignmentPeriod, path + ":AlignmentPeriod", report);

            bool alignerSpecified =
                o.PerSeriesAligner != GoogleMetricAligner.Unspecified &&
                o.PerSeriesAligner != GoogleMetricAligner.None;

            bool reducerSpecified =
                o.CrossSeriesReducer != GoogleMetricReducer.Unspecified &&
                o.CrossSeriesReducer != GoogleMetricReducer.None;

            if (alignerSpecified && o.AlignmentPeriod is null)
                report.Error(path + ":AlignmentPeriod", "AlignmentPeriod is required when an explicit PerSeriesAligner is configured.");

            if (requireAlignmentForReducer && reducerSpecified &&
                (!alignerSpecified || o.AlignmentPeriod is null))
                report.Error(path, "CrossSeriesReducer requires a concrete PerSeriesAligner and AlignmentPeriod.");

            if (o.GroupByFields.Count > 0 && !reducerSpecified)
                report.Warning(path + ":GroupByFields", "GroupByFields are only meaningful with a CrossSeriesReducer.");
        }

        public static void ValidateAggregationList(
            IEnumerable<GoogleAggregationOptions> values,
            string path,
            GoogleValidationCollector report,
            bool requireAlignmentForReducer)
        {
            int index = 0;
            foreach (GoogleAggregationOptions aggregation in values)
            {
                ValidateAggregation(
                    aggregation,
                    $"{path}[{index}]",
                    report,
                    requireAlignmentForReducer);

                index++;
            }
        }

        private static void ValidateRatioAggregationPeriods(
            IEnumerable<GoogleAggregationOptions> numerator,
            IEnumerable<GoogleAggregationOptions> denominator,
            string path,
            GoogleValidationCollector report)
        {
            HashSet<TimeSpan> explicitPeriods = numerator
                .Concat(denominator)
                .Where(static aggregation => aggregation.AlignmentPeriod is not null)
                .Select(static aggregation => aggregation.AlignmentPeriod!.Value)
                .ToHashSet();

            if (explicitPeriods.Count > 1)
                report.Error(
                    path + ":Aggregations",
                    "Ratio conditions require a common AlignmentPeriod across numerator and denominator aggregations.");
        }

        public static void ValidateAlignmentPeriod(
            TimeSpan? value,
            string path,
            GoogleValidationCollector report)
        {
            if (value is null)
                return;

            if (value < TimeSpan.FromMinutes(1) || value > TimeSpan.FromHours(25))
                report.Error(path, "AlignmentPeriod must be between 1 minute and 25 hours.");

            if (value.Value.TotalSeconds % 60 != 0)
                report.Error(path, "AlignmentPeriod must be an exact multiple of one minute.");
        }

        public static void ValidateTrigger(
            GoogleTriggerOptions? o,
            string path,
            GoogleValidationCollector report)
        {
            if (o is null)
                return;

            bool hasCount = o.Count.HasValue;
            bool hasPercent = o.Percent.HasValue;

            if (hasCount == hasPercent)
            {
                report.Error(path, "Trigger must specify exactly one of Count or Percent.");
                return;
            }

            if (hasCount && o.Count!.Value <= 0)
                report.Error(path + ":Count", "Count must be positive.");

            if (hasPercent && (double.IsNaN(o.Percent!.Value) ||
                               double.IsInfinity(o.Percent.Value) ||
                               o.Percent.Value <= 0 ||
                               o.Percent.Value > 100))
                report.Error(path + ":Percent", "Percent must be finite and in (0,100].");
        }

        public static void ValidateSqlCondition(
            GoogleSqlConditionOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateNonEmpty(o.Query, path + ":Query", report);
            ValidateSqlSchedule(o.SqlScheduleOptions, path + ":SqlScheduleOptions", report);
            ValidateSqlTest(o.SqlTestOptions, path + ":SqlTestOptions", report);
        }

        public static void ValidateSqlSchedule(
            GoogleSqlScheduleOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Type, path + ":Type", report);

            int configured = CountNonNull(
                o.SqlMinutesScheduleOptions,
                o.SqlHourlyScheduleOptions,
                o.SqlDailyScheduleOptions);

            if (configured != 1)
            {
                report.Error(path, "Exactly one SQL schedule payload must be configured.");
                return;
            }

            switch (o.Type)
            {
                case GoogleSqlScheduleType.Minutes:
                    if (o.SqlMinutesScheduleOptions is null)
                        report.Error(path + ":SqlMinutesScheduleOptions", "Minutes schedule payload is required.");
                    else if (o.SqlMinutesScheduleOptions.Periodicity is < 5 or > 1440)
                        report.Error(path + ":SqlMinutesScheduleOptions:Periodicity", "Minutes periodicity must be between 5 and 1440.");
                    break;

                case GoogleSqlScheduleType.Hourly:
                    if (o.SqlHourlyScheduleOptions is null)
                        report.Error(path + ":SqlHourlyScheduleOptions", "Hourly schedule payload is required.");
                    else
                    {
                        if (o.SqlHourlyScheduleOptions.Periodicity is < 1 or > 48)
                            report.Error(path + ":SqlHourlyScheduleOptions:Periodicity", "Hourly periodicity must be between 1 and 48.");
                        if (o.SqlHourlyScheduleOptions.MinuteOffset is < 0 or > 59)
                            report.Error(path + ":SqlHourlyScheduleOptions:MinuteOffset", "MinuteOffset must be between 0 and 59.");
                    }
                    break;

                case GoogleSqlScheduleType.Daily:
                    if (o.SqlDailyScheduleOptions is null)
                        report.Error(path + ":SqlDailyScheduleOptions", "Daily schedule payload is required.");
                    else
                    {
                        if (o.SqlDailyScheduleOptions.Periodicity is < 1 or > 31)
                            report.Error(path + ":SqlDailyScheduleOptions:Periodicity", "Daily periodicity must be between 1 and 31.");

                        if (o.SqlDailyScheduleOptions.ExecutionTimeOfDayOptions is not null)
                            ValidateTimeOfDay(
                                o.SqlDailyScheduleOptions.ExecutionTimeOfDayOptions,
                                path + ":SqlDailyScheduleOptions:ExecutionTimeOfDayOptions",
                                report);
                    }
                    break;

                default:
                    report.Error(path + ":Type", "Unsupported SQL schedule type.");
                    break;
            }
        }

        public static void ValidateTimeOfDay(
            GoogleTimeOfDayOptions o,
            string path,
            GoogleValidationCollector report)
        {
            if (o.Hours is < 0 or > 23)
                report.Error(path + ":Hours", "Hours must be between 0 and 23.");
            if (o.Minutes is < 0 or > 59)
                report.Error(path + ":Minutes", "Minutes must be between 0 and 59.");
            if (o.Seconds is < 0 or > 59)
                report.Error(path + ":Seconds", "Seconds must be between 0 and 59.");
            if (o.Nanos is < 0 or > 999_999_999)
                report.Error(path + ":Nanos", "Nanos must be between 0 and 999999999.");
        }

        public static void ValidateSqlTest(
            GoogleSqlTestOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateEnum(o.Type, path + ":Type", report);

            int configured = CountNonNull(
                o.SqlRowCountTestOptions,
                o.SqlBooleanTestOptions);

            if (configured != 1)
            {
                report.Error(path, "Exactly one SQL test payload must be configured.");
                return;
            }

            switch (o.Type)
            {
                case GoogleSqlTestType.RowCount:
                    if (o.SqlRowCountTestOptions is null)
                        report.Error(path + ":SqlRowCountTestOptions", "RowCount test payload is required.");
                    else
                    {
                        GoogleValidationHelpers.ValidateEnum(
                            o.SqlRowCountTestOptions.Comparison,
                            path + ":SqlRowCountTestOptions:Comparison",
                            report);
                        if (o.SqlRowCountTestOptions.Threshold < 0)
                            report.Error(path + ":SqlRowCountTestOptions:Threshold", "Row-count threshold cannot be negative.");
                    }
                    break;

                case GoogleSqlTestType.Boolean:
                    if (o.SqlBooleanTestOptions is null)
                        report.Error(path + ":SqlBooleanTestOptions", "Boolean test payload is required.");
                    else
                        GoogleValidationHelpers.ValidateRequiredLength(
                            o.SqlBooleanTestOptions.Column,
                            1,
                            256,
                            path + ":SqlBooleanTestOptions:Column",
                            report);
                    break;

                default:
                    report.Error(path + ":Type", "Unsupported SQL test type.");
                    break;
            }
        }

        public static void ValidateAlertDocumentation(
            GoogleAlertDocumentationOptions o,
            string path,
            GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRequiredLength(o.Content, 1, 8192, path + ":Content", report);

            if (!string.Equals(o.MimeType, "text/markdown", StringComparison.OrdinalIgnoreCase))
                report.Error(path + ":MimeType", "AlertPolicy documentation MIME type must be text/markdown.");

            if (!string.IsNullOrWhiteSpace(o.Content) && Encoding.UTF8.GetByteCount(o.Content) > 10240)
                report.Error(path + ":Content", "AlertPolicy documentation content must not exceed 10240 UTF-8 bytes.");

            if (!string.IsNullOrWhiteSpace(o.Subject) && Encoding.UTF8.GetByteCount(o.Subject) > 10240)
                report.Error(path + ":Subject", "AlertPolicy documentation subject must not exceed 10240 UTF-8 bytes.");

            if (o.Links.Count > 3)
                report.Error(path + ":Links", "AlertPolicy documentation supports at most 3 links.");

            for (int index = 0; index < o.Links.Count; index++)
            {
                GoogleAlertDocumentationLinkOptions link = o.Links[index];

                GoogleValidationHelpers.ValidateRequiredLength(
                    link.DisplayName,
                    1,
                    63,
                    $"{path}:Links[{index}]:DisplayName",
                    report);

                GoogleValidationHelpers.ValidateRequiredLength(
                    link.Url,
                    1,
                    2083,
                    $"{path}:Links[{index}]:Url",
                    report);

                if (!string.IsNullOrWhiteSpace(link.Url) &&
                    !TryValidateHttpsTemplateUri(link.Url))
                    report.Error(
                        $"{path}:Links[{index}]:Url",
                        "Documentation link must be a valid HTTPS URL.");
            }
        }

        public static void ValidateAlertStrategy(
            GoogleAlertStrategyOptions o,
            IReadOnlyList<GoogleAlertConditionOptions> conditions,
            IReadOnlyList<string> policyChannels,
            string path,
            GoogleValidationCollector report)
        {
            if (o.AutoClose is not null &&
                o.AutoClose <= TimeSpan.Zero)
                report.Error(path + ":AutoClose", "AutoClose must be positive when configured.");

            if (o.NotificationRateLimitPeriod is not null)
                GoogleValidationHelpers.ValidatePositive(
                    o.NotificationRateLimitPeriod,
                    path + ":NotificationRateLimitPeriod",
                    report,
                    allowNull: true);

            ValidateNotificationPrompts(
                o.NotificationPrompts,
                conditions,
                path + ":NotificationPrompts",
                report);

            HashSet<string> seenChannels = new(StringComparer.Ordinal);
            for (int index = 0; index < o.NotificationChannelStrategies.Count; index++)
            {
                GoogleAlertNotificationChannelStrategyOptions strategy = o.NotificationChannelStrategies[index];
                string strategyPath = $"{path}:NotificationChannelStrategies[{index}]";

                ValidateNotificationChannelIds(
                    strategy.NotificationChannelIds,
                    strategyPath + ":NotificationChannelIds",
                    report);

                foreach (string id in strategy.NotificationChannelIds)
                {
                    if (!seenChannels.Add(id))
                        report.Error(strategyPath + ":NotificationChannelIds", $"Duplicate notification channel strategy for '{id}'.");

                    if (policyChannels.Count > 0 && !policyChannels.Contains(id, StringComparer.Ordinal))
                        report.Error(
                            strategyPath + ":NotificationChannelIds",
                            $"Notification channel '{id}' used by a channel strategy is not present in AlertPolicy.NotificationChannelIds.");
                }

                if (strategy.RenotifyInterval is not null &&
                    (strategy.RenotifyInterval < TimeSpan.FromMinutes(30) ||
                     strategy.RenotifyInterval > TimeSpan.FromHours(24)))
                    report.Error(strategyPath + ":RenotifyInterval", "RenotifyInterval must be between 30 minutes and 24 hours.");
            }

            bool hasLogMatch = conditions.Any(c => c.Type == GoogleAlertConditionType.LogMatch);
            if (hasLogMatch && o.NotificationRateLimitPeriod is null)
                report.Error(
                    path + ":NotificationRateLimitPeriod",
                    "Log-match alert policies require NotificationRateLimitPeriod.");
        }

        public static void ValidateNotificationPrompts(
            IEnumerable<GoogleAlertNotificationPrompt> prompts,
            IReadOnlyList<GoogleAlertConditionOptions> conditions,
            string path,
            GoogleValidationCollector report)
        {
            GoogleAlertNotificationPrompt[] values = prompts.ToArray();
            foreach (GoogleAlertNotificationPrompt value in values)
                GoogleValidationHelpers.ValidateEnum(value, path, report);

            if (values.Distinct().Count() != values.Length)
                report.Error(path, "NotificationPrompts must not contain duplicate values.");

            bool isLog = conditions.Any(c => c.Type == GoogleAlertConditionType.LogMatch);
            if (isLog)
            {
                if (values.Length > 0 &&
                    (values.Length != 1 || values[0] != GoogleAlertNotificationPrompt.Opened))
                    report.Error(path, "Log-match alert policies may use only the Opened notification prompt.");
            }
            else if (values.Length > 0 &&
                     !(values.SequenceEqual(new[] { GoogleAlertNotificationPrompt.Opened }) ||
                       values.Contains(GoogleAlertNotificationPrompt.Opened) &&
                       values.Contains(GoogleAlertNotificationPrompt.Closed) &&
                       values.Length == 2))
            {
                report.Error(path, "Non-log alert policies may use Opened alone or Opened+Closed.");
            }
        }

        public static void ValidateSlo(
            GoogleSloOptions o,
            string path,
            GoogleValidationCollector report)
        {
            if (!o.Enabled)
                return;

            if (o.RequiredDashboards.Count == 0)
            {
                report.Warning(
                    path + ":RequiredDashboards",
                    "SLO integration is enabled but no required dashboards were configured.");
                return;
            }

            HashSet<string> seen = new(StringComparer.Ordinal);
            for (int index = 0; index < o.RequiredDashboards.Count; index++)
            {
                string value = o.RequiredDashboards[index];
                if (string.IsNullOrWhiteSpace(value))
                    report.Error($"{path}:RequiredDashboards[{index}]", "Dashboard reference cannot be empty.");

                if (!seen.Add(value))
                    report.Error($"{path}:RequiredDashboards[{index}]", "Duplicate dashboard reference.");

                GoogleValidationHelpers.ValidateRequiredLength(
                    value,
                    1,
                    1024,
                    $"{path}:RequiredDashboards[{index}]",
                    report);
            }
        }

        private static int CountNonNull(params object?[] values) =>
            values.Count(static value => value is not null);

        private static bool IsOneOfSeconds(TimeSpan value, params int[] seconds)
        {
            double totalSeconds = value.TotalSeconds;
            return seconds.Any(s => Math.Abs(totalSeconds - s) < 0.000001D);
        }

        private static void ValidateConditionDuration(
            TimeSpan? value,
            string path,
            GoogleValidationCollector report,
            TimeSpan minimum,
            bool minuteGranularity)
        {
            if (value is null)
                return;

            if (value.Value < minimum)
                report.Error(path, $"Duration must be at least {minimum}.");

            if (minuteGranularity && value.Value.TotalSeconds % 60 != 0)
                report.Error(path, "Duration must be an exact multiple of one minute.");
        }

        private static int MinimumDistinctUptimeLocations(
            IEnumerable<GoogleUptimeCheckRegion> regions)
        {
            // Google documents the requirement as a minimum of three checker locations,
            // while noting that some region enum values represent multiple locations.
            // The exact expansion is service-side, so this helper deliberately reports only
            // the configured region count and the caller emits a warning rather than a hard error.
            return regions.Distinct().Count();
        }

        private static bool TryValidateHttpsTemplateUri(string value)
        {
            try
            {
                string candidate = Regex.Replace(
                    value,
                    @"\$\{[^}]+\}",
                    "placeholder",
                    RegexOptions.CultureInvariant);

                if (!Uri.TryCreate(candidate, UriKind.Absolute, out Uri? uri))
                    return false;

                return string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
            }
            catch (UriFormatException)
            {
                return false;
            }
        }

        private static readonly Regex s_monitoringLabelKeyRegex =
            new(
                @"^[a-z](?:[a-z0-9_-]{0,62})$",
                RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static Regex GoogleMonitoringLabelKeyRegex() => s_monitoringLabelKeyRegex;

        private static readonly Regex s_monitoringLabelValueRegex =
            new(
                @"^[a-z0-9_-]*$",
                RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static Regex GoogleMonitoringLabelValueRegex() => s_monitoringLabelValueRegex;

        private static readonly Regex s_prometheusLabelNameRegex =
            new(
                @"^[a-zA-Z_][a-zA-Z0-9_]*$",
                RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static Regex PrometheusLabelNameRegex() => s_prometheusLabelNameRegex;

        public static void ValidateComputeManager(GoogleComputeManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateZone(o.DefaultZone, path + ":DefaultZone", report, required: false);
            GoogleValidationHelpers.ValidateRequiredLength(o.DefaultMachineType, 1, 255, path + ":DefaultMachineType", report);
            if (o.EnforceMachineTypeAllowList && o.AllowedMachineTypes.Count == 0)
                report.Error(path + ":AllowedMachineTypes", "AllowedMachineTypes cannot be empty when EnforceMachineTypeAllowList is enabled.", true);
            if (o.EnableVtpm && !o.EnableShieldedVm)
                report.Error(path + ":EnableVtpm", "vTPM requires Shielded VM to be enabled.");
            if (o.EnableIntegrityMonitoring && !o.EnableShieldedVm)
                report.Error(path + ":EnableIntegrityMonitoring", "Integrity monitoring requires Shielded VM to be enabled.");
        }

        public static void ValidateNetworksManager(GoogleNetworksManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateRegion(o.DefaultSubnetRegion, path + ":DefaultSubnetRegion", report, required: false);
            if (o.VpcFlowLogOptions.Enabled)
            {
                if (o.VpcFlowLogOptions.SamplingRate is < 0 or > 1 || double.IsNaN(o.VpcFlowLogOptions.SamplingRate) || double.IsInfinity(o.VpcFlowLogOptions.SamplingRate))
                    report.Error(path + ":VpcFlowLogOptions:SamplingRate", "SamplingRate must be a fraction between 0.0 and 1.0.");
                GoogleValidationHelpers.ValidateEnum(o.VpcFlowLogOptions.AggregationInterval, path + ":VpcFlowLogOptions:AggregationInterval", report);
            }
            if (o.CloudNatOptions.Enabled)
                GoogleValidationHelpers.ValidateRequiredLength(o.CloudNatOptions.RouterName, 1, 255, path + ":CloudNatOptions:RouterName", report);
            foreach (string cidr in o.AllowedCidrRanges)
                if (!MyIPNetwork.TryParse(cidr, out _))
                    report.Error(path + ":AllowedCidrRanges", $"Invalid CIDR range '{cidr}'.");
        }

        public static void ValidateResourceManager(GoogleResourceManagerOptions o, string path, GoogleValidationContext context, GoogleValidationCollector report)
        {
            GoogleValidationHelpers.ValidateLabels(o.DefaultLabels, path + ":DefaultLabels", report);
        }

        public static void ValidateServiceEndpoint(
            GoogleServiceEndpointOptions o,
            string serviceName,
            string path,
            GoogleSecurityOptions security,
            GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(o.Endpoint))
                return;

            ValidateEndpointAddress(o.Endpoint, path + ":ServiceEndpointOptions", security, serviceName, report);
            if (!GoogleEndpointAddress.TryParse(o.Endpoint, out GoogleEndpointAddress endpoint))
                return;
            string host = endpoint.Host;
            bool sandbox = GoogleHostMatcher.IsSandboxLabel(host) || host.Contains("sandbox.", StringComparison.OrdinalIgnoreCase);
            bool china = host.EndsWith(".googleapis.cn", StringComparison.OrdinalIgnoreCase);
            bool regional = host.Contains(".rep.googleapis.com", StringComparison.OrdinalIgnoreCase);

            if (sandbox && (!o.AllowSandboxEndpoint || !security.EndpointSecurityPolicyOptions.AllowSandboxEndpoints))
                report.Error(path + ":AllowSandboxEndpoint", "Sandbox endpoint is not enabled by both service and global security policy.", true);
            if (china && (!o.AllowChinaEndpoint || !security.EndpointSecurityPolicyOptions.AllowChinaEndpoints))
                report.Error(path + ":AllowChinaEndpoint", "China endpoint is not enabled by both service and global security policy.", true);
            if (regional && !security.EndpointSecurityPolicyOptions.AllowRegionalEndpoints)
                report.Error(path + ":ServiceEndpointOptions", "Regional endpoint is disabled by global security policy.", true);

            if (o.AllowCustomEndpoint && o.AllowedCustomHosts.Count == 0 && GoogleManagedServiceHostRegistry.GetHosts(serviceName).Count == 1)
                report.Error(path + ":AllowedCustomHosts", "Custom endpoint mode requires an explicit allowed-host set.", true);
            foreach (string customHost in o.AllowedCustomHosts)
                if (!GoogleHostMatcher.IsValidPattern(customHost))
                    report.Error(path + ":AllowedCustomHosts", $"Invalid custom host pattern '{customHost}'.", true);

            FrozenSet<string> knownHosts = GoogleManagedServiceHostRegistry.GetHosts(serviceName);
            bool isKnownServiceHost = GoogleHostMatcher.MatchesAny(host, knownHosts);
            if (!isKnownServiceHost && !o.AllowCustomEndpoint)
                report.Error(path + ":AllowCustomEndpoint", "A non-service-default endpoint requires AllowCustomEndpoint=true.", true);

            if (o.AllowCustomEndpoint)
            {
                if (security.EndpointSecurityPolicyOptions.EnforceAllowedHosts &&
                    !GoogleHostMatcher.MatchesAny(host, knownHosts) &&
                    !GoogleHostMatcher.MatchesAny(host, security.EndpointSecurityPolicyOptions.GloballyAllowedHosts) &&
                    !GoogleHostMatcher.MatchesAny(host, o.AllowedCustomHosts))
                    report.Error(path + ":ServiceEndpointOptions", "Custom endpoint host is not present in the service/global allow-lists.", true);
            }
        }

        public static void ValidateEndpointAddress(
            string value,
            string path,
            GoogleSecurityOptions security,
            string? serviceName,
            GoogleValidationCollector report)
        {
            if (!GoogleEndpointAddress.TryParse(value, out GoogleEndpointAddress endpoint))
            {
                report.Error(path, "ServiceEndpointOptions must be host[:port] or an absolute URI with a host.", true);
                return;
            }

            GoogleEndpointSecurityEvaluator.ValidateSyntaxAndPolicy(endpoint, path, security, serviceName, report);
        }

        public static void ValidateAbsoluteUriSecurity(Uri uri, string path, GoogleSecurityOptions security, GoogleValidationCollector report)
        {
            if (!uri.IsAbsoluteUri || string.IsNullOrWhiteSpace(uri.Host))
            {
                report.Error(path, "URI must be absolute and contain a host.", true);
                return;
            }
            if (security.RequireHttps && !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                bool local = GoogleHostMatcher.IsLocalHost(uri.Host);
                if (!(local && security.AllowInsecureLocalEndpoints))
                    report.Error(path, "HTTPS is required by security policy.", true);
            }
            if (security.EndpointSecurityPolicyOptions.RejectIpLiterals && IPAddress.TryParse(uri.Host, out _))
                report.Error(path, "IP-literal hosts are forbidden by endpoint security policy.", true);
            if (security.EndpointSecurityPolicyOptions.EnforceAllowedHosts &&
                !GoogleHostMatcher.MatchesAny(uri.Host, security.EndpointSecurityPolicyOptions.GloballyAllowedHosts))
                report.Error(path, "URI host is outside the global allow-list.", true);
            if (uri.Port > 0 && !security.EndpointSecurityPolicyOptions.AllowedPorts.Contains(uri.Port))
                report.Error(path, $"Port {uri.Port} is not allowed by endpoint security policy.", true);
        }

        public static void ValidateExternalSourceUrl(
            string? sourceUrl,
            Dictionary<string, string> headers,
            GoogleExternalAccountSecurityOptions externalSecurity,
            GoogleSecurityOptions security,
            GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(sourceUrl))
            {
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":SourceUrl", "SourceUrl is required for URL source.", true);
                return;
            }
            if (!Uri.TryCreate(sourceUrl, UriKind.Absolute, out Uri? uri) || !string.IsNullOrWhiteSpace(uri.UserInfo))
            {
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":SourceUrl", "SourceUrl must be a valid absolute URI without user-info.", true);
                return;
            }

            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":SourceUrl", "External credential source URLs must use HTTPS.", true);

            if (GoogleHostMatcher.IsLocalHost(uri.Host) || IPAddress.TryParse(uri.Host, out _))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":SourceUrl", "Local or IP-literal external credential source hosts are forbidden.", true);
            if (externalSecurity.RequireAllowedSourceHost &&
                !GoogleHostMatcher.MatchesAny(uri.Host, externalSecurity.AllowedSourceHosts))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":SourceUrl", "SourceUrl host is not in AllowedSourceHosts.", true);

            if (security.EndpointSecurityPolicyOptions.RejectPrivateRanges && IPAddress.TryParse(uri.Host, out IPAddress? address) && ReservedIpClassifier.IsPrivateOrLinkLocal(address))
                report.Error(GoogleConfigurationPaths.ExternalAccount + ":SourceUrl", "Private/link-local address is forbidden.", true);

            ValidateHeaders(headers, GoogleConfigurationPaths.ExternalAccount + ":SourceUrlHeaders", report);
        }

        public static void ValidateAwsMetadataUrl(string value, GoogleExternalAccountSecurityOptions security, string path, GoogleValidationCollector report)
        {
            if (!Uri.TryCreate(value, UriKind.Absolute, out Uri? uri))
            {
                report.Error(path, "Invalid AWS metadata endpoint URI.", true);
                return;
            }
            if (!string.Equals(uri.Host, "169.254.169.254", StringComparison.Ordinal))
                report.Error(path, "AWS credential-source metadata endpoints must target 169.254.169.254.", true);
            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
                report.Error(path, "AWS IMDS endpoints must use HTTP to the canonical metadata service.", true);
            if (!security.AllowMetadataEndpoints)
                report.Error(path, "AWS credential-source metadata access requires AllowMetadataEndpoints=true.", true);
        }

        public static void ValidateCredentialFilePath(
            string pathValue,
            GoogleCredentialFileSecurityOptions policy,
            string path,
            GoogleValidationCollector report,
            string? expectedJsonType,
            bool validateJsonContent)
        {
            GoogleValidationHelpers.ValidateCredentialFilePolicy(policy, path + ":SecurityOptions", report);
            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(pathValue);
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                report.Error(path, "Credential file path is invalid.", true);
                return;
            }

            if (policy.RequireAbsolutePath && !Path.IsPathRooted(pathValue))
                report.Error(path, "Credential file path must be absolute.", true);

            if (policy.AllowedDirectories.Count > 0 && !policy.AllowedDirectories.Any(d => GoogleValidationHelpers.IsPathWithinDirectory(fullPath, d)))
                report.Error(path, "Credential file is outside AllowedDirectories.", true);

            if (policy.RejectSymlinks && GoogleValidationHelpers.HasReparsePointInPath(fullPath))
                report.Error(path, "Credential file path contains a symbolic link/reparse point.", true);

            if (!File.Exists(fullPath))
            {
                if (policy.RequireExistingFile)
                    report.Error(path, "Credential file does not exist.", true);
                return;
            }

            FileInfo info;
            try
            {
                info = new FileInfo(fullPath);
                if (policy.RequireRegularFile && (info.Attributes & FileAttributes.Directory) != 0)
                    report.Error(path, "Credential path is not a regular file.", true);
                if (policy.MaxFileSizeBytes is not null && info.Length > policy.MaxFileSizeBytes.Value)
                    report.Error(path, "Credential file exceeds MaxFileSizeBytes.", true);
            }
            catch (IOException)
            {
                report.Error(path, "Credential file metadata could not be inspected.", true);
                return;
            }

            if (policy.RequireReadOnlyFile && (info.Attributes & FileAttributes.ReadOnly) == 0)
                report.Error(path, "Credential file must have the read-only attribute.", true);

            if (policy.RequireOwnerOnlyPermissions && OperatingSystem.IsWindows())
                report.Error(path, "Owner-only POSIX permissions cannot be verified on Windows; use an OS-specific ACL policy instead.", true);
            else if (policy.RequireOwnerOnlyPermissions && !GoogleValidationHelpers.HasOwnerOnlyUnixPermissions(fullPath))
                report.Error(path, "Credential file must be owner-readable/writable only on POSIX systems.", true);

            if (policy.ValidateJsonContent && validateJsonContent)
            {
                try
                {
                    using FileStream stream = File.OpenRead(fullPath);
                    using JsonDocument document = JsonDocument.Parse(stream);
                    if (expectedJsonType is not null &&
                        (!document.RootElement.TryGetProperty(GoogleServiceAccountJsonFields.Type, out JsonElement type) ||
                         !string.Equals(type.GetString(), expectedJsonType, StringComparison.Ordinal)))
                        report.Error(path, $"Credential JSON type must be '{expectedJsonType}'.", true);
                }
                catch (JsonException)
                {
                    report.Error(path, "Credential file is not valid JSON.", true);
                }
                catch (IOException)
                {
                    report.Error(path, "Credential file could not be read.", true);
                }
            }
        }

        public static void ValidateSecretReference(SecretReferenceOptions? reference, string path, GoogleValidationCollector report)
        {
            if (reference is null)
                return;

            if (reference.Required && string.IsNullOrWhiteSpace(reference.Reference))
                report.Error(path + ":Reference", "Secret reference is required.", true);
        }

        public static void ValidateInlineJson(string? json, bool allowed, string expectedType, string path, GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(json))
                return;
            if (!allowed)
            {
                report.Error(path, "Inline credential JSON is disabled by policy.", true);
                return;
            }
            try
            {
                using JsonDocument doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty(GoogleServiceAccountJsonFields.Type, out JsonElement type) ||
                    !string.Equals(type.GetString(), expectedType, StringComparison.Ordinal))
                    report.Error(path, $"Credential JSON type must be '{expectedType}'.", true);
            }
            catch (JsonException)
            {
                report.Error(path, "Inline credential data is not valid JSON.", true);
            }
        }

        public static void ValidateHeaders(Dictionary<string, string> headers, string path, GoogleValidationCollector report)
        {
            foreach (KeyValuePair<string, string> header in headers)
            {
                if (!GoogleValidationHelpers.IsHttpHeaderName(header.Key))
                    report.Error(path, $"Invalid HTTP header name '{header.Key}'.", true);
                if (GoogleSensitiveHeaderNames.CreateDefault().Contains(header.Key))
                    report.Error(path, $"Sensitive header '{header.Key}' is forbidden in user-supplied transport configuration.", true);
                if (header.Key.Equals("Host", StringComparison.OrdinalIgnoreCase) ||
                    header.Key.Equals("Content-Length", StringComparison.OrdinalIgnoreCase))
                    report.Error(path, $"Protocol-managed header '{header.Key}' must not be user-supplied.", true);
            }
        }

        public static void ValidateHeadersAsNames(HashSet<string> names, string path, GoogleValidationCollector report)
        {
            foreach (string name in names)
                if (!GoogleValidationHelpers.IsHttpHeaderName(name))
                    report.Error(path, $"Invalid HTTP header name '{name}'.", true);
        }

        public static void ValidateLifetime(TimeSpan? lifetime, string path, bool allowExtended, GoogleValidationCollector report)
        {
            if (lifetime is null)
                return;
            if (lifetime <= TimeSpan.Zero)
                report.Error(path, "Lifetime must be positive.");
            TimeSpan max = allowExtended ? TimeSpan.FromHours(12) : TimeSpan.FromHours(1);
            if (lifetime > max)
                report.Error(path, $"Lifetime exceeds the configured maximum of {max.TotalHours:0.#} hours.");
        }


    }


}
