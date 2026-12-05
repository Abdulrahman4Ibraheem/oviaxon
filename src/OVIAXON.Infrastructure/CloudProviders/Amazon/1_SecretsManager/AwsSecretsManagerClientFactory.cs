
namespace OVIAXON.Infrastructure.Cloud.Amazon
{

    internal class AwsSecretsManagerClientFactory
    {

        /// <summary>
        /// Creates a new instance of <see cref="ISecretClient"/> for GoogleCloud SecretReference Manager.
        /// </summary>
        /// <param name="credential">The Amazon credential to use.</param>
        /// <param name="AwsCloudOptions">The AWS Cloud configuration options.</param>
        /// <param name="logger">Logger for diagnostics.</param>
        /// <returns>An initialized <see cref="ISecretClient"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when any required argument is null.</exception>
        /// <exception cref="AwsSecretsManagerClientConfigurationException">Thrown when configuration is invalid.</exception>

        public static ISecretsClient<AwsSecretVersionName> Create(
            AWSCredentials credential,
            IOptions<AwsCloudOptions> awsCloudOptions,
            ILoggerFactory loggerFactory)
        {

            ArgumentNullException.ThrowIfNull(credential);
            ArgumentNullException.ThrowIfNull(awsCloudOptions);
            ArgumentNullException.ThrowIfNull(loggerFactory);
            ArgumentNullException.ThrowIfNull(awsCloudOptions.Value?.SecretsManagerOptions);

            var rootOptions = awsCloudOptions.Value;
            var secretOptions = rootOptions.SecretsManagerOptions;

            var secretClientFactoryLogger = loggerFactory.CreateLogger<AwsSecretsManagerClientFactory>();
            var secretClientLogger = loggerFactory.CreateLogger<AwsSecretsManagerClient>();

            // Validate general and SecretReference Manager options.
            ValidateConfiguration(rootOptions, secretOptions, secretClientFactoryLogger);

            // BuildConnectionString the underlying GoogleCloud SecretReference Manager client.
            var secretClient = BuildSecretManagerServiceClient(credential, secretOptions, rootOptions, secretClientFactoryLogger);

            // Create and return the concrete client adapter.
            return new AwsSecretsManagerClient(secretClient, secretOptions, secretClientLogger);
        }


        private static void ValidateConfiguration(
            AwsCloudOptions rootOptions,
            AwsSecretsManagerOptions secretOptions,
            ILogger logger)
        {
            // Basic enabled checks
            if (!rootOptions.Enabled)
            {
                logger.LogError("GoogleCloud Cloud integration is disabled in configuration.");
                throw new GoogleSecretManagerConfigurationException("GoogleCloud Cloud integration is disabled in configuration.");
            }

            if (!secretOptions.Enabled)
            {
                logger.LogError("GoogleCloud SecretReference Manager is disabled in configuration.");
                throw new GoogleSecretManagerConfigurationException("GoogleCloud SecretReference Manager is disabled in configuration.");
            }

            // Detailed validation using the centralized validator
            var errors = new List<string>();
            AwsOptionsValidator.ValidateSecretManager(secretOptions, rootOptions, errors);

            if (errors.Count > 0)
            {
                var errorMessage = string.Join(System.Environment.NewLine, errors);
                logger.LogError("GoogleCloud SecretReference Manager configuration validation failed:{NewLine}{Errors}", System.Environment.NewLine, errorMessage);
                throw new GoogleSecretManagerConfigurationException(
                    $"GoogleCloud SecretReference Manager configuration validation failed:{System.Environment.NewLine}{errorMessage}");
            }

        }


        private static AmazonSecretsManagerClient BuildSecretManagerServiceClient(
            AWSCredentials credential,
            AwsSecretsManagerOptions secretOptions,
            AwsCloudOptions rootOptions,
            ILogger logger)
        {
            var builder = new AmazonSecretsManagerConfig
            {
                DefaultAWSCredentials = credential
            };

            // Configure custom endpoint if provided
            if (!string.IsNullOrWhiteSpace(secretOptions.Endpoint))
            {
                // The validator already ensures this is safe, but we keep a defensive check
                if (!secretOptions.AllowCustomEndpoint)
                {
                    logger.LogError("A custom GoogleCloud SecretReference Manager endpoint was configured, but custom endpoints are disabled.");
                    throw new GoogleSecretManagerConfigurationException(
                        "A custom GoogleCloud SecretReference Manager endpoint was configured, but custom endpoints are disabled.");
                }

                builder.RegionEndpoint = secretOptions.Endpoint;
                logger.LogInformation("Using custom GoogleCloud SecretReference Manager endpoint: {ServiceEndpointOptions}", secretOptions.Endpoint);
            }

            logger.LogInformation(
                "Building GoogleCloud SecretReference Manager client for project {ManagerProjectId} (location: {ManagerLocation}).",
                secretOptions.ProjectId ?? rootOptions.DefaultsOptions?.ProjectId,
                secretOptions.Location ?? "global");

            return builder.Build();

        }

    }


}
