using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISecretRecoveryManager
    {
        /// <summary>
        /// 
        /// </summary>
        Task RecoverDeletedSecretAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);

    }

}
