
namespace OVIAXON.Infrastructure.Cloud
{

    internal interface ISecretsClientManagerFactory
    {
        CloudProvider Provider { get; }

        /// <summary>Returns the shared, thread-safe manager (created lazily, never per call).</summary>
        ISecretsClientManager Create();

        /// <summary>Optional eager credential/channel initialisation so misconfiguration fails at startup.</summary>
        ValueTask WarmUpAsync(CancellationToken cancellationToken = default);

    }

}
