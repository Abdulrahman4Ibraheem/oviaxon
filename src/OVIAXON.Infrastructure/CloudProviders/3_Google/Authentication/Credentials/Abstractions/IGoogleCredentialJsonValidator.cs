
namespace OVIAXON.Infrastructure.Cloud.Google
{

    // =================================================================================================
    // Region: Collaborators — Credential JSON Validator
    // =================================================================================================

    internal interface IGoogleCredentialJsonValidator
    {
        void Validate(
            string json,
            string expectedType,
            IReadOnlyList<string> requiredFields,
            GoogleCredentialKind credentialKind);
    }

}
