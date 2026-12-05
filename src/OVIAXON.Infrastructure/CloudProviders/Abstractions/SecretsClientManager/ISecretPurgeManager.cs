using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public interface ISecretPurgeManager
    {
        Task PurgeDeletedSecretAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default);

    }

}
