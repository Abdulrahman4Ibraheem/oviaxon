
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public enum SecretDeletionOutcome
    {
        /// <summary>
        /// 
        /// </summary>
        Deleted = 0,
        /// <summary>The secret did not exist (delete is idempotent).</summary>
        NotFound = 1
    }


}
