
namespace OVIAXON.Infrastructure.Cloud.Amazon
{

    public class AwsKeysManagerClient : IKeysClient<AwsKmsKeyName>, IDisposable
    {
        private readonly AmazonKeyManagementServiceClient _keysClient;
        private readonly AwsKeysManagerOptions _keysManagerOptions;
        private readonly ILogger<AwsKeysManagerClient> _logger;
        private bool _disposed;















        public void Dispose()
        {
            if (_disposed)
                return;
            _keysClient?.Dispose();
            _disposed = true;
        }

    }


}