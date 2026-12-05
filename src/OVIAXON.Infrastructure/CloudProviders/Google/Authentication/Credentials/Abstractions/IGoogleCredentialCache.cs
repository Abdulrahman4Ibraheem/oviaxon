
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal interface IGoogleCredentialCache : IDisposable
    {
        Task<GoogleCredential> GetOrCreateAsync(
            string cacheKey,
            Func<CancellationToken, Task<GoogleCredential>> factory,
            CancellationToken cancellationToken);

        void Invalidate(string cacheKey);
        void InvalidateAll();
    }

}
