using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISecretVersionStateManager
    {
        /// <summary>
        /// 
        /// </summary>
        Task<SecretVersionMetadata> EnableSecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        Task<SecretVersionMetadata> DisableSecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);

    }
}
