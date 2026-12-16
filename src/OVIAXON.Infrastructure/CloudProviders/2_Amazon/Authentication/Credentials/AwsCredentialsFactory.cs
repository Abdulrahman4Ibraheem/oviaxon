using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Amazon.Credentials
{

    internal sealed class AwsCredentialFactory
    {
        private readonly ISecretResolver _secretResolver;
        private readonly ILogger<AwsCredentialFactory> _logger;
        
        public AwsCredentialFactory(
            ISecretResolver secretResolver,
            ILogger<AwsCredentialFactory> logger)
        {
            ArgumentNullException.ThrowIfNull(secretResolver);
            ArgumentNullException.ThrowIfNull(logger);

            _secretResolver = secretResolver;
            _logger = logger;
        }

        public async Task<AWSCredentials> CreateCredentialsAsync(
            AwsCloudOptions options,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(options);

            var auth = options.AuthenticationOptions;

            return auth.Source switch
            {
                AwsCredentialSource.DefaultChain
                    => await CreateDefaultChainAsync(cancellationToken),

                AwsCredentialSource.AccessKey
                    => await CreateAccessKeyCredentialsAsync(
                        options,
                        cancellationToken),

                AwsCredentialSource.SharedProfile
                    => CreateProfileCredentials(
                        auth.ProfileOptions),

                AwsCredentialSource.WebIdentityEnvironment
                    => CreateWebIdentityFromEnvironment(),

                AwsCredentialSource.WebIdentityTokenFile
                    => await CreateWebIdentityFromTokenFileAsync(
                        options,
                        cancellationToken),

                AwsCredentialSource.AssumeRole
                    => await CreateAssumeRoleCredentialsAsync(
                        options,
                        cancellationToken),

                AwsCredentialSource.InstanceProfile
                    => CreateInstanceProfileCredentials(),

                _ => throw new NotSupportedException(
                    $"Unsupported AwsCredentialSourceOptions credential source: {auth.Source}.")
            };

        }


        private async Task<AWSCredentials> CreateDefaultChainAsync(
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Initializing AwsCredentialSourceOptions default credential provider chain.");

            cancellationToken.ThrowIfCancellationRequested();

            return await DefaultAWSCredentialsIdentityResolver
                .GetCredentialsAsync()
                .ConfigureAwait(false);
        }


        private async Task<AWSCredentials> CreateAccessKeyCredentialsAsync(
            AwsCloudOptions options,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(options.AuthenticationOptions);
            ArgumentNullException.ThrowIfNull(options.AuthenticationOptions.AccessKeyOptions);
            var accessKeyOptions = options.AuthenticationOptions.AccessKeyOptions;
            if (string.IsNullOrWhiteSpace(accessKeyOptions.AccessKeyId))
                throw new InvalidOperationException(
                    "AwsCredentialSourceOptions AccessKeyId is required when AccessKeyOptions authenticationOptions is selected.");

            if (string.IsNullOrWhiteSpace(accessKeyOptions.SecretAccessKeySecretReference))
                throw new InvalidOperationException(
                    "AwsCredentialSourceOptions SecretAccessKeySecretReference is required when AccessKeyOptions authenticationOptions is selected.");

            cancellationToken.ThrowIfCancellationRequested();

            var accessKeyId = accessKeyOptions.AccessKeyId.Trim();

            var secretAccessKey =
                await _secretResolver.ResolveRequiredAsync(
                    accessKeyOptions.SecretAccessKeySecretReference,
                    cancellationToken)
                .ConfigureAwait(false);

            _logger.LogInformation(
                "Initializing AwsCredentialSourceOptions explicit access-key credentials.");

            if (string.IsNullOrWhiteSpace(accessKeyOptions.SessionTokenSecretReference))
            {
                return new BasicAWSCredentials(
                    accessKeyId,
                    secretAccessKey);
            }

            var sessionToken =
                await _secretResolver.ResolveRequiredAsync(
                    accessKeyOptions.SessionTokenSecretReference,
                    cancellationToken)
                .ConfigureAwait(false);

            return new SessionAWSCredentials(
                accessKeyId,
                secretAccessKey,
                sessionToken);

        }


        private AWSCredentials CreateProfileCredentials(
            AwsProfileOptions profileOptions)
        {
            ArgumentNullException.ThrowIfNull(profileOptions);

            if (string.IsNullOrWhiteSpace(profileOptions.ProfileName))
                throw new InvalidOperationException(
                    "AwsCredentialSourceOptions ProfileName is required when SharedProfile authenticationOptions is selected.");

            var profileName = profileOptions.ProfileName.Trim();

            _logger.LogInformation(
                "Initializing AwsCredentialSourceOptions profile credentials for profile {ProfileName}.",
                profileName);

            CredentialProfileStoreChain chain =
                string.IsNullOrWhiteSpace(profileOptions.ProfilesLocation)
                    ? new CredentialProfileStoreChain()
                    : new CredentialProfileStoreChain(
                        profileOptions.ProfilesLocation.Trim());

            if (chain.TryGetAWSCredentials(
                    profileName,
                    out var credentials))
            {
                return credentials;
            }

            throw new InvalidOperationException(
                $"AwsCredentialSourceOptions profile '{profileName}' could not be resolved.");

        }


        private AWSCredentials CreateWebIdentityFromEnvironment()
        {
            _logger.LogInformation(
                "Initializing AwsCredentialSourceOptions Web Identity credentials from environment variables.");

            return AssumeRoleWithWebIdentityCredentials
                .FromEnvironmentVariables();
        }


        private async Task<AWSCredentials> CreateWebIdentityFromTokenFileAsync(
            AwsCloudOptions options,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(options.AuthenticationOptions);
            ArgumentNullException.ThrowIfNull(options.AuthenticationOptions.WebIdentityOptions);
            var webIdentityOptions = options.AuthenticationOptions.WebIdentityOptions
                ?? throw new InvalidOperationException($"{options.AuthenticationOptions.WebIdentityOptions} must be not null");

            if (string.IsNullOrWhiteSpace(webIdentityOptions.TokenFilePath))
                throw new InvalidOperationException(
                    "WebIdentityOptions.TokenFilePath is required.");

            if (string.IsNullOrWhiteSpace(webIdentityOptions.RoleArn))
                throw new InvalidOperationException(
                    "WebIdentityOptions.RoleArn is required.");

            cancellationToken.ThrowIfCancellationRequested();

            var tokenFilePath = webIdentityOptions.TokenFilePath.Trim();
            var roleArn = webIdentityOptions.RoleArn.Trim();

            if (webIdentityOptions.RequireAbsoluteTokenFilePath &&
                !Path.IsPathFullyQualified(tokenFilePath))
            {
                throw new InvalidOperationException(
                    "AwsCredentialSourceOptions Web Identity token file path must be absolute.");
            }

            if (webIdentityOptions.ValidateTokenFileExists &&
                !File.Exists(tokenFilePath))
            {
                throw new FileNotFoundException(
                    "AwsCredentialSourceOptions Web Identity token file was not found.",
                    tokenFilePath);
            }

            var roleSessionName = NormalizeRoleSessionName(
                webIdentityOptions.RoleSessionName);

            var proxySettings = await BuildWebProxyAsync(
                options.ProxyOptions,
                cancellationToken).ConfigureAwait(false);

            var sdkOptions =
                new AssumeRoleWithWebIdentityCredentialsOptions
                {
                    DurationSeconds = webIdentityOptions.DurationSeconds,
                    Policy = NormalizeOptional(webIdentityOptions.SessionPolicyJson),
                    ProviderId = NormalizeOptional(webIdentityOptions.ProviderId),
                    PolicyArns = webIdentityOptions.SessionPolicyArns.Count == 0
                        ? null
                        : webIdentityOptions.SessionPolicyArns
                            .Where(static x => !string.IsNullOrWhiteSpace(x))
                            .Select(static x => x.Trim())
                            .ToList(),
                    ProxySettings = proxySettings
                };


            _logger.LogInformation(
                "Initializing AwsCredentialSourceOptions Web Identity credentials for roleOptions {RoleArn}.",
                roleArn);

            return new AssumeRoleWithWebIdentityCredentials(
                tokenFilePath,
                roleArn,
                roleSessionName,
                sdkOptions);

        }


        private async Task<AWSCredentials> CreateAssumeRoleCredentialsAsync(
            AwsCloudOptions options,
            CancellationToken cancellationToken)
        {

            ArgumentNullException.ThrowIfNull(options.AuthenticationOptions);
            ArgumentNullException.ThrowIfNull(options.AuthenticationOptions.ProfileOptions);
            ArgumentNullException.ThrowIfNull(options.AuthenticationOptions.RoleOptions);
            var authenticationOptions = options.AuthenticationOptions;
            var profileOptions = authenticationOptions.ProfileOptions;
            var roleOptions = authenticationOptions.RoleOptions;

            if (string.IsNullOrWhiteSpace(roleOptions.RoleArn))
                throw new InvalidOperationException(
                    "RoleOptions.RoleArn is required when AssumeRole authenticationOptions is selected.");

            var roleArn = roleOptions.RoleArn.Trim();

            var roleSessionName =
                NormalizeRoleSessionName(roleOptions.RoleSessionName);

            AWSCredentials sourceCredentials;

            if (!string.IsNullOrWhiteSpace(roleOptions.SourceProfile))
            {
                sourceCredentials = CreateProfileCredentials(
                    new AwsProfileOptions
                    {
                        Enabled = true,
                        ProfileName = roleOptions.SourceProfile,
                        ProfilesLocation = profileOptions.ProfilesLocation,
                        UseSharedConfigFile = profileOptions.UseSharedConfigFile,
                        UseSharedCredentialsFile = profileOptions.UseSharedCredentialsFile
                    });
            }
            else
            {
                sourceCredentials =
                    await CreateDefaultChainAsync(
                        cancellationToken)
                    .ConfigureAwait(false);
            }

            var proxySettings = await BuildWebProxyAsync(
            options.ProxyOptions,
            cancellationToken).ConfigureAwait(false);


            var sdkOptions =
                new AssumeRoleAWSCredentialsOptions
                {
                    DurationSeconds = roleOptions.DurationSeconds,
                    ExternalId = NormalizeOptional(roleOptions.ExternalId),
                    Policy = NormalizeOptional(roleOptions.SessionPolicyJson),
                    ProxySettings = proxySettings
                };

            _logger.LogInformation(
                "Initializing AwsCredentialSourceOptions AssumeRole credentials for roleOptions {RoleArn}.",
                roleArn);

            return new AssumeRoleAWSCredentials(
                sourceCredentials,
                roleArn,
                roleSessionName,
                sdkOptions);

        }


        private AWSCredentials CreateInstanceProfileCredentials()
        {
            _logger.LogInformation(
                "Initializing AwsCredentialSourceOptions EC2 Instance ProfileOptions credentials.");

            return new InstanceProfileAWSCredentials();
        }


        private static string NormalizeRoleSessionName(
            string? sessionName)
        {
            if (string.IsNullOrWhiteSpace(sessionName))
            {
                return $"MyEnterpriseApp-{Environment.ProcessId}";
            }

            var value = sessionName.Trim();

            if (value.Length is < 2 or > 64)
            {
                throw new InvalidOperationException(
                    "AwsCredentialSourceOptions RoleSessionName must contain between 2 and 64 characters.");
            }

            return value;
        }


        private static string? NormalizeOptional(
            string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }


        private async Task<WebProxy?> BuildWebProxyAsync(
            AwsProxyOptions options,
            CancellationToken cancellationToken)
        {
            if (!options.Enabled)
                return null;

            if (string.IsNullOrWhiteSpace(options.Host))
                throw new InvalidOperationException(
                    "AwsCredentialSourceOptions ProxyOptions.Host is required when proxy is enabled.");

            WebProxy proxy;

            var host = options.Host.Trim();

            proxy = options.Port is > 0
                ? new WebProxy(
                    new UriBuilder(
                        Uri.UriSchemeHttp,
                        host,
                        options.Port.Value).Uri)
                : new WebProxy(
                    new UriBuilder(
                        Uri.UriSchemeHttp,
                        host).Uri);

            proxy.BypassProxyOnLocal = options.BypassOnLocal;

            if (!string.IsNullOrWhiteSpace(options.Username))
            {
                if (string.IsNullOrWhiteSpace(options.PasswordSecretReference))
                    throw new InvalidOperationException(
                        "ProxyOptions.PasswordSecretReference is required when proxy username is specified.");

                var password =
                    await _secretResolver.ResolveRequiredAsync(
                        options.PasswordSecretReference,
                        cancellationToken)
                    .ConfigureAwait(false);

                proxy.Credentials =
                    new System.Net.NetworkCredential(
                        options.Username.Trim(),
                        password);
            }

            return proxy;
        }



    }


}
