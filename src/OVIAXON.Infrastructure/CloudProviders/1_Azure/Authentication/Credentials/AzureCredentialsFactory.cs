using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace OVIAXON.Infrastructure.Cloud.Azure.Credentials
{
    internal sealed class AzureCredentialFactory
    {

        private readonly ISecretResolver _secretResolver;
        private readonly ILogger<AzureCredentialFactory> _logger;

        public AzureCredentialFactory(
            ISecretResolver secretResolver,
            ILogger<AzureCredentialFactory> logger)
        {
            ArgumentNullException.ThrowIfNull(secretResolver);
            ArgumentNullException.ThrowIfNull(logger);

            _secretResolver = secretResolver;
            _logger = logger;
        }

        public async Task<TokenCredential> CreateCredentialAsync(
            AzureCloudOptions options,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(options);
            
            if (!options.Enabled)
                throw new InvalidOperationException("Azure is disabled by configuration.");

            var auth = options.AuthenticationOptions;

            _logger.LogInformation(
                "Creating Azure credential using source {CredentialSource}.",
                auth.Source);

            return auth.Source switch
            {
                AzureCredentialSource.Default => CreateDefault(options),
                AzureCredentialSource.Environment => CreateEnvironment(options),
                AzureCredentialSource.ManagedIdentity => CreateManagedIdentity(options),
                AzureCredentialSource.WorkloadIdentity => CreateWorkloadIdentity(options),
                AzureCredentialSource.ClientSecret => await CreateClientSecretAsync(options, cancellationToken).ConfigureAwait(false),
                AzureCredentialSource.ClientCertificate => await CreateClientCertificateAsync(options, cancellationToken).ConfigureAwait(false),
#if DEBUG
                AzureCredentialSource.Pipelines => await CreateAzurePipelinesAsync(options, cancellationToken).ConfigureAwait(false),
                AzureCredentialSource.DeviceCode => CreateDeviceCode(options),
                AzureCredentialSource.Cli => CreateAzureCli(options),
                AzureCredentialSource.PowerShell => CreateAzurePowerShell(options),
                AzureCredentialSource.DeveloperCli => CreateAzureDeveloperCli(options),
                AzureCredentialSource.VisualStudio => CreateVisualStudio(options),
                AzureCredentialSource.VisualStudioCode => CreateVisualStudioCode(options),
                AzureCredentialSource.InteractiveBrowser => CreateInteractiveBrowser(options),
#endif
                AzureCredentialSource.ClientAssertion => await CreateClientAssertionAsync(options, cancellationToken).ConfigureAwait(false),
                _ => throw new ArgumentOutOfRangeException(nameof(auth.Source), auth.Source, "Unsupported Azure credential source.")

            };

        }

        private TokenCredential CreateDefault(AzureCloudOptions options)
        {
            var auth = options.AuthenticationOptions;

            var credentialOptions = new DefaultAzureCredentialOptions
            {
                AuthorityHost = ToUri(auth.AuthorityOptions.AuthorityHost),
                TenantId = auth.AuthorityOptions.TenantId ?? options.TenantId,

                ExcludeEnvironmentCredential = auth.ExcludeEnvironmentCredential,
                ExcludeWorkloadIdentityCredential = auth.ExcludeWorkloadIdentityCredential,
                ExcludeManagedIdentityCredential = auth.ExcludeManagedIdentityCredential,
                ExcludeVisualStudioCredential = auth.ExcludeVisualStudioCredential,
                ExcludeVisualStudioCodeCredential = auth.ExcludeVisualStudioCodeCredential,
                ExcludeAzureCliCredential = auth.ExcludeAzureCliCredential,
                ExcludeAzurePowerShellCredential = auth.ExcludeAzurePowerShellCredential,
                ExcludeAzureDeveloperCliCredential = auth.ExcludeAzureDeveloperCliCredential,
                ExcludeInteractiveBrowserCredential = auth.ExcludeInteractiveBrowserCredential
            };

            credentialOptions.Diagnostics.IsLoggingEnabled =
                options.DiagnosticsOptions.IsLoggingEnabled;

            credentialOptions.Diagnostics.IsTelemetryEnabled =
                options.DiagnosticsOptions.IsTelemetryEnabled;

            credentialOptions.Diagnostics.IsDistributedTracingEnabled =
                options.DiagnosticsOptions.IsDistributedTracingEnabled;

            credentialOptions.Diagnostics.IsAccountIdentifierLoggingEnabled =
                options.DiagnosticsOptions.IsAccountIdentifierLoggingEnabled;

            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, auth.AuthorityOptions.AdditionallyAllowedTenants);

            _logger.LogDebug("Initializing DefaultAzureCredential with configured chain exclusions.");
            return new DefaultAzureCredential(credentialOptions);
        }

        private TokenCredential CreateEnvironment(AzureCloudOptions options)
        {

            var credentialOptions = new EnvironmentCredentialOptions
            {
                AuthorityHost = ToUri(options.AuthenticationOptions.AuthorityOptions.AuthorityHost)
            };

            AddAllowedTenants(
                credentialOptions.AdditionallyAllowedTenants,
                options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);

            _logger.LogDebug("Initializing EnvironmentCredential.");

            return new EnvironmentCredential(credentialOptions);
        }

        private TokenCredential CreateManagedIdentity(
            AzureCloudOptions options)
        {

            var managedIdentity = options.AuthenticationOptions.ManagedIdentityOptions;

            var managedIdentityId = managedIdentity.Type switch
            {
                AzureManagedIdentityType.SystemAssigned
                    => ManagedIdentityId.SystemAssigned,

                AzureManagedIdentityType.UserAssignedClientId
                    when !string.IsNullOrWhiteSpace(managedIdentity.ClientId)
                    => ManagedIdentityId.FromUserAssignedClientId(
                        managedIdentity.ClientId),

                AzureManagedIdentityType.UserAssignedResourceId
                    when !string.IsNullOrWhiteSpace(managedIdentity.ResourceId)
                    => ManagedIdentityId.FromUserAssignedResourceId(
                        new ResourceIdentifier(managedIdentity.ResourceId)),

                _ => throw new InvalidOperationException(
                    $"Invalid Managed Identity configuration. " +
                    $"Type='{managedIdentity.Type}'. " +
                    "Exactly one valid identity selector must be configured.")
            };

            var credentialOptions = new ManagedIdentityCredentialOptions(
                managedIdentityId)
            {
                AuthorityHost = ToUri(options.AuthenticationOptions.AuthorityOptions.AuthorityHost)
            };

            _logger.LogDebug(
                "Initializing ManagedIdentityCredential using {IdentityType}.",
                managedIdentity.Type);

            return new ManagedIdentityCredential(
                credentialOptions);
        }

        private TokenCredential CreateWorkloadIdentity(
            AzureCloudOptions options)
        {
            var o = options.AuthenticationOptions.WorkloadIdentityOptions;
            var credentialOptions = new WorkloadIdentityCredentialOptions
            {
                TenantId = o.TenantId ?? options.TenantId,
                ClientId = o.ClientId,
                TokenFilePath = o.TokenFilePath,
                AuthorityHost = ToUri(options.AuthenticationOptions.AuthorityOptions.AuthorityHost)
            };

            _logger.LogDebug("Initializing WorkloadIdentityCredential.");
            return new WorkloadIdentityCredential(credentialOptions);
        }

        private async Task<TokenCredential> CreateClientSecretAsync(
            AzureCloudOptions options,
            CancellationToken cancellationToken)
        {
            var o = options.AuthenticationOptions.ClientSecretOptions;
            var tenantId = o.TenantId ?? options.TenantId;
            ArgumentException.ThrowIfNullOrWhiteSpace(o.SecretReference.Reference);
            var secret = await _secretResolver.ResolveAsync(o.SecretReference.Reference, cancellationToken).ConfigureAwait(false);

            var credentialOptions = new ClientSecretCredentialOptions
            {
                AuthorityHost = ToUri(options.AuthenticationOptions.AuthorityOptions.AuthorityHost)
            };
            credentialOptions.Diagnostics.IsLoggingEnabled =
                options.DiagnosticsOptions.IsLoggingEnabled;

            credentialOptions.Diagnostics.IsTelemetryEnabled =
                options.DiagnosticsOptions.IsTelemetryEnabled;

            credentialOptions.Diagnostics.IsDistributedTracingEnabled =
                options.DiagnosticsOptions.IsDistributedTracingEnabled;

            credentialOptions.Diagnostics.IsAccountIdentifierLoggingEnabled =
                options.DiagnosticsOptions.IsAccountIdentifierLoggingEnabled;


            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);

            return new ClientSecretCredential(
                tenantId,
                o.ClientId,
                secret,
                credentialOptions);
        }

        private async Task<TokenCredential> CreateClientCertificateAsync(
            AzureCloudOptions options,
            CancellationToken cancellationToken)
        {
            var o = options.AuthenticationOptions.ClientCertificateOptions;
            var tenantId = o.TenantId ?? options.TenantId;
            var certificate = await LoadCertificateAsync(o, cancellationToken).ConfigureAwait(false);

            if (o.VerifyPrivateKey && !certificate.HasPrivateKey)
                throw new InvalidOperationException("The configured Azure client certificate does not contain a private key.");

            var credentialOptions = new ClientCertificateCredentialOptions
            {
                AuthorityHost = ToUri(options.AuthenticationOptions.AuthorityOptions.AuthorityHost),
                SendCertificateChain = o.SendCertificateChain
            };
            credentialOptions.Diagnostics.IsLoggingEnabled =
                options.DiagnosticsOptions.IsLoggingEnabled;

            credentialOptions.Diagnostics.IsTelemetryEnabled =
                options.DiagnosticsOptions.IsTelemetryEnabled;

            credentialOptions.Diagnostics.IsDistributedTracingEnabled =
                options.DiagnosticsOptions.IsDistributedTracingEnabled;

            credentialOptions.Diagnostics.IsAccountIdentifierLoggingEnabled =
                options.DiagnosticsOptions.IsAccountIdentifierLoggingEnabled;

            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);

            // Do not dispose the certificate here: the credential retains certificate
            // material for token acquisition. Credential lifetime should therefore be
            // controlled by DI/application lifetime and certificate rotation should
            // replace the credential instance as a unit.
            return new ClientCertificateCredential(tenantId!, o.ClientId!, certificate, credentialOptions);
        }

        private async Task<X509Certificate2> LoadCertificateAsync(
            AzureClientCertificateOptions options,
            CancellationToken cancellationToken)
        {
            return options.Source switch
            {
                AzureCertificateSource.FilePath => await LoadFromFilePathAsync(options, cancellationToken).ConfigureAwait(false),
                AzureCertificateSource.CertificateStore => LoadFromStore(options),
                AzureCertificateSource.Pkcs12Base64 => await LoadFromReferenceAsync(options, base64: true, cancellationToken).ConfigureAwait(false),
                AzureCertificateSource.SecretReference => await LoadFromReferenceAsync(options, base64: false, cancellationToken).ConfigureAwait(false),
                _ => throw new ArgumentOutOfRangeException(nameof(options.Source))
            };
        }

        private async Task<X509Certificate2> LoadFromFilePathAsync(
            AzureClientCertificateOptions options,
            CancellationToken cancellationToken)
        {

            ArgumentNullException.ThrowIfNull(options);
            if (string.IsNullOrWhiteSpace(options.CertificatePath))
                throw new InvalidOperationException("CertificatePath is required.");

            string? password = null;
            if (!string.IsNullOrWhiteSpace(options.PasswordSecretReference.Reference))
                password = await _secretResolver.ResolveAsync(options.PasswordSecretReference.Reference, cancellationToken).ConfigureAwait(false);
            
            if (!File.Exists(options.CertificatePath))
                throw new FileNotFoundException($"CertificateSecretReference file not found at: {options.CertificatePath}");

            //logger.LogDebug("Loading certificate from file path: {FilePath}",
            //    options.CertificatePath);

            // X509CertificateLoader is preferred on modern .NET instead of obsolete
            // X509Certificate2 import/constructor APIs. EphemeralKeySet keeps the
            // private key out of the OS certificate store.
            return X509CertificateLoader.LoadPkcs12FromFile(
                options.CertificatePath,
                password,
                X509KeyStorageFlags.EphemeralKeySet);
        }

        private static X509Certificate2 LoadFromStore(AzureClientCertificateOptions options)
        {

            ArgumentNullException.ThrowIfNull(options);
            var thumbprint = NormalizeThumbprint(options.Thumbprint);
            using var store = new X509Store(options.StoreName, options.StoreLocation);
            store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

            var certs = store.Certificates.Find(
                X509FindType.FindByThumbprint,
                thumbprint,
                validOnly: false);

            if (certs.Count == 0)
                throw new InvalidOperationException(
                    $"CertificateSecretReference with thumbprint '{thumbprint}' was not found in {options.StoreLocation}\\{options.StoreName}.");

            // Clone so the result is independent from the collection/store lifetime.
            return X509CertificateLoader.LoadPkcs12(
                certs[0].Export(X509ContentType.Pkcs12),
                password: options.PasswordSecretReference.Reference,
                X509KeyStorageFlags.EphemeralKeySet);

        }

        private async Task<X509Certificate2> LoadFromReferenceAsync(
            AzureClientCertificateOptions options,
            bool base64,
            CancellationToken cancellationToken)
        {

            ArgumentNullException.ThrowIfNull(options);

            if (options.CertificateSecretReference is null || string.IsNullOrWhiteSpace(options.CertificateSecretReference.Reference))
            {
                throw new InvalidOperationException("CertificateSecretReference reference must be provided in AzureClientCertificateOptions.");
            }
            
            // 2. جلب نص الشهادة من الـ PasswordSecretReference Resolver
            var rawCertificateData = await _secretResolver.ResolveAsync(options.CertificateSecretReference.Reference, cancellationToken)
                .ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(rawCertificateData))
            {
                throw new InvalidOperationException($"Failed to resolve certificate secret from reference '{options.CertificateSecretReference.Reference}'. The secret value is null or empty.");
            }

            // 3. التحويل الصحيح بناءً على شرط base64
            byte[] certificateBytes;
            try
            {
                certificateBytes = base64
                    ? Convert.FromBase64String(rawCertificateData)
                    : System.Text.Encoding.UTF8.GetBytes(rawCertificateData);
            }
            catch (FormatException ex)
            {
                throw new FormatException($"The resolved secret for reference '{options.CertificateSecretReference.Reference}' is not a valid Base64 string.", ex);
            }

            // 4. جلب كلمة السر إذا كانت معرفة
            string? password = null;
            if (options.PasswordSecretReference is not null && !string.IsNullOrWhiteSpace(options.PasswordSecretReference.Reference))
            {
                password = await _secretResolver.ResolveAsync(options.PasswordSecretReference.Reference, cancellationToken)
                    .ConfigureAwait(false);
            }

            // 5. تحميل الشهادة بأمان
            try
            {
                // استخدام EphemeralKeySet ممارسة أمنية ممتازة لمنع حفظ الـ Private SecretId على القرص
                return X509CertificateLoader.LoadPkcs12(certificateBytes, password, X509KeyStorageFlags.EphemeralKeySet);
            }
            finally
            {
                // 6. مسح المصفوفة الحساسة من الذاكرة فور الانتهاء (SecurityOptions Best Practice)
                CryptographicOperations.ZeroMemory(certificateBytes);
            }

        }
        
        private async Task<TokenCredential> CreateClientAssertionAsync(
            AzureCloudOptions options,
            CancellationToken cancellationToken)
        {
            var o = options.AuthenticationOptions?.ClientAssertionOptions
                ?? throw new InvalidOperationException("ClientAssertionOptions configuration is missing.");

            var tenantId = o.TenantId ?? options.TenantId;
            if (string.IsNullOrWhiteSpace(tenantId))
                throw new InvalidOperationException("TenantId is required for ClientAssertionCredential.");

            if (string.IsNullOrWhiteSpace(o.ClientId))
                throw new InvalidOperationException("ClientId is required for ClientAssertionCredential.");

            if (o.SecretReference is null || string.IsNullOrWhiteSpace(o.SecretReference.Reference))
                throw new InvalidOperationException("PasswordSecretReference reference is missing or invalid in configuration.");

            var assertion = await _secretResolver.ResolveAsync(o.SecretReference.Reference, cancellationToken).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(assertion))
                throw new InvalidOperationException("Failed to resolve the client assertion token.");

            var credentialOptions = new ClientAssertionCredentialOptions
            {
                AuthorityHost = ToUri(options.AuthenticationOptions?.AuthorityOptions?.AuthorityHost),
            };

            return new ClientAssertionCredential(
                tenantId,
                o.ClientId,
                () => assertion,
                credentialOptions);

        }
        
        private async Task<TokenCredential> CreateAzurePipelinesAsync(
            AzureCloudOptions options,
            CancellationToken cancellationToken)
        {

            var o = options.AuthenticationOptions?.PipelinesOptions
                ?? throw new InvalidOperationException("PipelinesOptions configuration is missing.");

            var tenantId = o.TenantId ?? options.TenantId;
            if (string.IsNullOrWhiteSpace(tenantId))
                throw new InvalidOperationException("TenantId is required for AzurePipelinesCredential.");

            if (string.IsNullOrWhiteSpace(o.ClientId))
                throw new InvalidOperationException("ClientId is required for AzurePipelinesCredential.");

            if (string.IsNullOrWhiteSpace(o.ServiceConnectionId))
                throw new InvalidOperationException("ServiceConnectionId is required for AzurePipelinesCredential.");

            // تطبيق الـ ValidationOptions الذي اقترحته أنت
            if (o.SystemAccessTokenSecretReference is null || string.IsNullOrWhiteSpace(o.SystemAccessTokenSecretReference.Reference))
                throw new InvalidOperationException("SystemAccessTokenSecretReference reference is missing in Azure PipelinesOptions configuration.");

            var systemAccessToken = await _secretResolver.ResolveAsync(o.SystemAccessTokenSecretReference.Reference, cancellationToken).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(systemAccessToken))
                throw new InvalidOperationException("Failed to resolve the SystemAccessTokenSecretReference.");

            var credentialOptions = new AzurePipelinesCredentialOptions();
            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);

            return new AzurePipelinesCredential(
                tenantId, // تم تصحيح التكرار هنا
                o.ClientId,
                o.ServiceConnectionId,
                systemAccessToken,
                credentialOptions);

        }

        private TokenCredential CreateDeviceCode(AzureCloudOptions options)
        {
            var o = options.AuthenticationOptions.DeviceCodeOptions;
            _logger.LogWarning("DeviceCodeCredential is an interactive credential and should normally be restricted to development environments.");
            var credentialOptions = new DeviceCodeCredentialOptions
            {
                TenantId = o.TenantId ?? options.TenantId,
                AuthorityHost = ToUri(options.AuthenticationOptions.AuthorityOptions.AuthorityHost),
                DisableAutomaticAuthentication = o.DisableAutomaticAuthentication
            };
            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);
            return new DeviceCodeCredential(credentialOptions);
        }

        private TokenCredential CreateAzureCli(AzureCloudOptions options)
        {
            _logger.LogDebug("Initializing AzureCliCredential.");
            var credentialOptions = new AzureCliCredentialOptions { TenantId = options.TenantId };
            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);
            return new AzureCliCredential(credentialOptions);
        }

        private TokenCredential CreateAzurePowerShell(AzureCloudOptions options)
        {
            _logger.LogDebug("Initializing AzurePowerShellCredential.");
            var credentialOptions = new AzurePowerShellCredentialOptions { TenantId = options.TenantId };
            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);
            return new AzurePowerShellCredential(credentialOptions);
        }

        private TokenCredential CreateAzureDeveloperCli(AzureCloudOptions options)
        {
            _logger.LogDebug("Initializing AzureDeveloperCliCredential.");
            var credentialOptions = new AzureDeveloperCliCredentialOptions { TenantId = options.TenantId };
            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);
            return new AzureDeveloperCliCredential(credentialOptions);
        }

        private TokenCredential CreateVisualStudio(AzureCloudOptions options)
        {
            _logger.LogDebug("Initializing VisualStudioCredential.");
            return new VisualStudioCredential(new VisualStudioCredentialOptions
            {
                TenantId = options.TenantId
            });
        }

        private TokenCredential CreateVisualStudioCode(AzureCloudOptions options)
        {
            _logger.LogDebug("Initializing VisualStudioCodeCredential.");
            return new VisualStudioCodeCredential(new VisualStudioCodeCredentialOptions
            {
                TenantId = options.TenantId
            });
        }

        private TokenCredential CreateInteractiveBrowser(AzureCloudOptions options)
        {
            _logger.LogWarning("InteractiveBrowserCredential is enabled. This should normally be used only for local interactive applications.");
            var credentialOptions = new InteractiveBrowserCredentialOptions
            {
                TenantId = options.AuthenticationOptions.InteractiveBrowserOptions.TenantId ?? options.TenantId,
                AuthorityHost = ToUri(options.AuthenticationOptions.AuthorityOptions.AuthorityHost)
            };
            AddAllowedTenants(credentialOptions.AdditionallyAllowedTenants, options.AuthenticationOptions.AuthorityOptions.AdditionallyAllowedTenants);
            return new InteractiveBrowserCredential(credentialOptions);
        }

        private static void AddAllowedTenants(
            IList<string> target,
            IReadOnlyCollection<string> configured)
        {
            target.Clear();
            foreach (var tenant in configured)
            {
                if (!string.IsNullOrWhiteSpace(tenant))
                    target.Add(tenant);
            }
        }

        private static Uri? ToUri(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : new Uri(value, UriKind.Absolute);

        private static string NormalizeThumbprint(string? thumbprint)
        {
            if (string.IsNullOrWhiteSpace(thumbprint))
                throw new InvalidOperationException("CertificateSecretReference thumbprint is required.");

            Span<char> buffer = stackalloc char[thumbprint.Length];
            var index = 0;
            foreach (var c in thumbprint)
            {
                if (char.IsWhiteSpace(c)) continue;
                buffer[index++] = c;
            }

            return new string(buffer[..index]).ToUpperInvariant();

        }

    }

}
