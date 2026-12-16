
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed class GoogleCredentialFactoryDependencies
    {
        public ISecretResolver SecretResolver { get; }
        public IGoogleCredentialFileReader FileReader { get; }
        public IGoogleExternalAccountConfigBuilder ExternalAccountBuilder { get; }
        public IGoogleStsEndpointResolver StsResolver { get; }
        public IGoogleImpersonationLifetimeValidator LifetimeValidator { get; }
        public IGoogleCredentialJsonValidator JsonValidator { get; }
        public IGoogleCredentialCache CredentialCache { get; }
        public IGoogleCredentialRetryPolicy RetryPolicy { get; }
        public IGoogleOptionsResolver OptionsResolver { get; }
        public TimeProvider TimeProvider { get; }

        public GoogleCredentialFactoryDependencies(
            ISecretResolver secretResolver,
            IGoogleCredentialFileReader fileReader,
            IGoogleExternalAccountConfigBuilder externalAccountBuilder,
            IGoogleStsEndpointResolver stsResolver,
            IGoogleImpersonationLifetimeValidator lifetimeValidator,
            IGoogleCredentialJsonValidator jsonValidator,
            IGoogleCredentialCache credentialCache,
            IGoogleCredentialRetryPolicy retryPolicy,
            IGoogleOptionsResolver optionsResolver,
            TimeProvider timeProvider)
        {
            ArgumentNullException.ThrowIfNull(secretResolver);
            ArgumentNullException.ThrowIfNull(fileReader);
            ArgumentNullException.ThrowIfNull(externalAccountBuilder);
            ArgumentNullException.ThrowIfNull(stsResolver);
            ArgumentNullException.ThrowIfNull(lifetimeValidator);
            ArgumentNullException.ThrowIfNull(jsonValidator);
            ArgumentNullException.ThrowIfNull(credentialCache);
            ArgumentNullException.ThrowIfNull(retryPolicy);
            ArgumentNullException.ThrowIfNull(optionsResolver);
            ArgumentNullException.ThrowIfNull(timeProvider);

            SecretResolver = secretResolver;
            FileReader = fileReader;
            ExternalAccountBuilder = externalAccountBuilder;
            StsResolver = stsResolver;
            LifetimeValidator = lifetimeValidator;
            JsonValidator = jsonValidator;
            CredentialCache = credentialCache;
            RetryPolicy = retryPolicy;
            OptionsResolver = optionsResolver;
            TimeProvider = timeProvider;

        }

    }


}
