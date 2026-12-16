// ==================================================
// FILE: GoogleSecretsClientManager.Extended.cs
// Optional capabilities Google really supports, exposed through the small interfaces you defined:
//   ISecretValueLeaseReader, IEmptySecretContainerManager, ISecretVersionStateManager,
//   ISecretVersionDestructionManager, ISecretScheduledVersionRecoveryManager.
// ==================================================

namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal sealed partial class GoogleSecretsClientManager
    {
        // ============================================================ POOLED, WIPED READ

        /// <summary>
        /// Reads a secret into a pooled buffer owned by the returned lease. Dispose wipes the buffer
        /// and returns it to the pool (clearArray: true). Prefer this for hot paths that consume the
        /// bytes immediately (e.g. building a credential) instead of retaining them.
        /// Limitation: the gRPC response (a protobuf ByteString) is immutable managed memory that this
        /// code cannot wipe; it stays until the GC collects it.
        /// </summary>
        public async Task<SecretValueLease> GetSecretValueLeaseAsync(
            SecretId secretId,
            SecretVersionSelector? versionSelector = null,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();

            var (response, version) = await AccessCoreAsync(secretId, versionSelector, cancellationToken).ConfigureAwait(false);

            var data = response.Payload?.Data ?? ByteString.Empty;
            var length = data.Length;
            var buffer = ArrayPool<byte>.Shared.Rent(Math.Max(length, 1));

            try
            {
                data.Span.CopyTo(buffer);
                return new SecretValueLease(version, buffer, length); // lease now owns the buffer
            }
            catch
            {
                ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
                throw;
            }
        }

        // ============================================================ EMPTY CONTAINER

        public async Task<SecretMetadata> CreateEmptySecretContainerAsync(
            SecretContainerCreateRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            using var scope = Enter();
            EnsureWritable();

            var target = ParseNewSecretName(request.Name, nameof(request));
            var secret = BuildNewSecret(
                request.Description, request.ContentType, request.Tags,
                request.ExpiresAt, regional: target.LocationId is not null);

            var created = await CreateSecretCoreAsync(target, secret, cancellationToken).ConfigureAwait(false);
            return ToMetadata(created, target.ToResourceName());
        }

        // ============================================================ VERSION STATE

        public async Task<SecretVersionMetadata> EnableSecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();
            EnsureWritable();
            var (target, versionId) = ParseVersion(versionReference, allowLatest: false);
            var resource = target.ToSecretVersionName(versionId);

            var version = await InvokeAsync("EnableSecretVersion", target.LocationId, resource,
                new EnableSecretVersionRequest { Name = resource },
                static (client, r, settings) => client.EnableSecretVersionAsync(r, settings),
                cancellationToken).ConfigureAwait(false);

            return ToVersionMetadata(version, CanonicalId(target));
        }

        public async Task<SecretVersionMetadata> DisableSecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();
            EnsureWritable();
            var (target, versionId) = ParseVersion(versionReference, allowLatest: false);
            var resource = target.ToSecretVersionName(versionId);

            var version = await InvokeAsync("DisableSecretVersion", target.LocationId, resource,
                new DisableSecretVersionRequest { Name = resource },
                static (client, r, settings) => client.DisableSecretVersionAsync(r, settings),
                cancellationToken).ConfigureAwait(false);

            return ToVersionMetadata(version, CanonicalId(target));
        }

        // ============================================================ DESTRUCTION

        /// <summary>
        /// Permanently destroys the version's data (or schedules that, when the secret has a
        /// version-destroy TTL). Only a concrete numeric version is accepted: destroying "latest"
        /// would be ambiguous and dangerous.
        /// </summary>
        public async Task<SecretVersionMetadata> DestroySecretVersionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();
            EnsureWritable();
            var (target, versionId) = ParseVersion(versionReference, allowLatest: false);
            var resource = target.ToSecretVersionName(versionId);

            var version = await InvokeAsync("DestroySecretVersion", target.LocationId, resource,
                new DestroySecretVersionRequest { Name = resource },
                static (client, r, settings) => client.DestroySecretVersionAsync(r, settings),
                cancellationToken).ConfigureAwait(false);

            return ToVersionMetadata(version, CanonicalId(target));
        }

        /// <summary>
        /// Re-enables a version that is still inside its delayed-destroy window. A version that is merely
        /// disabled (not scheduled) or already destroyed is rejected, so this cannot be abused as a generic "enable".
        /// </summary>
        public async Task RestorePendingDestructionAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();
            EnsureWritable();
            var (target, versionId) = ParseVersion(versionReference, allowLatest: false);
            var resource = target.ToSecretVersionName(versionId);

            var current = await InvokeAsync("GetSecretVersion", target.LocationId, resource,
                new GetSecretVersionRequest { Name = resource },
                static (client, r, settings) => client.GetSecretVersionAsync(r, settings),
                cancellationToken).ConfigureAwait(false);

            if (current.State == SecretVersion.Types.State.Destroyed || current.ScheduledDestroyTime is null)
            {
                throw new SecretConflictException(
                    "The version is not pending destruction, so there is nothing to restore.",
                    providerName: ProviderName, resource: resource);
            }

            await InvokeAsync("EnableSecretVersion", target.LocationId, resource,
                new EnableSecretVersionRequest { Name = resource, Etag = current.Etag },
                static (client, r, settings) => client.EnableSecretVersionAsync(r, settings),
                cancellationToken).ConfigureAwait(false);
        }
        

    }

}

