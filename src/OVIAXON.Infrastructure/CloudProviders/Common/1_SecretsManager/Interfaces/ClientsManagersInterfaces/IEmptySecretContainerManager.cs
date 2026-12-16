using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public interface IEmptySecretContainerManager
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<SecretMetadata> CreateEmptySecretContainerAsync(
            SecretContainerCreateRequest request,
            CancellationToken cancellationToken = default);
    }

}
