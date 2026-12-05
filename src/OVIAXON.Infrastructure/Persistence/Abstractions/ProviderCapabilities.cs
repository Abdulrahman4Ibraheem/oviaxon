
namespace OVIAXON.Infrastructure.Persistence
{
    [Flags]
    public enum ProviderCapabilities
    {
        None = 0,
        Pooling = 1 << 0,
        Failover = 1 << 1,
        LoadBalancing = 1 << 2,
        Multiplexing = 1 << 3,
        IntegratedSecurity = 1 << 4,
        ClientSideEncryption = 1 << 5,
        StatementCaching = 1 << 6,
        ProxyAuthentication = 1 << 7,
        ReadReplicaRouting = 1 << 8,
        DistributedTransactions = 1 << 9,
    }

}
