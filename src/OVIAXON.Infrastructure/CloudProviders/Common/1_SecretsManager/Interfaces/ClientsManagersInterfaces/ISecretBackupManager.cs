using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public interface ISecretBackupManager
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<ReadOnlyMemory<byte>> BackupSecretAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="backup"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<SecretMetadata> RestoreSecretBackupAsync(
            ReadOnlyMemory<byte> backup,
            CancellationToken cancellationToken = default);

    }

}
