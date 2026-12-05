
namespace OVIAXON.Infrastructure.Cloud.Google
{

    /// <summary>Why a credential file was rejected. Stable values: safe to use as a metric/log dimension.</summary>
    internal enum GoogleCredentialFileFailure
    {
        PathRequired = 0,
        InvalidPath,
        NotAbsolute,
        DirectoryTraversal,
        NotInAllowedDirectory,
        SymbolicLink,
        NotRegularFile,
        NotReadOnly,
        TooLarge,
        InsecurePermissions,
        CannotInspect,
        CannotRead,
        ChangedDuringRead,
        Empty,
        InvalidEncoding,
        InvalidJson,
        InvalidServiceAccountContent
    }


}
