using OVIAXON.Infrastructure.Cloud.Secrets;

namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// Resolves a secret reference into its plaintext value.
    /// The reference itself is configuration; the returned string is the secret.
    /// Implementations must never log the resolved secret value.
    /// </summary>
    public interface ISecretResolver
    {
        ValueTask<string> ResolveRequiredAsync(
            string reference,
            CancellationToken cancellationToken = default);

        ValueTask<string?> ResolveAsync(
            string reference,
            CancellationToken cancellationToken = default);


    }

}
