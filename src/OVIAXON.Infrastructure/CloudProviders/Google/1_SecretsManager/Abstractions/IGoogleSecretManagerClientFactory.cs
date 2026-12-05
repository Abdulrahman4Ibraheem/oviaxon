
namespace OVIAXON.Infrastructure.Cloud
{

    internal interface IGoogleSecretManagerClientFactory : IAsyncDisposable
    {
        /// <summary>
        /// Get ready Google 'SecretManagerServiceClient'
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        ValueTask<SecretManagerServiceClient> GetClientAsync(
            string? locationId, 
            CancellationToken cancellationToken);
    }


}
