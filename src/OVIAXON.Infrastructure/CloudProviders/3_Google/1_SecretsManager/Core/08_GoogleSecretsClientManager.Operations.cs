// ==================================================
// FILE: GoogleSecretsClientManager.Operations.cs
// The ten ISecretsClientManager operations.
// ==================================================


using SixLabors.ImageSharp.Drawing;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal sealed partial class GoogleSecretsClientManager : ISecretsClientManager
    {
        // ============================================================ CREATE

        /// <summary>
        /// Google needs two RPCs (CreateSecret, then AddSecretVersion) which are NOT atomic.
        /// If the second fails we delete the secret we just created (using an independent timeout so a
        /// cancelled caller cannot leave an orphan). If that cleanup also fails a
        /// <see cref="SecretProvisioningException"/> names the orphan. A secret that already existed is
        /// never touched: AlreadyExists is raised by the first call, before any cleanup is possible.
        /// </summary>
        public async Task<SecretMetadata> CreateSecretAsync(
            SecretCreateRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            using var scope = Enter();
            EnsureWritable();

            var target = ParseNewSecretName(request.Name, nameof(request));
            ValidatePayload(request.InitialValue.Span, nameof(request));

            var secret = BuildNewSecret(
                request.Description, request.ContentType, request.Tags,
                expiresAt: null, regional: target.LocationId is not null);

            var created = await CreateSecretCoreAsync(target, secret, cancellationToken).ConfigureAwait(false);

            try
            {
                await AddVersionCoreAsync(target, request.InitialValue, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                var resource = target.ToResourceName();
                if (await TryDeleteOrphanAsync(target).ConfigureAwait(false))
                {
                    LogCreateRolledBack(resource);
                    throw; // nothing is left behind: surface the original failure
                }

                throw new SecretProvisioningException(
                    "The secret was created but its initial value could not be stored, and the automatic cleanup failed. " +
                    "Delete or populate the secret manually.",
                    ex, ProviderName, resource: resource);
            }

            return ToMetadata(created, target.ToResourceName());
        }


        private Task<Secret> CreateSecretCoreAsync(
            GoogleSecretName target, Secret secret, CancellationToken cancellationToken)
        {
            var request = new Google_Cloud_SecretManager_V1_CreateSecretRequest
            {
                Parent = target.ToParentResourceName(),
                SecretId = target.SecretId,
                Secret = secret
            };

            return InvokeAsync("CreateSecret", target.LocationId, target.ToResourceName(), request,
                static (client, r, settings) => client.CreateSecretAsync(r, settings), cancellationToken);
        }


        private Task<SecretVersion> AddVersionCoreAsync(
            GoogleSecretName target, ReadOnlyMemory<byte> value, CancellationToken cancellationToken)
        {
            var span = value.Span;
            ValidatePayload(span, nameof(value));

            // CRC32C travels with the payload so the server rejects data corrupted in transit.
            var request = new AddSecretVersionRequest
            {
                Parent = target.ToResourceName(),
                Payload = new SecretPayload
                {
                    Data = ByteString.CopyFrom(span),
                    DataCrc32C = Crc32C.Compute(span)
                }
            };

            return InvokeAsync("AddSecretVersion", target.LocationId, target.ToResourceName(), request,
                static (client, r, settings) => client.AddSecretVersionAsync(r, settings), cancellationToken);
        }


        private async Task<bool> TryDeleteOrphanAsync(GoogleSecretName target)
        {
            using var cleanupCts = new CancellationTokenSource(_settings.CleanupTimeout);
            try
            {
                await DeleteCoreAsync(target, etag: null, cleanupCts.Token).ConfigureAwait(false);
                return true;
            }
            catch (SecretNotFoundException)
            {
                return true; // already gone
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                LogCleanupFailed(ex, target.ToResourceName());
                return false;
            }
        }

        // ============================================================ RETRIEVAL

        public async Task<SecretMetadata> GetSecretMetadataAsync(
            SecretId secretId,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();
            var target = ParseSecret(secretId);
            var resource = target.ToResourceName();

            var secret = await GetSecretCoreAsync(
                target,
                cancellationToken).ConfigureAwait(false);

            return ToMetadata(secret, resource);
        }

        /// <summary>
        /// Selector semantics on Google: null / Current / Latest => the "latest" alias (latest ENABLED
        /// version); ById => that numeric version; ByStage => the secret's version alias of that name.
        /// The returned Version always carries the CONCRETE resolved version number.
        /// Payload bytes are verified with CRC32C when the server supplies a checksum.
        /// </summary>
        public async Task<SecretValueResult> GetSecretValueAsync(
            SecretId secretId,
            SecretVersionSelector? versionSelector = null,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();
            return await ReadValueCoreAsync(secretId, versionSelector, cancellationToken).ConfigureAwait(false);
        }


        /// <summary>
        /// Reads many secrets with bounded parallelism. A failure of one item never fails the batch:
        /// each item carries its own success/failure. Caller cancellation aborts the whole batch.
        /// </summary>
        public async Task<SecretBatchReadResult> GetSecretValuesAsync(
            IReadOnlyCollection<SecretValueRequest> requests,
            SecretBatchReadOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(requests);
            using var scope = Enter();

            if (requests.Count == 0)
                return new SecretBatchReadResult(Array.Empty<SecretBatchItemResult>());
            if (requests.Count > _settings.MaxBatchSize)
                throw new ArgumentOutOfRangeException(nameof(requests),
                    $"A batch may contain at most {_settings.MaxBatchSize} requests.");

            options ??= new SecretBatchReadOptions();
            if (options.MaxDegreeOfParallelism is < 1 or > 64)
                throw new ArgumentOutOfRangeException(nameof(options), "MaxDegreeOfParallelism must be 1..64.");

            var parallelism = Math.Min(options.MaxDegreeOfParallelism, _settings.MaxBatchConcurrency);

            // 1) snapshot + null check + dedupe (طلب مطابق => RPC واحد)
            var items = new SecretValueRequest[requests.Count];
            var index = 0;
            foreach (var request in requests)
                items[index++] = request ?? throw new ArgumentException("The batch contains a null request.", nameof(requests));

            var slotOf = new Dictionary<(SecretId, SecretVersionSelector?), int>();
            var unique = new List<SecretValueRequest>(items.Length);
            var map = new int[items.Length];
            for (var i = 0; i < items.Length; i++)
            {
                var key = (items[i].SecretId, items[i].Selector);
                if (!slotOf.TryGetValue(key, out var slot))
                {
                    slot = unique.Count;
                    slotOf[key] = slot;
                    unique.Add(items[i]);
                }
                map[i] = slot;
            }

            // 2) القراءة المتوازية
            var uniqueResults = new SecretBatchItemResult?[unique.Count];
            try
            {
                await Parallel.ForEachAsync(
                    Enumerable.Range(0, unique.Count),
                    new ParallelOptions { MaxDegreeOfParallelism = parallelism, CancellationToken = cancellationToken },
                    async (i, ct) =>
                    {
                        var request = unique[i];
                        try
                        {
                            var value = await ReadValueCoreAsync(request.SecretId, request.Selector, ct).ConfigureAwait(false);
                            uniqueResults[i] = SecretBatchItemResult.Success(request, value);
                        }
                        catch (OperationCanceledException) when (ct.IsCancellationRequested)
                        {
                            throw; // إلغاء المستدعي أو FailFast: يوقف الدفعة
                        }
                        catch (Exception ex) when (ex is not OutOfMemoryException)
                        {
                            var providerEx = AsProviderException(ex);
                            uniqueResults[i] = SecretBatchItemResult.Failure(request, providerEx);
                            if (options.FailFast)
                                throw providerEx; // يلغي الباقي ويُرمى للمستدعي
                        }
                    }).ConfigureAwait(false);
            }
            catch
            {
                // لا نترك أسرارًا مقروءة في الذاكرة إذا فشلت الدفعة كلها
                foreach (var r in uniqueResults)
                    if (r?.Value is { } v)
                        SecretBatchReadResult.ZeroValue(v.Value);
                throw;
            }

            // 3) إعادة بناء النتائج بترتيب الطلبات (نسخة مستقلة للمكرر)
            var final = new SecretBatchItemResult[items.Length];
            var used = new bool[unique.Count];
            var succeeded = 0;
            for (var i = 0; i < items.Length; i++)
            {
                var shared = uniqueResults[map[i]]!;
                if (!used[map[i]])
                {
                    used[map[i]] = true;
                    final[i] = shared;
                }
                else
                {
                    final[i] = shared.IsSuccess
                        ? SecretBatchItemResult.Success(items[i], shared.Value! with { Value = shared.Value!.Value.ToArray() })
                        : SecretBatchItemResult.Failure(items[i], shared.Error!);
                }
                if (final[i].IsSuccess) succeeded++;
            }

            LogBatchCompleted(items.Length, unique.Count, succeeded, items.Length - succeeded);
            return new SecretBatchReadResult(final);
        }


        /// <summary>Shared by the single read and the batch read (callers already hold an operation scope).</summary>
        internal async Task<SecretValueResult> ReadValueCoreAsync(
            SecretId secretId,
            SecretVersionSelector? selector,
            CancellationToken cancellationToken)
        {
            var (response, version) = await AccessCoreAsync(secretId, selector, cancellationToken).ConfigureAwait(false);

            // One exact-size copy. Deliberately NOT a pooled array: a pooled buffer inside a returned
            // record could be recycled while the caller (or a cache) still holds it.
            // Use GetSecretValueLeaseAsync when you want pooled + wiped memory.
            var data = response.Payload?.Data;
            var bytes = data is { Length: > 0 } ? data.Span.ToArray() : Array.Empty<byte>();

            return new SecretValueResult
            {
                SecretId = version.SecretId,
                Version = version,
                Value = bytes
            };
        }

        private async Task<(AccessSecretVersionResponse Response, SecretVersionReference Version)> AccessCoreAsync(
            SecretId secretId,
            SecretVersionSelector? selector,
            CancellationToken cancellationToken)
        {
            var target = ParseSecret(secretId);
            var requested = TryResolveVersionSync(selector, out var v)
                ? v
                : await ResolveStageAsync(target, ((SecretVersionSelector.ByStage)selector!).Stage, cancellationToken)
                .ConfigureAwait(false);

            var resource = target.ToSecretVersionName(requested);

            var response = await InvokeAsync("AccessSecretVersion", target.LocationId, resource,
                new AccessSecretVersionRequest { Name = resource },
                static (client, r, settings) => client.AccessSecretVersionAsync(r, settings),
                cancellationToken).ConfigureAwait(false);

            VerifyChecksum(response, resource);

            var resolved = ExtractVersionId(response.Name)
                ?? (requested != GoogleSecretVersionAliases.Latest
                    ? requested
                    : throw new SecretProviderException(
                        "The provider returned an unexpected version name.", providerName: ProviderName, resource: resource));

            return (response, new SecretVersionReference(CanonicalId(target), resolved));
        }

        
        private async Task<string> ResolveStageAsync(
            GoogleSecretName target, string stage, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(stage) || !GoogleSecretVersionNameParser.IsValidAlias(stage))
                throw new ArgumentException("Stage must be 1-63 characters of letters, digits, '-' or '_'.", nameof(stage));
            
            if (stage == GoogleSecretVersionAliases.Latest)
                return GoogleSecretVersionAliases.Latest;

            var resource = target.ToResourceName();
            var secret = await GetSecretCoreAsync(
                target,
                cancellationToken).ConfigureAwait(false);

            if (secret.VersionAliases.TryGetValue(stage, out var version) && version > 0)
                return version.ToString(CultureInfo.InvariantCulture);

            throw new SecretVersionNotFoundException(
                "The requested version alias is not defined on this secret.",
                providerName: ProviderName, resource: resource);
        }

        private void VerifyChecksum(AccessSecretVersionResponse response, string resource)
        {
            if (!_settings.VerifyPayloadChecksum)
                return;

            var payload = response.Payload;
            if (payload is null || !payload.HasDataCrc32C)
                return;

            var actual = Crc32C.Compute(payload.Data.Span);
            if ((long)actual != payload.DataCrc32C)
            {
                throw new SecretIntegrityException(
                    "The secret payload failed CRC32C verification; it was corrupted in transit. Retry the read.",
                    providerName: ProviderName, providerErrorCode: "ChecksumMismatch", resource: resource);
            }
        }

        // ============================================================ VERSIONS

        /// <summary>
        /// Google offers neither idempotency tokens nor version-level metadata on AddSecretVersion.
        /// Rather than silently ignoring them (a caller relying on idempotency could create duplicates),
        /// supplying them is rejected.
        /// </summary>
        public async Task<SecretVersionMetadata> AddSecretVersionAsync(
            SecretId secretId,
            ReadOnlyMemory<byte> secretValue,
            SecretVersionCreateOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();
            EnsureWritable();

            if (options?.IdempotencyToken is not null)
                throw new SecretCapabilityNotSupportedException(
                    "Google Secret Manager does not support idempotency tokens when adding a version.",
                    providerName: ProviderName);

            if (options?.Metadata is { Count: > 0 })
                throw new SecretCapabilityNotSupportedException(
                    "Google Secret Manager does not support metadata on secret versions.",
                    providerName: ProviderName);

            var target = ParseSecret(secretId);
            var version = await AddVersionCoreAsync(target, secretValue, cancellationToken).ConfigureAwait(false);
            return ToVersionMetadata(version, CanonicalId(target));
        }

        public async Task<SecretVersionMetadata> GetSecretVersionMetadataAsync(
            SecretVersionReference versionReference,
            CancellationToken cancellationToken = default)
        {
            using var scope = Enter();
            var (target, versionId) = ParseVersion(versionReference, allowLatest: true);
            var resource = target.ToSecretVersionName(versionId);

            var version = await InvokeAsync("GetSecretVersion", target.LocationId, resource,
                new GetSecretVersionRequest { Name = resource },
                static (client, r, settings) => client.GetSecretVersionAsync(r, settings),
                cancellationToken).ConfigureAwait(false);

            return ToVersionMetadata(version, CanonicalId(target));
        }

        // ============================================================ METADATA UPDATE

        /// <summary>
        /// Semantics: Tags null = untouched, empty = clear all, otherwise REPLACE the label set.
        /// ExpiresAt sets the expiry, RemoveExpiration clears it (both at once is rejected).
        /// Description ("" clears, null untouched) lives in an annotation, and annotations can only be
        /// replaced as a whole map, so it is a read-modify-write guarded by the secret's ETag:
        /// with a caller ETag it is attempted once; without one it retries on conflict.
        /// </summary>
        public async Task<SecretMetadata> UpdateSecretMetadataAsync(
            SecretId secretId,
            SecretMetadataUpdate update,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(update);
            using var scope = Enter();
            EnsureWritable();

            var target = ParseSecret(secretId);
            var resource = target.ToResourceName();

            if (update.ExpiresAt is not null && update.RemoveExpiration)
                throw new ArgumentException("ExpiresAt and RemoveExpiration are mutually exclusive.", nameof(update));

            ValidateLabels(update.Tags, nameof(update));
            ValidateDescription(update.Description, nameof(update));
            ValidateContentType(update.ContentType, nameof(update));
            ValidateEtag(update.ETag, nameof(update));

            var changesLabels = update.Tags is not null;
            var changesExpiry = update.ExpiresAt is not null || update.RemoveExpiration;
            var changesAnnotations = update.Description is not null || update.ContentType is not null;

            
            if (!changesLabels && !changesExpiry && !changesAnnotations)
                return await GetSecretMetadataAsync(secretId, cancellationToken).ConfigureAwait(false);

            var attempts = changesAnnotations && update.ETag is null ? 1 + _settings.MaxConflictRetries : 1;

            for (var attempt = 1; ; attempt++)
            {
                var patch = new Secret();
                var mask = new FieldMask();
                string? etag = update.ETag;

                if (changesAnnotations)
                {
                    var current = await GetSecretCoreAsync(
                        target,
                        cancellationToken).ConfigureAwait(false);

                    foreach (var annotation in current.Annotations)
                        patch.Annotations[annotation.Key] = annotation.Value;

                    ApplyAnnotation(patch.Annotations, DescriptionAnnotationKey, update.Description);
                    ApplyAnnotation(patch.Annotations, ContentTypeAnnotationKey, update.ContentType);
                    mask.Paths.Add("annotations");
                    etag ??= current.Etag;
                }

                if (changesLabels)
                {
                    CopyLabels(update.Tags, patch.Labels);
                    CopyLabels(_settings.ApplicationLabels, patch.Labels);   // بعد المستدعي: لا يستطيع تجاوزها
                    if (patch.Labels.Count > MaxLabels)
                        throw new ArgumentException($"Total labels exceed {MaxLabels}.", nameof(update));
                    mask.Paths.Add("labels");
                }
                

                if (changesExpiry)
                {
                    if (update.ExpiresAt is { } expiresAt)
                        patch.ExpireTime = Timestamp.FromDateTimeOffset(expiresAt.ToUniversalTime());
                    mask.Paths.Add("expire_time");
                }

                patch.Name = resource;
                if (!string.IsNullOrEmpty(etag))
                    patch.Etag = etag;

                try
                {
                    var updated = await InvokeAsync("UpdateSecret", target.LocationId, resource,
                        new Google_Cloud_SecretManager_V1_UpdateSecretRequest { Secret = patch, UpdateMask = mask },
                        static (client, r, settings) => client.UpdateSecretAsync(r, settings),
                        cancellationToken).ConfigureAwait(false);

                    return ToMetadata(updated, resource);
                }
                catch (SecretConflictException) when (attempt < attempts)
                {
                    // Someone else changed the secret between our read and write: re-read and retry.
                    await Task.Delay(Random.Shared.Next(10, 60) * attempt, cancellationToken).ConfigureAwait(false);
                }

            }

        }

        // ============================================================ DELETE

        /// <summary>
        /// Deleting a Google secret is IRREVERSIBLE (no soft-delete). Therefore Recoverable is rejected
        /// instead of being silently downgraded to a permanent delete, and the caller must choose
        /// Permanent explicitly. Deleting a missing secret returns Outcome = NotFound.
        /// </summary>
        public async Task<SecretDeletionResult> DeleteSecretAsync(
            SecretId secretId,
            SecretDeleteOptions options,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(options);
            using var scope = Enter();
            EnsureWritable();

            if (options.Mode == SecretDeletionMode.Recoverable)
                throw new SecretCapabilityNotSupportedException(
                    "Google Secret Manager has no recoverable secret deletion. Use SecretDeletionMode.Permanent explicitly.",
                    providerName: ProviderName);

            if (options.Mode != SecretDeletionMode.Permanent)
                throw new ArgumentOutOfRangeException(nameof(options), options.Mode, "Unknown deletion mode.");

            if (options.RecoveryWindow is not null)
                throw new ArgumentException("RecoveryWindow is meaningless for a permanent deletion.", nameof(options));

            ValidateEtag(options.ETag, nameof(options));

            var target = ParseSecret(secretId);
            var outcome = SecretDeletionOutcome.Deleted;

            try
            {
                await DeleteCoreAsync(target, options.ETag, cancellationToken).ConfigureAwait(false);
            }
            catch (SecretNotFoundException)
            {
                outcome = SecretDeletionOutcome.NotFound;
            }

            return new SecretDeletionResult
            {
                SecretId = CanonicalId(target),
                Mode = options.Mode,
                Outcome = outcome
            };
        }

        private Task<bool> DeleteCoreAsync(
            GoogleSecretName target, string? etag, CancellationToken cancellationToken)
        {
            var request = new Google_Cloud_SecretManager_V1_DeleteSecretRequest { Name = target.ToResourceName() };
            if (!string.IsNullOrEmpty(etag))
                request.Etag = etag;

            return InvokeAsync("DeleteSecret", target.LocationId, request.Name, request,
                static async (client, r, settings) =>
                {
                    await client.DeleteSecretAsync(r, settings).ConfigureAwait(false);
                    return true;
                },
                cancellationToken);
        }

        // ============================================================ LISTING

        /// <summary>
        /// Lazy, paged enumeration: only one page is in memory at a time. The concurrency slot is held
        /// only while a page is being fetched, never while the consumer processes an item.
        /// </summary>
        public async IAsyncEnumerable<SecretMetadata> ListSecretsAsync(
            SecretListOptions? options = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            using var scope = Enter();

            var (parent, locationId) = ResolveListParent(options?.Parent);
            var maxItems = ValidateListLimits(options?.PageSize, options?.MaxItems, options?.Filter, nameof(options));

            var request = new Google_Cloud_SecretManager_V1_ListSecretsRequest { Parent = parent };

            if (options?.PageSize is { } pageSize)
                request.PageSize = Math.Min(pageSize, maxItems);
            else if (maxItems != int.MaxValue)
                request.PageSize = Math.Min(maxItems, MaxPageSize);

            if (!string.IsNullOrWhiteSpace(options?.Filter))
                request.Filter = options.Filter;

            var client = await AcquireClientAsync(
                locationId,
                cancellationToken).ConfigureAwait(false);

            var paged = client.ListSecretsAsync(
                request, BuildCallSettings(cancellationToken)).AsRawResponses();

            await foreach (var secret in EnumeratePagesAsync(
                paged,
                static p => p.Secrets,
                "ListSecrets",
                parent,
                maxItems,
                cancellationToken).ConfigureAwait(false))
            {
                var slash = secret.Name.LastIndexOf('/');
                var shortName = slash >= 0 ? secret.Name[(slash + 1)..] : secret.Name;
                yield return ToMetadata(secret, $"{parent}/secrets/{shortName}"); // نفس شكل بقية العمليات

            }

        }


        public async IAsyncEnumerable<SecretVersionMetadata> ListSecretVersionsAsync(
            SecretId secretId,
            SecretVersionListOptions? options = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            using var scope = Enter();

            var target = ParseSecret(secretId);
            var parent = target.ToResourceName();
            var canonicalId = CanonicalId(target);

            if (options?.State is not null && !string.IsNullOrWhiteSpace(options.Filter))
                throw new ArgumentException("State and Filter cannot be combined.", nameof(options));

            var maxItems = ValidateListLimits(options?.PageSize, options?.MaxItems, options?.Filter, nameof(options));

            var request = new ListSecretVersionsRequest { Parent = parent };
            if (options?.PageSize is { } pageSize)
                request.PageSize = Math.Min(pageSize, maxItems);
            else if (maxItems != int.MaxValue)
                request.PageSize = Math.Min(maxItems, MaxPageSize);

            if (options?.State is { } state)
                request.Filter = StateFilter(state);
            else if (!string.IsNullOrWhiteSpace(options?.Filter))
                request.Filter = options.Filter;

            var client = await AcquireClientAsync(target.LocationId, cancellationToken).ConfigureAwait(false);
            var paged = client.ListSecretVersionsAsync(request, BuildCallSettings(cancellationToken)).AsRawResponses();
            await foreach (var version in EnumeratePagesAsync(
                paged,
                static p => p.Versions,
                "ListSecretVersions",
                parent,
                maxItems,
                cancellationToken).ConfigureAwait(false))
            {
                yield return ToVersionMetadata(version, canonicalId);
            }

        }


        private async IAsyncEnumerable<TItem> EnumeratePagesAsync<TPage, TItem>(
            IAsyncEnumerable<TPage> pages,
            Func<TPage, IEnumerable<TItem>> selectItems,
            string operation,
            string resource,
            int maxItems,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            await using var enumerator = pages.GetAsyncEnumerator(cancellationToken);
            var yielded = 0;

            while (true)
            {
                bool hasNext;
                TPage page = default!;
                var outcome = GoogleSecretsTelemetry.Outcome.Failure;
                var started = Stopwatch.GetTimestamp();

                await WaitForSlotAsync(resource, cancellationToken).ConfigureAwait(false);
                try
                {
                    hasNext = await enumerator.MoveNextAsync().ConfigureAwait(false);
                    if (hasNext) page = enumerator.Current;
                    outcome = GoogleSecretsTelemetry.Outcome.Success;
                }
                catch (RpcException ex) when (cancellationToken.IsCancellationRequested && ex.StatusCode == StatusCode.Cancelled)
                {
                    outcome = GoogleSecretsTelemetry.Outcome.Canceled;
                    throw new OperationCanceledException(cancellationToken);
                }
                catch (RpcException ex)
                {
                    outcome = ex.StatusCode == StatusCode.DeadlineExceeded
                        ? GoogleSecretsTelemetry.Outcome.Timeout : GoogleSecretsTelemetry.Outcome.Failure;
                    LogOperationFailed(ex, operation, ex.StatusCode);
                    throw MapRpcException(ex, operation, resource);
                }
                catch (OperationCanceledException)
                {
                    outcome = GoogleSecretsTelemetry.Outcome.Canceled;
                    throw;
                }
                finally
                {
                    _gate.Release();
                    GoogleSecretsTelemetry.Record(operation, outcome, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
                }

                if (!hasNext)
                    yield break;

                foreach (var item in selectItems(page))   // خارج الـ gate
                {
                    yield return item;
                    if (++yielded >= maxItems)
                        yield break;
                }
            }
        }


        private Task<Secret> GetSecretCoreAsync(GoogleSecretName target, CancellationToken cancellationToken)
        {
            var resource = target.ToResourceName();
            return InvokeAsync("GetSecret", target.LocationId, resource,
                new GetSecretRequest { Name = resource },
                static (client, r, settings) => client.GetSecretAsync(r, settings),
                cancellationToken);
        }

        private async ValueTask WaitForSlotAsync(string resource, CancellationToken cancellationToken)
        {
            await AcquireRatePermitAsync(resource, cancellationToken).ConfigureAwait(false);
            if (!await _gate.WaitAsync(_settings.MaxQueueWait, cancellationToken).ConfigureAwait(false))
            {
                throw new SecretRateLimitException(
                    "Too many concurrent Secret Manager requests; the local limiter is saturated.",
                    providerName: ProviderName, providerErrorCode: "LocalLimiterSaturated", resource: resource);
            }
        }

        private static bool TryResolveVersionSync(SecretVersionSelector? selector, out string version)
        {
            switch (selector)
            {
                case null:
                case SecretVersionSelector.Current:
                case SecretVersionSelector.Latest:
                    version = GoogleSecretVersionAliases.Latest;
                    return true;
                case SecretVersionSelector.ById byId:
                    if (!GoogleResourceNameValidators.IsValidSecretVersion(byId.VersionId))
                        throw new ArgumentException("Version id must be a positive number or 'latest'.", nameof(selector));
                    version = byId.VersionId;
                    return true;
                case SecretVersionSelector.ByStage:
                    version = null!;
                    return false;
                default:
                    throw new ArgumentException("Unsupported version selector.", nameof(selector));
            }
        }

    }

}

