using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISecretVersionDestructionManager
    {
        /// <summary>
        /// 
        /// </summary>
        Task<SecretVersionMetadata> DestroySecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);

    }

}
