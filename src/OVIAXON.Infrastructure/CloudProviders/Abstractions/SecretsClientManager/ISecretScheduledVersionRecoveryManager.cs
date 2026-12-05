using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public interface ISecretScheduledVersionRecoveryManager
    {
        Task RestorePendingDestructionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);
    }
}
