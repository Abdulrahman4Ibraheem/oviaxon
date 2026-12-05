using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public interface ISecretVersionDestructionManager
    {
        Task<SecretVersionMetadata> DestroySecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);

    }

}
