using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public interface ISecretScheduledVersionRecoveryManager
    {
        /// <summary>
        /// 
        /// </summary>
        Task RestorePendingDestructionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);
    }
}
