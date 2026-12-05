namespace OVIAXON.Infrastructure.Security.Secrets
{

    public interface ISecretReferenceProvider
    { 
        string Scheme { get; }

        ValueTask<string?> ResolveAsync(
            SecretReference reference,
            CancellationToken cancellationToken = default);
    }

}
