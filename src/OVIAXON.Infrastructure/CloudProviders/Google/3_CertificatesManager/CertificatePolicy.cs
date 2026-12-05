
namespace OVIAXON.Infrastructure.Cloud.Google
{

    // Assumes the domain contracts already exist:
    // ICloudResourceName, ISecretsCloudResourceName, IKeysCloudResourceName,
    // ICertificatesCloudResourceName, ISecretsClient<T>, IKeysClient<T>,
    // ICertificatesClient<T>, ISecretsClientFactory, SecretResult, KeyResult,
    // CertificateResult, SecretProperties, KeyProperties, CertificateProperties,
    // SecretProviderException, SecretProviderKind and CloudProvider.
    //
    // This file adds the Google implementations plus explicit runtime options.
    // Explicit options are used instead of guessing fields from the omitted GoogleCloudOptions.



    // =================================================================================================
    // RUNTIME OPTIONS
    // =================================================================================================

    public sealed record CertificatePolicy
    {
        public string? Description { get; init; }
        public string? Scope { get; init; }
        public IReadOnlyList<string> Domains { get; init; } = Array.Empty<string>();
        public IReadOnlyList<string> DnsAuthorizations { get; init; } = Array.Empty<string>();
        public string? IssuanceConfigResourceName { get; init; }
        public bool SelfManaged { get; init; }
        public string? PemCertificate { get; init; }
        public string? PemPrivateKey { get; init; }
        public IReadOnlyDictionary<string, string>? Labels { get; init; }
        public bool WaitForCompletion { get; init; } = true;
        public TimeSpan? PollDelay { get; init; }
        public TimeSpan? PollTimeout { get; init; }
    }


}
