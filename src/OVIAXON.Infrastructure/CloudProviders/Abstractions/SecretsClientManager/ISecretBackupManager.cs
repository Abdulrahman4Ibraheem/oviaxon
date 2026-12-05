using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public interface ISecretBackupManager
    {
        Task<ReadOnlyMemory<byte>> BackupSecretAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);


        Task<SecretMetadata> RestoreSecretBackupAsync(
            ReadOnlyMemory<byte> backup,
            CancellationToken cancellationToken = default);

    }

}
