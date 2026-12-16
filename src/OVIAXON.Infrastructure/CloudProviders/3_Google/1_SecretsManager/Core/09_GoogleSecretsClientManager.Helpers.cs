// ==================================================
// FILE: GoogleSecretsClientManager.Helpers.cs
// Input validation (fail BEFORE any network call), identifier parsing and SDK <-> domain mapping.
// ==================================================

using System.Net.Mime;
using System.Threading.RateLimiting;
using static RESPite.Messages.RespReader;

namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed partial class GoogleSecretsClientManager
    {
        private const int MaxLabels = 64;
        private const int MaxDescriptionLength = 1024;
        private const int MaxContentTypeLength = 127;
        private const int MaxEtagLength = 256;
        private const int MaxFilterLength = 1024;
        private const int MaxPageSize = 25_000;
        private const string VersionsSegment = "/versions/";

        // ─────────────────────────────────────────────────────────────
        // 1. القوائم البيضاء والسوداء (SearchValues) - Hardware SIMD
        // ─────────────────────────────────────────────────────────────

        private static readonly SearchValues<char> LabelChars = SearchValues.Create(
            "abcdefghijklmnopqrstuvwxyz0123456789_-");

        // ------------------------------------------------------------------ identifiers
        
        private GoogleSecretName ParseSecret(SecretId id, string parameterName = nameof(SecretId))
        {
            if (id.IsDefault)
                throw new ArgumentException("Secret id must not be default.", parameterName);
            if (id.Provider != CloudProvider.Google)
                throw new ArgumentException("Secret id belongs to a different provider.", parameterName);

            if (!GoogleSecretNameParser.TryParse(
                    id.Value.AsSpan(), _settings.DefaultProjectId.AsSpan(), _settings.DefaultLocationId.AsSpan(), out var name))
                throw new ArgumentException(
                    "Secret id is not a valid Google Secret Manager resource name.", parameterName);
            EnsureProjectAllowed(name.Value.ProjectId, parameterName);
            return name.Value;
        }

        private GoogleSecretName ParseNewSecretName(string? name, string parameterName)
        {
            if (!GoogleSecretNameParser.TryParse(name.AsSpan(), _settings.DefaultProjectId.AsSpan(), _settings.DefaultLocationId.AsSpan(), out var parsed))
                throw new ArgumentException(
                    "Secret name must be a valid secret id (with DefaultProjectId configured) or a full resource name.",
                    parameterName);
            EnsureProjectAllowed(parsed.Value.ProjectId, parameterName);
            return parsed.Value;
        }

        private GoogleSecretName ParseNewSecretName(ReadOnlySpan<char> name, string parameterName)
        {
            if (!GoogleSecretNameParser.TryParse(name, _settings.DefaultProjectId.AsSpan(), _settings.DefaultLocationId.AsSpan(), out var parsed))
                throw new ArgumentException(
                    "Secret name must be a valid secret id (with DefaultProjectId configured) or a full resource name.",
                    parameterName);

            EnsureProjectAllowed(parsed.Value.ProjectId, parameterName);
            return parsed.Value;
        }

        private (GoogleSecretName Target, string VersionId) ParseVersion(
            SecretVersionReference reference, bool allowLatest)
        {

            var target = ParseSecret(reference.SecretId, nameof(reference));
            var versionId = reference.VersionId.AsSpan();

            var valid = allowLatest
                ? GoogleResourceNameValidators.IsValidSecretVersionOrLatest(versionId)
                : GoogleResourceNameValidators.IsValidSecretVersion(versionId);

            if (!valid)
                throw new ArgumentException(
                    allowLatest ? "Version id must be a positive number or 'latest'." 
                    : "A concrete numeric version id is required (aliases such as 'latest' are not allowed here).",
                    nameof(reference));

            return (target, versionId.ToString());
        }

        private static SecretId CanonicalId(GoogleSecretName target)
            => new(CloudProvider.Google, target.ToResourceName());

        /// <summary>يتحقق من الـ id (بما فيه سياسة المشاريع) ويعيده بصيغته الكاملة. يرمي ArgumentException إن كان غير صالح.</summary>
        internal SecretId Canonicalize(SecretId id)
            => CanonicalId(ParseSecret(id));

        private (string Parent, string? LocationId) ResolveListParent(string? parentOverride)
        {
            if (parentOverride is not null)
            {
                if (!GoogleSecretNameParser.TryParseParent(parentOverride.AsSpan(), out var projectId, out var location))
                    throw new ArgumentException(
                        "Parent must be 'projects/{project}' or 'projects/{project}/locations/{location}'.", nameof(parentOverride));
                EnsureProjectAllowed(projectId, nameof(parentOverride));
                return (parentOverride, location);
            }

            if (_settings.DefaultProjectId is null)
                throw new InvalidOperationException(
                    "GoogleSecretsClientManagerOptions.DefaultProjectId is required when no list parent is supplied.");
            
            EnsureProjectAllowed(_settings.DefaultProjectId, nameof(_settings.DefaultProjectId));

            var defaults = new GoogleSecretName(_settings.DefaultProjectId.AsSpan(), "-".AsSpan(), _settings.DefaultLocationId.AsSpan());
            return (defaults.ToParentResourceName(), _settings.DefaultLocationId);
        }

        private static string? ExtractVersionId(string? versionResourceName)
        {
            if (string.IsNullOrEmpty(versionResourceName))
                return null;

            var span = versionResourceName.AsSpan();
            var index = span.LastIndexOf(VersionsSegment.AsSpan());
            if (index <= 0)
                return null;

            var version = span[(index + VersionsSegment.Length)..];
            return GoogleResourceNameValidators.IsValidSecretVersionOrLatest(version) ? version.ToString() : null;
            
        }

        // ------------------------------------------------------------------ validation

        private static void ValidatePayload(ReadOnlySpan<byte> data, string parameterName)
        {
            if (data.Length > MaxPayloadBytes)
                throw new ArgumentOutOfRangeException(
                    parameterName, $"Google Secret Manager payloads are limited to {MaxPayloadBytes} bytes.");
        }

        private static void ValidateLabels(IReadOnlyDictionary<string, string>? tags, string parameterName)
        {
            if (tags is null) 
                return;

            if (tags.Count > MaxLabels)
                throw new ArgumentException($"A secret can have at most {MaxLabels} labels.", parameterName);

            // 🚀 Enterprise: استخدام Struct Enumerator لتجنب تخصيص الذاكرة (Boxing)
            if (tags is Dictionary<string, string> dict)
            {
                foreach (var (key, value) in dict)
                    ValidateSingleLabel(key, value, parameterName);
            }
            else
            {
                foreach (var (key, value) in tags)
                    ValidateSingleLabel(key, value, parameterName);
            }
        }

        private static void ValidateSingleLabel(string key, string? value, string parameterName)
        {
            var keySpan = key.AsSpan();
            if (keySpan.Length is < 1 or > 63
                || !char.IsAsciiLetterLower(keySpan[0])
                || keySpan.IndexOfAnyExcept(LabelChars) >= 0)
                throw new ArgumentException(
                    "Label keys must be 1-63 characters: lowercase ASCII letter first, then [a-z0-9_-].", parameterName);

            var valueSpan = (value ?? string.Empty).AsSpan();
            if (valueSpan.Length > 63 || valueSpan.IndexOfAnyExcept(LabelChars) >= 0)
                throw new ArgumentException(
                    "Label values must be at most 63 characters of [a-z0-9_-].", parameterName);
        }

        private static void ValidateDescription(string? description, string parameterName)
        {
            if (description is null)
                return;

            if (description.Length > MaxDescriptionLength)
                throw new ArgumentException($"Description exceeds {MaxDescriptionLength} characters.", parameterName);

            // 🚀 استخدام SearchValues (SIMD) بدلاً من foreach لفحص محارف التحكم
            if (description.AsSpan().IsNotSafe())
                throw new ArgumentException("Description contains control characters.", parameterName);
        }

        private static void ValidateContentType(string? contentType, string parameterName)
        {
            if (contentType is null)
                return;

            if (contentType.Length > MaxContentTypeLength || !contentType.AsSpan().IsNotEmptyAndSafe())
                throw new ArgumentException("Invalid content type.", parameterName);
        }

        private static void ValidateEtag(string? etag, string parameterName)
        {
            if (etag is null) 
                return;

            if (etag.Length is 0 or > MaxEtagLength || etag.AsSpan().IsEmptyOrNotSafe())
                throw new ArgumentException("Invalid ETag.", parameterName);
        }

        /// <returns>The effective item cap (int.MaxValue when unlimited).</returns>
        private static int ValidateListLimits(int? pageSize, int? maxItems, string? filter, string parameterName)
        {
            if (pageSize is < 1 or > MaxPageSize)
                throw new ArgumentOutOfRangeException(parameterName, $"PageSize must be 1..{MaxPageSize}.");

            if (maxItems is < 1)
                throw new ArgumentOutOfRangeException(parameterName, "MaxItems must be positive.");

            if (filter is not null
                && (filter.Length > MaxFilterLength || filter.AsSpan().IsEmptyOrNotSafe()))
                throw new ArgumentException("Invalid filter.", parameterName);

            return maxItems ?? int.MaxValue;
        }

        private static string StateFilter(SecretVersionState state) 
            => state switch
        {
            SecretVersionState.Enabled => "state:ENABLED",
            SecretVersionState.Disabled => "state:DISABLED",
            SecretVersionState.Destroyed => "state:DESTROYED",
            _ => throw new ArgumentOutOfRangeException(
                nameof(state),
                state,
                "Only Enabled, Disabled and Destroyed can be used as a server-side state filter.")
        };


        // ------------------------------------------------------------------ project policy
        private static FrozenSet<string> CreateAllowedProjects(GoogleSecretsClientManagerSettings settings)
        {
            return settings.AllowedProjects.Count > 0
                ? settings.AllowedProjects.ToFrozenSet(StringComparer.Ordinal)
                : settings.DefaultProjectId is { } p
                ? new[] { p }.ToFrozenSet(StringComparer.Ordinal)
                : FrozenSet<string>.Empty;
        }

        private static RateLimiter? CreateRateLimiter(GoogleSecretsClientManagerSettings s)
        {
            if (!s.RateLimiterEnabled)
                return null;

            return s.RateLimiterStrategy switch
            {
                GoogleRateLimiterStrategy.SlidingWindow => new SlidingWindowRateLimiter(new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = s.RateLimiterPermitLimit,
                    Window = s.RateLimiterWindow,
                    SegmentsPerWindow = 10,
                    QueueLimit = s.RateLimiterQueueLimit,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    AutoReplenishment = true
                }),
                GoogleRateLimiterStrategy.FixedWindow => new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
                {
                    PermitLimit = s.RateLimiterPermitLimit,
                    Window = s.RateLimiterWindow,
                    QueueLimit = s.RateLimiterQueueLimit,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    AutoReplenishment = true
                }),
                GoogleRateLimiterStrategy.TokenBucket => new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
                {
                    TokenLimit = s.RateLimiterPermitLimit,
                    TokensPerPeriod = s.RateLimiterPermitLimit,
                    ReplenishmentPeriod = s.RateLimiterWindow,
                    QueueLimit = s.RateLimiterQueueLimit,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    AutoReplenishment = true
                }),
                _ => throw new ArgumentOutOfRangeException(nameof(s), s.RateLimiterStrategy, "Unsupported rate limiter strategy.")
            };
        }

        private async ValueTask AcquireRatePermitAsync(string resource, CancellationToken cancellationToken)
        {
            if (_rateLimiter is null)
                return;

            // نوافذ ومعدّلات: لا حاجة لإبقاء الـ lease (لا شيء يُحرَّر)
            using var lease = await _rateLimiter.AcquireAsync(1, cancellationToken).ConfigureAwait(false);
            if (!lease.IsAcquired)
                throw new SecretRateLimitException(
                    "Local rate limit exceeded.",
                    providerName: ProviderName, providerErrorCode: "LocalRateLimited", resource: resource);

        }

        // ------------------------------------------------------------------ SDK object construction

        private Secret BuildNewSecret(
            string? description,
            string? contentType,
            IReadOnlyDictionary<string, string>? tags,
            DateTimeOffset? expiresAt,
            bool regional)
        {

            ValidateLabels(tags, "request");
            ValidateDescription(description, "request");
            ValidateContentType(contentType, "request");

            var secret = new Secret();

            CopyLabels(tags, secret.Labels);
            CopyLabels(_settings.ApplicationLabels, secret.Labels);
            
            // تحقق أن المجموع ≤ 64
            if (secret.Labels.Count > MaxLabels)
                throw new ArgumentException($"Total labels (application + caller) exceed {MaxLabels}.");

            if (!regional)
                secret.Replication = BuildReplication();

            ApplyAnnotation(secret.Annotations, DescriptionAnnotationKey, description);
            ApplyAnnotation(secret.Annotations, ContentTypeAnnotationKey, contentType);

            if (expiresAt is { } expiry)
                secret.ExpireTime = Timestamp.FromDateTimeOffset(expiry.ToUniversalTime());

            return secret;
        }

        private Replication BuildReplication()
        {
            var locations = _settings.ReplicationLocations;
            if (locations is not { Count: > 0 })
                return new Replication { Automatic = new Replication.Types.Automatic() };

            var userManaged = new Replication.Types.UserManaged();
            foreach (var location in locations)
                userManaged.Replicas.Add(new Replication.Types.UserManaged.Types.Replica { Location = location });

            return new Replication { UserManaged = userManaged };
        }

        private static void CopyLabels(IReadOnlyDictionary<string, string>? source, MapField<string, string> target)
        {
            if (source is null) 
                return;

            if (source is Dictionary<string, string> dict)
            {
                foreach (var (key, value) in dict)
                    target[key] = value ?? string.Empty;
            }
            else
            {
                foreach (var (key, value) in source)
                    target[key] = value ?? string.Empty;
            }
        }

        /// <summary>null = leave unchanged, "" = remove, otherwise set.</summary>
        private static void ApplyAnnotation(MapField<string, string> annotations, string key, string? value)
        {
            if (value is null) 
                return;

            if (value.Length == 0)
                annotations.Remove(key);
            else
                annotations[key] = value;
        }

        private void EnsureWritable()
        {
            if (_readOnly)
                throw new SecretAccessDeniedException(
                    "This secrets manager is configured as read-only.",
                    providerName: ProviderName, providerErrorCode: "ReadOnlyMode");
        }

        // ------------------------------------------------------------------ SDK -> domain mapping

        private static SecretMetadata ToMetadata(Secret secret, string canonicalResourceName)
        {
            var span = canonicalResourceName.AsSpan();
            var slash = span.LastIndexOf('/');

            // 🚀 تقليل التخصيصات: استخدام string.Create أو Span للحصول على اسم قصير
            var shortName = slash >= 0 ? span[(slash + 1)..].ToString() : canonicalResourceName;

            return new SecretMetadata
            {
                Id = new SecretId(CloudProvider.Google, canonicalResourceName),
                Name = shortName,
                Description = secret.Annotations.TryGetValue(DescriptionAnnotationKey, out var description) ? description : null,
                ContentType = secret.Annotations.TryGetValue(ContentTypeAnnotationKey, out var contentType) ? contentType : null,
                CreatedAt = secret.CreateTime?.ToDateTimeOffset(),
                ExpiresAt = secret.ExpireTime?.ToDateTimeOffset(),
                ETag = string.IsNullOrEmpty(secret.Etag) ? null : secret.Etag,
                // 🚀 استخدام FrozenDictionary للقراءة السريعة جداً (Zero-Allocation lookups)
                Tags = secret.Labels.Count == 0
                    ? FrozenDictionary<string, string>.Empty
                    : (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(
                        secret.Labels, StringComparer.Ordinal)

            };
        }

        private static SecretVersionMetadata ToVersionMetadata(SecretVersion version, SecretId secretId)
        {
            var versionId = ExtractVersionId(version.Name)
                ?? throw new SecretProviderException(
                    "The provider returned an unexpected version name.", providerName: ProviderName);

            var scheduledDestroyAt = version.ScheduledDestroyTime?.ToDateTimeOffset();

            var state = version.State switch
            {
                SecretVersion.Types.State.Enabled => SecretVersionState.Enabled,
                SecretVersion.Types.State.Disabled => SecretVersionState.Disabled,
                SecretVersion.Types.State.Destroyed => SecretVersionState.Destroyed,
                _ => SecretVersionState.Unknown
            };

            if (scheduledDestroyAt is not null && state != SecretVersionState.Destroyed)
                state = SecretVersionState.ScheduledForDestruction;

            return new SecretVersionMetadata
            {
                Reference = new SecretVersionReference(secretId, versionId),
                State = state,
                CreatedAt = version.CreateTime?.ToDateTimeOffset(),
                ScheduledDestroyAt = scheduledDestroyAt,
                ETag = string.IsNullOrEmpty(version.Etag) ? null : version.Etag
            };
        }
        
    }

}

