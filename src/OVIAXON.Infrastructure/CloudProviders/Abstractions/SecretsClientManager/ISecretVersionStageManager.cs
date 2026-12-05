using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public interface ISecretVersionStageManager
    {
        Task MoveVersionStageAsync(
            SecretId secretId,
            string stage,
            string? sourceVersionId,
            string? destinationVersionId,
            CancellationToken cancellationToken = default);
    }

}
