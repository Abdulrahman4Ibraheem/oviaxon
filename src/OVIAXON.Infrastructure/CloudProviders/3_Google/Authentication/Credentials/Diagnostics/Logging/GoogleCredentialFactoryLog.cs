
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal static class GoogleCredentialFactoryLog
    {
        private static readonly Action<ILogger, Exception?> _integrationDisabled =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Warning,
                new EventId(1001, nameof(IntegrationDisabled)),
                "Google Cloud integration is disabled by configuration.");

        private static readonly Action<ILogger, Exception?> _adcCreating =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Debug,
                new EventId(1002, nameof(AdcCreating)),
                "Creating Google credential via Application Default Credentials.");

        private static readonly Action<ILogger, bool, Exception?> _jwtAccessConfigured =
            LoggerMessage.Define<bool>(
                Microsoft.Extensions.Logging.LogLevel.Debug,
                new EventId(1003, nameof(JwtAccessConfigured)),
                "Service-account UseJwtAccessWithScopes set to {UseJwt}.");

        private static readonly Action<ILogger, Exception?> _serviceAccountCreated =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Information,
                new EventId(1004, nameof(ServiceAccountCreated)),
                "Google Cloud service-account credential created successfully.");

        private static readonly Action<ILogger, Exception?> _externalAccountCreated =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Information,
                new EventId(1005, nameof(ExternalAccountCreated)),
                "Google Cloud external-account credential created successfully.");

        private static readonly Action<ILogger, Exception?> _externalAccountFailed =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Error,
                new EventId(1006, nameof(ExternalAccountFailed)),
                "Failed to create external-account credential.");

        private static readonly Action<ILogger, Exception?> _externalAccountAuthorizedUserCreated =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Information,
                new EventId(1007, nameof(ExternalAccountAuthorizedUserCreated)),
                "Google Cloud external-account-authorized-user credential created successfully.");

        private static readonly Action<ILogger, string, Exception?> _inlineJsonUsed =
            LoggerMessage.Define<string>(
                Microsoft.Extensions.Logging.LogLevel.Warning,
                new EventId(1008, nameof(InlineJsonUsed)),
                "Inline JSON used for {CredentialKind} — this is a security risk and should be avoided in production.");

        private static readonly Action<ILogger, Exception?> _authorizedUserCreated =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Information,
                new EventId(1009, nameof(AuthorizedUserCreated)),
                "Google Cloud authorized-user credential created successfully.");

        private static readonly Action<ILogger, Exception?> _authorizedUserFailed =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Error,
                new EventId(1010, nameof(AuthorizedUserFailed)),
                "Failed to create authorized-user credential.");

        private static readonly Action<ILogger, TimeSpan, Exception?> _computeEngineDefault =
            LoggerMessage.Define<TimeSpan>(
                Microsoft.Extensions.Logging.LogLevel.Debug,
                new EventId(1011, nameof(ComputeEngineDefault)),
                "Creating Compute Engine credential with default timeout ({Timeout}).");

        private static readonly Action<ILogger, TimeSpan, Exception?> _computeEngineCustom =
            LoggerMessage.Define<TimeSpan>(
                Microsoft.Extensions.Logging.LogLevel.Information,
                new EventId(1012, nameof(ComputeEngineCustom)),
                "Compute Engine credential created with custom timeout {Timeout}.");

        private static readonly Action<ILogger, TimeSpan, Exception?> _computeEngineFailed =
            LoggerMessage.Define<TimeSpan>(
                Microsoft.Extensions.Logging.LogLevel.Error,
                new EventId(1013, nameof(ComputeEngineFailed)),
                "Failed to apply Compute Engine metadata-server timeout {Timeout}.");

        private static readonly Action<ILogger, Exception?> _accessTokenCreated =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Information,
                new EventId(1014, nameof(AccessTokenCreated)),
                "Google Cloud access-token credential created successfully.");

        private static readonly Action<ILogger, string, Exception?> _quotaProjectApplied =
            LoggerMessage.Define<string>(
                Microsoft.Extensions.Logging.LogLevel.Debug,
                new EventId(1015, nameof(QuotaProjectApplied)),
                "Google Cloud quota project applied: {QuotaProjectId}.");

        private static readonly Action<ILogger, string, Exception?> _universeDomainApplied =
            LoggerMessage.Define<string>(
                Microsoft.Extensions.Logging.LogLevel.Debug,
                new EventId(1016, nameof(UniverseDomainApplied)),
                "Google Cloud universe domain applied: {UniverseDomain}.");

        private static readonly Action<ILogger, int, Exception?> _dwdScopesApplied =
            LoggerMessage.Define<int>(
                Microsoft.Extensions.Logging.LogLevel.Debug,
                new EventId(1025, nameof(DwdScopesApplied)),
                "Applied {ScopeCount} domain-wide delegation scope(s).");

        private static readonly Action<ILogger, int, Exception?> _dwdScopesSkipped =
            LoggerMessage.Define<int>(
                Microsoft.Extensions.Logging.LogLevel.Debug,
                new EventId(1026, nameof(DwdScopesSkipped)),
                "Domain-wide delegation scopes ({ScopeCount}) were configured but " +
                "the credential already had scopes; re-scoping skipped.");

        private static readonly Action<ILogger, Exception?> _dwdFailed =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Error,
                new EventId(1017, nameof(DwdFailed)),
                "Domain-wide delegation failed.");

        private static readonly Action<ILogger, Exception?> _invalidBase64 =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Error,
                new EventId(1018, nameof(InvalidBase64)),
                "Invalid Base64 service-account payload.");

        private static readonly Action<ILogger, Exception?> _invalidJsonPayload =
            LoggerMessage.Define(
                Microsoft.Extensions.Logging.LogLevel.Error,
                new EventId(1019, nameof(InvalidJsonPayload)),
                "Decoded payload is not valid JSON.");

        private static readonly Action<ILogger, string, Exception?> _fileNotFound =
            LoggerMessage.Define<string>(
                Microsoft.Extensions.Logging.LogLevel.Warning,
                new EventId(1020, nameof(FileNotFound)),
                "Google Cloud credential file not found: {Path}.");

        private static readonly Action<ILogger, GoogleCredentialKind, Exception?> _jsonValidated =
            LoggerMessage.Define<GoogleCredentialKind>(
                Microsoft.Extensions.Logging.LogLevel.Debug,
                new EventId(1021, nameof(JsonValidated)),
                "{CredentialKind} JSON validation passed.");

        private static readonly Action<ILogger, string, Exception?> _impersonationCreating =
            LoggerMessage.Define<string>(
                Microsoft.Extensions.Logging.LogLevel.Information,
                new EventId(1022, nameof(ImpersonationCreating)),
                "Creating impersonated credential for {TargetPrincipal}.");

        private static readonly Action<ILogger, string, double, double, double, Exception?> _extendedLifetimeApproved =
            LoggerMessage.Define<string, double, double, double>(
                Microsoft.Extensions.Logging.LogLevel.Information,  // ← كان Warning
                new EventId(1023, nameof(ExtendedLifetimeApproved)),
                "{Name} ({Actual}h) exceeds the default maximum ({DefaultMax}h). " +
                "Extended lifetime up to {ExtendedMax}h approved via AllowExtendedLifetime.");
        //
        private static readonly Action<ILogger, GoogleCredentialSource, Exception?> _credentialCreated =
            LoggerMessage.Define<GoogleCredentialSource>(
                Microsoft.Extensions.Logging.LogLevel.Information,
                new EventId(1024, nameof(CredentialCreated)),
                "Google Cloud credential created successfully using source {CredentialSource}.");

        public static void IntegrationDisabled(ILogger l)
            => _integrationDisabled(l, null);
        public static void AdcCreating(ILogger l) 
            => _adcCreating(l, null);
        public static void JwtAccessConfigured(ILogger l, bool v) 
            => _jwtAccessConfigured(l, v, null);
        public static void ServiceAccountCreated(ILogger l)
            => _serviceAccountCreated(l, null);
        public static void ExternalAccountCreated(ILogger l)
            => _externalAccountCreated(l, null);
        public static void ExternalAccountFailed(ILogger l, Exception ex) 
            => _externalAccountFailed(l, ex);
        public static void ExternalAccountAuthorizedUserCreated(ILogger l)
            => _externalAccountAuthorizedUserCreated(l, null);
        public static void InlineJsonUsed(ILogger l, string k)
            => _inlineJsonUsed(l, k, null);
        public static void AuthorizedUserCreated(ILogger l) 
            => _authorizedUserCreated(l, null);
        public static void AuthorizedUserFailed(ILogger l, Exception ex)
            => _authorizedUserFailed(l, ex);
        public static void ComputeEngineDefault(ILogger l, TimeSpan t) 
            => _computeEngineDefault(l, t, null);
        public static void ComputeEngineCustom(ILogger l, TimeSpan t)
            => _computeEngineCustom(l, t, null);
        public static void ComputeEngineFailed(ILogger l, Exception ex, TimeSpan t) 
            => _computeEngineFailed(l, t, ex);
        public static void AccessTokenCreated(ILogger l) 
            => _accessTokenCreated(l, null);
        public static void QuotaProjectApplied(ILogger l, string q)
            => _quotaProjectApplied(l, q, null);
        public static void UniverseDomainApplied(ILogger l, string u)
            => _universeDomainApplied(l, u, null);
        public static void DwdScopesApplied(ILogger l, int c)
            => _dwdScopesApplied(l, c, null);
        public static void DwdScopesSkipped(ILogger l, int c)
            => _dwdScopesSkipped(l, c, null);
        public static void DwdFailed(ILogger l, Exception ex)
            => _dwdFailed(l, ex);
        public static void InvalidBase64(ILogger l, Exception ex) 
            => _invalidBase64(l, ex);
        public static void InvalidJsonPayload(ILogger l, Exception ex)
            => _invalidJsonPayload(l, ex);
        public static void FileNotFound(ILogger l, string p)
            => _fileNotFound(l, p, null);
        public static void JsonValidated(ILogger l, GoogleCredentialKind k)
            => _jsonValidated(l, k, null);
        public static void ImpersonationCreating(ILogger l, string p) 
            => _impersonationCreating(l, p, null);
        public static void ExtendedLifetimeApproved(ILogger l, string n, double a, double d, double e)
            => _extendedLifetimeApproved(l, n, a, d, e, null);
        public static void CredentialCreated(ILogger l, GoogleCredentialSource s)
            => _credentialCreated(l, s, null);
    }

}
