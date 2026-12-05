using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public interface IEmptySecretContainerManager
    {
        Task<SecretMetadata> CreateEmptySecretContainerAsync(
            SecretContainerCreateRequest request,
            CancellationToken cancellationToken = default);
    }

}
