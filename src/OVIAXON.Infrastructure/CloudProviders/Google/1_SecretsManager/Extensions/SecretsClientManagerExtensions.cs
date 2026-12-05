
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class SecretsClientManagerExtensions
    {
        /// <returns>true إذا أُنشئ السر في هذه العملية.</returns>
        public static async Task<bool> UpsertSecretValueAsync(
            this ISecretsClientManager manager,
            SecretId secretId,
            ReadOnlyMemory<byte> value,
            SecretCreateRequest? createTemplate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await manager.AddSecretVersionAsync(secretId, value, cancellationToken: cancellationToken).ConfigureAwait(false);
                return false;
            }
            catch (SecretNotFoundException)
            {
                try
                {
                    await manager.CreateSecretAsync(
                        (createTemplate ?? new SecretCreateRequest { Name = secretId.Value, InitialValue = value })
                            with
                        { Name = secretId.Value, InitialValue = value },
                        cancellationToken).ConfigureAwait(false);
                    return true;
                }
                catch (SecretConflictException) // سباق: أنشأه غيرنا للتو
                {
                    await manager.AddSecretVersionAsync(secretId, value, cancellationToken: cancellationToken).ConfigureAwait(false);
                    return false;
                }
            }
        }
    }
}
