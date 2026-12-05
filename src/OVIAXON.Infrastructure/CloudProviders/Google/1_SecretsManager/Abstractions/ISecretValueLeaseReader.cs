
namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>Optional capability: read a secret into a pooled buffer that is wiped on dispose.</summary>
    public interface ISecretValueLeaseReader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="versionSelector"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<SecretValueLease> GetSecretValueLeaseAsync(
            SecretId secretId,
            SecretVersionSelector? versionSelector = null,
            CancellationToken cancellationToken = default);

    }


}
