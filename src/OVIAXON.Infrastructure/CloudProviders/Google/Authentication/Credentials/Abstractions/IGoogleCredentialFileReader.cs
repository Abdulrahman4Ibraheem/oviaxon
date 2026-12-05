
namespace OVIAXON.Infrastructure.Cloud.Google
{

    // =================================================================================================
    // Region: Collaborators — File Reader
    // =================================================================================================

    /// <summary>
    /// Reads Google credential files with full security enforcement.
    /// </summary>
    internal interface IGoogleCredentialFileReader
    { 
        Task<string> ReadServiceAccountFileAsync(
            string? path,
            GoogleCredentialFileSecurityOptions security,
            CancellationToken cancellationToken);
    }

}
