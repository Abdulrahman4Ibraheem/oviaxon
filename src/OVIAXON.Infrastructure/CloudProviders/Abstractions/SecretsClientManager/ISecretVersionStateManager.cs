using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public interface ISecretVersionStateManager
    {
        Task<SecretVersionMetadata> EnableSecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);


        Task<SecretVersionMetadata> DisableSecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default);
    }
}
