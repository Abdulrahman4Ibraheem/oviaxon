using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISecretVersionStageManager
    {
        /// <summary>
        /// 
        /// </summary>
        Task MoveVersionStageAsync(
            SecretId secretId,
            string stage,
            string? sourceVersionId,
            string? destinationVersionId,
            CancellationToken cancellationToken = default);
    }

}
