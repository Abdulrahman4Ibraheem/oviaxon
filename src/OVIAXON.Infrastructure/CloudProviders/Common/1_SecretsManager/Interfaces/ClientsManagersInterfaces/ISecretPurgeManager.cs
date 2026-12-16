using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public interface ISecretPurgeManager
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task PurgeDeletedSecretAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);

    }

}
