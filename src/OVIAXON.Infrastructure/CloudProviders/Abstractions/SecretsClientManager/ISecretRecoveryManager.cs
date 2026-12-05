using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public interface ISecretRecoveryManager
    {
        Task RecoverDeletedSecretAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);

    }

}
