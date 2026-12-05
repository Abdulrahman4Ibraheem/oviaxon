
using Microsoft.VisualBasic;
using Polly.CircuitBreaker;

namespace OVIAXON.Infrastructure.Persistence
{



    /// <summary>
    /// Thread-safe singleton factory (per Microsoft guidance: implementations must be thread-safe or immutable
    /// [reference:2]). Each call returns a NEW connection; connection pooling is handled by ADO.NET.
    /// </summary>
    
    internal sealed class DbConnectionFactory : IDbConnectionFactory, IDisposable
    {
        private readonly IOptionsMonitor<DatabaseOptions> _optionsMonitor;
        private readonly ISecretResolver _secretResolver;
        private readonly ISecretCacheInvalidator? _secretCacheInvalidator;
        private readonly DbConnectionResilienceOptions _resilience;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<DbConnectionFactory> _logger;

        private readonly IConnectionStringBuilderFactory<SqlServerOptions, SqlConnectionStringBuilder> _sqlServerFactory;
        private readonly IValidateOptions<SqlServerOptions> _sqlServerValidator;

        private readonly IConnectionStringBuilderFactory<PostgreSqlOptions, NpgsqlConnectionStringBuilder> _postgreSqlFactory;
        private readonly IValidateOptions<PostgreSqlOptions> _postgreSqlValidator;

        private readonly IConnectionStringBuilderFactory<OracleOptions, OracleConnectionStringBuilder> _oracleFactory;
        private readonly IValidateOptions<OracleOptions> _oracleValidator;

        private readonly IConnectionStringBuilderFactory<MySqlOptions, MySqlConnectionStringBuilder> _mySqlFactory;
        private readonly IValidateOptions<MySqlOptions> _mySqlValidator;

        private readonly IConnectionStringBuilderFactory<SqliteOptions, SqliteConnectionStringBuilder> _sqliteFactory;
        private readonly IValidateOptions<SqliteOptions> _sqliteValidator;

        private readonly CancellationTokenSource _lifetime = new();
        private readonly IDisposable? _changeSubscription;
        private readonly ConcurrentDictionary<DatabaseEngine, ResiliencePipeline> _openPipelines = new();
        private readonly ConcurrentDictionary<DatabaseEngine, long> _lastCredentialRefresh = new();
        private readonly long _connectionStringTtl;          // in TimeProvider timestamp units (long.MaxValue = never)
        private readonly long _credentialRefreshMinInterval; // in TimeProvider timestamp units

        // Replaced atomically on configuration change. A build that started before the change can only
        // write into the OLD snapshot, so it can never poison the cache with a stale connection string.
        private ConnectionStringCache _cache = new();
        private int _disposed;

        public DbConnectionFactory(
            IOptionsMonitor<DatabaseOptions> optionsMonitor,
            ISecretResolver secretResolver,
            IConnectionStringBuilderFactory<SqlServerOptions, SqlConnectionStringBuilder> sqlServerFactory,
            IConnectionStringBuilderFactory<PostgreSqlOptions, NpgsqlConnectionStringBuilder> postgreSqlFactory,
            IConnectionStringBuilderFactory<OracleOptions, OracleConnectionStringBuilder> oracleFactory,
            IConnectionStringBuilderFactory<MySqlOptions, MySqlConnectionStringBuilder> mySqlFactory,
            IConnectionStringBuilderFactory<SqliteOptions, SqliteConnectionStringBuilder> sqliteFactory,
            IValidateOptions<SqlServerOptions> sqlServerValidator,
            IValidateOptions<PostgreSqlOptions> postgreSqlValidator,
            IValidateOptions<OracleOptions> oracleValidator,
            IValidateOptions<MySqlOptions> mySqlValidator,
            IValidateOptions<SqliteOptions> sqliteValidator,
            ILogger<DbConnectionFactory> logger,
            IOptions<DbConnectionResilienceOptions> resilienceOptions,
            TimeProvider timeProvider,
            ISecretCacheInvalidator? secretCacheInvalidator = null)
        {
            ArgumentNullException.ThrowIfNull(optionsMonitor);
            ArgumentNullException.ThrowIfNull(secretResolver);

            ArgumentNullException.ThrowIfNull(sqlServerFactory);
            ArgumentNullException.ThrowIfNull(postgreSqlFactory);
            ArgumentNullException.ThrowIfNull(oracleFactory);
            ArgumentNullException.ThrowIfNull(mySqlFactory);
            ArgumentNullException.ThrowIfNull(sqliteFactory);

            ArgumentNullException.ThrowIfNull(sqlServerValidator);
            ArgumentNullException.ThrowIfNull(postgreSqlValidator);
            ArgumentNullException.ThrowIfNull(oracleValidator);
            ArgumentNullException.ThrowIfNull(mySqlValidator);
            ArgumentNullException.ThrowIfNull(sqliteValidator);

            ArgumentNullException.ThrowIfNull(logger);
            ArgumentNullException.ThrowIfNull(resilienceOptions);
            ArgumentNullException.ThrowIfNull(timeProvider);

            _optionsMonitor = optionsMonitor;
            _optionsMonitor.CurrentValue.Validate();
            _secretResolver = secretResolver;
            _secretCacheInvalidator = secretCacheInvalidator;

            _sqlServerFactory = sqlServerFactory;
            _sqlServerValidator = sqlServerValidator;
            _postgreSqlFactory = postgreSqlFactory;
            _postgreSqlValidator = postgreSqlValidator;
            _oracleFactory = oracleFactory;
            _oracleValidator = oracleValidator;
            _mySqlFactory = mySqlFactory;
            _mySqlValidator = mySqlValidator;
            _sqliteFactory = sqliteFactory;
            _sqliteValidator = sqliteValidator;

            _logger = logger;
            _timeProvider = timeProvider;

            _resilience = resilienceOptions.Value;
            if (!_resilience.IsValid(out var optionsError))
                throw new InvalidOperationException(optionsError);

            _connectionStringTtl = _resilience.ConnectionStringCacheDuration > TimeSpan.Zero
                ? ToTimestampUnits(_resilience.ConnectionStringCacheDuration)
                : long.MaxValue;
            _credentialRefreshMinInterval = ToTimestampUnits(_resilience.CredentialRefreshMinInterval);

            _changeSubscription = _optionsMonitor.OnChange(_ =>
            {
                Interlocked.Exchange(ref _cache, new ConnectionStringCache());
                _logger.LogInformation("Database configuration changed; connection string cache invalidated.");
            });
        }

        public DatabaseEngine Engine => _optionsMonitor.CurrentValue.ActiveDbEngineProvider;

        // ══════════════════════════════════════════════════════════════════════════
        // ASYNC PATH
        // ══════════════════════════════════════════════════════════════════════════

        public Task<DbConnection> CreateAndOpenConnectionAsync(
            CancellationToken cancellationToken = default)
            => CreateAndOpenConnectionAsync(engine: null, cancellationToken);

        public async Task<DbConnection> CreateAndOpenConnectionAsync(
            DatabaseEngine? engine,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            var selectedEngine = engine ?? Engine;
            var options = _optionsMonitor.CurrentValue; // one snapshot for the whole call

            var connectionString = await GetConnectionStringAsync(
                selectedEngine, cancellationToken).ConfigureAwait(false);

            DbConnection connection;

            try
            {
                connection = await OpenAsync(selectedEngine, connectionString, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (DbFailureClassifier.IsAuthenticationFailure(ex))
            {
                // The password may have been rotated: retry once, only if a fresh secret really differs.
                var refreshed = await TryRefreshCredentialsAsync(
                    selectedEngine, options, connectionString, cancellationToken).ConfigureAwait(false);

                if (refreshed is null)
                    throw;

                _logger.LogWarning(
                    "Authentication failed for {Engine}; retrying once with a refreshed credential.", selectedEngine);

                connection = await OpenAsync(selectedEngine, refreshed, cancellationToken).ConfigureAwait(false);
            }

            if (selectedEngine == DatabaseEngine.Sqlite && connection is SqliteConnection sqliteConn)
            {
                try
                {
                    SqlitePragmaInitializer.InitializeDatabase(
                        sqliteConn,
                        options.SqliteOptions.PragmaOptions,
                        false);

                    SqlitePragmaInitializer.InitializeConnection(
                        sqliteConn,
                        options.SqliteOptions.PragmaOptions);
                }
                catch
                {
                    await connection.DisposeAsync().ConfigureAwait(false);
                    throw;
                }
            }

            return connection;
        }

        public Task<string> GetConnectionStringAsync(
            DatabaseEngine? engine = null,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            var selectedEngine = engine ?? Engine;
            var cache = Volatile.Read(ref _cache);

            while (true)
            {
                if (cache.Entries.TryGetValue(selectedEngine, out var existing))
                {
                    if (!existing.IsExpired(_timeProvider.GetTimestamp()))
                    {
                        // Hot path: an already-completed Task is returned as-is (zero allocation).
                        return existing.Value.IsCompleted
                            ? existing.Value
                            : existing.Value.WaitAsync(cancellationToken);
                    }

                    // Expired: remove exactly this entry, then loop to build a new one (single-flight).
                    cache.Entries.TryRemove(new KeyValuePair<DatabaseEngine, CacheEntry>(selectedEngine, existing));
                    continue;
                }

                var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
                var entry = new CacheEntry(tcs.Task);

                if (!cache.Entries.TryAdd(selectedEngine, entry))
                    continue; // another caller registered first: loop and follow it

                _ = BuildAsync(cache, selectedEngine, entry, tcs);

                // The shared build is not tied to this caller's token; only this caller's wait is.
                return tcs.Task.WaitAsync(cancellationToken);
            }
        }

        // Never throws: every outcome is delivered through the TaskCompletionSource.
        private async Task BuildAsync(
            ConnectionStringCache cache,
            DatabaseEngine engine,
            CacheEntry entry,
            TaskCompletionSource<string> tcs)
        {
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
                cts.CancelAfter(_resilience.ConnectionStringBuildTimeout);

                var connectionString = await GetConnectionStringCoreAsync(
                    engine,
                    _optionsMonitor.CurrentValue,
                    cts.Token).ConfigureAwait(false);

                entry.SetExpiry(_connectionStringTtl == long.MaxValue
                    ? long.MaxValue
                    : _timeProvider.GetTimestamp() + _connectionStringTtl);

                tcs.TrySetResult(connectionString);
            }
            catch (Exception ex)
            {
                // Never keep a failed build: the next caller must retry.
                cache.Entries.TryRemove(new KeyValuePair<DatabaseEngine, CacheEntry>(engine, entry));

                if (ex is OperationCanceledException)
                {
                    tcs.TrySetException(_lifetime.IsCancellationRequested
                        ? new ObjectDisposedException(nameof(DbConnectionFactory))
                        : new TimeoutException(
                            $"Building the connection string for '{engine}' timed out after {_resilience.ConnectionStringBuildTimeout}.",
                            ex));
                }
                else
                {
                    tcs.TrySetException(ex);
                }

                _ = tcs.Task.Exception; // mark as observed
            }
        }

        // ══════════════════════════════════════════════════════════════════════════
        // OPEN (resilient, per engine)
        // ══════════════════════════════════════════════════════════════════════════

        private readonly record struct OpenState(DatabaseEngine Engine, string ConnectionString);

        private ValueTask<DbConnection> OpenAsync(
            DatabaseEngine engine,
            string connectionString,
            CancellationToken cancellationToken)
        {
            // SQLite is a local file: retry/circuit-breaker only add latency there.
            if (!_resilience.Enabled || engine == DatabaseEngine.Sqlite)
                return OpenOnceAsync(engine, connectionString, cancellationToken);

            var pipeline = _openPipelines.GetOrAdd(engine, static (e, self) => self.BuildOpenPipeline(e), this);

            // State-passing overload + static lambda: no closure allocation on the hot path.
            return pipeline.ExecuteAsync<DbConnection, OpenState>(
                static (state, token) => OpenOnceAsync(state.Engine, state.ConnectionString, token),
                new OpenState(engine, connectionString),
                cancellationToken);
        }

        // A NEW connection object per attempt: a half-failed connection is never reused.
        private static async ValueTask<DbConnection> OpenOnceAsync(
            DatabaseEngine engine,
            string connectionString,
            CancellationToken cancellationToken)
        {
            var connection = CreateConnection(engine, connectionString);

            try
            {
                await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
                return connection;
            }
            catch
            {
                await connection.DisposeAsync().ConfigureAwait(false);
                throw;
            }
        }

        // Order (outermost first):  total timeout -> retry -> circuit breaker -> per-attempt timeout.
        // An open circuit throws BrokenCircuitException, which is not transient, so retry does not hammer it.
        private ResiliencePipeline BuildOpenPipeline(DatabaseEngine engine)
        {
            var o = _resilience;

            var builder = new ResiliencePipelineBuilder { TimeProvider = _timeProvider };

            builder.AddTimeout(new TimeoutStrategyOptions { Timeout = o.TotalTimeout });

            if (o.MaxRetryAttempts > 0)
            {
                builder.AddRetry(new RetryStrategyOptions
                {
                    ShouldHandle = static args => new ValueTask<bool>(
                        args.Outcome.Exception is { } ex && DbFailureClassifier.IsTransient(ex)),
                    MaxRetryAttempts = o.MaxRetryAttempts,
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    Delay = o.RetryBaseDelay,
                    MaxDelay = o.RetryMaxDelay,
                    OnRetry = args =>
                    {
                        _logger.LogWarning(
                            args.Outcome.Exception,
                            "Transient failure opening a {Engine} connection. Retrying in {Delay}ms (attempt {Attempt}).",
                            engine, (int)args.RetryDelay.TotalMilliseconds, args.AttemptNumber + 1);
                        return default;
                    }
                });
            }

            builder.AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                ShouldHandle = static args => new ValueTask<bool>(
                    args.Outcome.Exception is { } ex && DbFailureClassifier.IsTransient(ex)),
                FailureRatio = o.BreakerFailureRatio,
                MinimumThroughput = o.BreakerMinimumThroughput,
                SamplingDuration = o.BreakerSamplingDuration,
                BreakDuration = o.BreakerDuration,
                OnOpened = args =>
                {
                    _logger.LogError(
                        args.Outcome.Exception,
                        "Circuit breaker opened for {Engine} connections for {BreakDuration}.",
                        engine, args.BreakDuration);
                    return default;
                },
                OnClosed = _ =>
                {
                    _logger.LogInformation("Circuit breaker closed for {Engine} connections.", engine);
                    return default;
                }
            });

            builder.AddTimeout(new TimeoutStrategyOptions { Timeout = o.AttemptTimeout });

            return builder.Build();
        }

        // ══════════════════════════════════════════════════════════════════════════
        // CREDENTIAL ROTATION
        // ══════════════════════════════════════════════════════════════════════════

        private async Task<string?> TryRefreshCredentialsAsync(
            DatabaseEngine engine,
            DatabaseOptions options,
            string failedConnectionString,
            CancellationToken cancellationToken)
        {
            if (_secretCacheInvalidator is null)
                return null;

            var reference = GetSecretReference(options, engine);
            if (string.IsNullOrWhiteSpace(reference.Resource))
                return null;

            // Throttle: a wrong password must not turn into a stream of login attempts (account lock-out).
            var now = _timeProvider.GetTimestamp();
            if (_lastCredentialRefresh.TryGetValue(engine, out var last) &&
                now - last < _credentialRefreshMinInterval)
                return null;

            _lastCredentialRefresh[engine] = now;

            _secretCacheInvalidator.Invalidate(reference.Resource);
            Volatile.Read(ref _cache).Entries.TryRemove(engine, out _);

            var fresh = await GetConnectionStringAsync(engine, cancellationToken).ConfigureAwait(false);

            // Same string => the secret did not change => a second attempt is pointless (and risky).
            return string.Equals(fresh, failedConnectionString, StringComparison.Ordinal) ? null : fresh;
        }

        private static SecretReference GetSecretReference(DatabaseOptions options, DatabaseEngine engine) => engine switch
        {
            DatabaseEngine.SqlServer => options.SqlServerOptions.SecretReference,
            DatabaseEngine.PostgreSql => options.PostgreSqlOptions.SecretReference,
            DatabaseEngine.Oracle => options.OracleOptions.SecretReference,
            DatabaseEngine.MySql => options.MySqlOptions.SecretReference,
            DatabaseEngine.Sqlite => options.SqliteOptions.SecretReference,
            _ => default
        };

        // ══════════════════════════════════════════════════════════════════════════
        // CORE DISPATCH (single place to add a provider)
        // ══════════════════════════════════════════════════════════════════════════

        private async Task<string> GetConnectionStringCoreAsync(
            DatabaseEngine engine,
            DatabaseOptions options,
            CancellationToken cancellationToken)
        {
            var connectionString = engine switch
            {
                DatabaseEngine.SqlServer => await GetSqlServerConnectionStringAsync(
                    options.SqlServerOptions,
                    cancellationToken).ConfigureAwait(false),

                DatabaseEngine.PostgreSql => await GetPostgreSqlConnectionStringAsync(
                    options.PostgreSqlOptions,
                    cancellationToken).ConfigureAwait(false),

                DatabaseEngine.Oracle => await GetOracleConnectionStringAsync(
                    options.OracleOptions,
                    cancellationToken).ConfigureAwait(false),

                DatabaseEngine.MySql => await GetMySqlConnectionStringAsync(
                    options.MySqlOptions,
                    cancellationToken).ConfigureAwait(false),

                DatabaseEngine.Sqlite => await GetSqliteConnectionStringAsync(
                    options.SqliteOptions,
                    cancellationToken).ConfigureAwait(false),

                _ => throw new NotSupportedException($"Database engine '{engine}' is not supported.")
            };

            return ConnectionStringProviderGuard.EnsureProviderMatch(connectionString, engine);
        }

        private static DbConnection CreateConnection(DatabaseEngine engine, string connectionString)
            => engine switch
            {
                DatabaseEngine.SqlServer => new SqlConnection(connectionString),
                DatabaseEngine.PostgreSql => new NpgsqlConnection(connectionString),
                DatabaseEngine.Oracle => new OracleConnection(connectionString),
                DatabaseEngine.MySql => new MySqlConnection(connectionString),
                DatabaseEngine.Sqlite => new SqliteConnection(connectionString),
                _ => throw new NotSupportedException($"Database engine '{engine}' is not supported.")
            };

        // ══════════════════════════════════════════════════════════════════════════
        // PER-PROVIDER METHODS
        // ══════════════════════════════════════════════════════════════════════════

        private async Task<string> GetSqlServerConnectionStringAsync(
            SqlServerOptions o, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(o);
            EnsureValid(_sqlServerValidator, o, nameof(SqlServerOptions));

            var builder = _sqlServerFactory.BuildBuilder(o);

            builder.Password = await ApplySecretAsync(
                o.SecretReference,
                cancellationToken).ConfigureAwait(false);

            // PersistSecurityInfo defaults to false: the driver strips the password after open.
            return builder.ConnectionString;
        }

        private async Task<string> GetPostgreSqlConnectionStringAsync(
            PostgreSqlOptions o, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(o);
            EnsureValid(_postgreSqlValidator, o, nameof(PostgreSqlOptions));

            var builder = _postgreSqlFactory.BuildBuilder(o);

            builder.Password = await ApplySecretAsync(
                o.SecretReference,
                cancellationToken).ConfigureAwait(false);

            return builder.ConnectionString;
        }

        private async Task<string> GetOracleConnectionStringAsync(
            OracleOptions o, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(o);
            EnsureValid(_oracleValidator, o, nameof(OracleOptions));

            var builder = _oracleFactory.BuildBuilder(o);

            builder.Password = await ApplySecretAsync(
                o.SecretReference,
                cancellationToken).ConfigureAwait(false);

            return builder.ConnectionString;
        }

        private async Task<string> GetMySqlConnectionStringAsync(
            MySqlOptions o, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(o);
            EnsureValid(_mySqlValidator, o, nameof(MySqlOptions));

            var builder = _mySqlFactory.BuildBuilder(o);

            builder.Password = await ApplySecretAsync(
                o.SecretReference,
                cancellationToken).ConfigureAwait(false);

            return builder.ConnectionString;
        }

        private async Task<string> GetSqliteConnectionStringAsync(
            SqliteOptions o, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(o);
            EnsureValid(_sqliteValidator, o, nameof(SqliteOptions));

            var builder = _sqliteFactory.BuildBuilder(o);

            // A plain SQLite file has no password. Resolve one only when a secret reference is configured
            // (encrypted SQLite / SQLCipher), instead of failing for every unencrypted database.
            if (!string.IsNullOrWhiteSpace(o.SecretReference.Resource))
            {
                builder.Password = await ApplySecretAsync(
                    o.SecretReference,
                    cancellationToken).ConfigureAwait(false);
            }

            return builder.ConnectionString;
        }

        // ══════════════════════════════════════════════════════════════════════════
        // HELPERS
        // ══════════════════════════════════════════════════════════════════════════

        private static void EnsureValid<TOptions>(
            IValidateOptions<TOptions> validator, TOptions options, string name) where TOptions : class
        {
            var result = validator.Validate(null, options);
            if (result.Failed)
                throw new ArgumentException(
                    $"Invalid {name}: {string.Join("; ", result.Failures)}", name);
        }

        private async Task<string> ApplySecretAsync(
            SecretReference secretReference,
            CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secretReference.Resource);

            var value = await _secretResolver.ResolveRequiredAsync(
                secretReference.Resource, cancellationToken).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(value))
                throw new SecretResolutionException(
                    $"Secret reference '{secretReference}' resolved to an empty value.");

            return value;
        }

        private long ToTimestampUnits(TimeSpan span) =>
            (long)(span.TotalSeconds * _timeProvider.TimestampFrequency);

        private void ThrowIfDisposed() =>
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) == 1, this);

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1)
                return;

            _changeSubscription?.Dispose();

            try
            {
                _lifetime.Cancel(); // releases callers still waiting on a connection-string build
            }
            catch (AggregateException)
            {

            }

        }

        // ══════════════════════════════════════════════════════════════════════════
        // CACHE TYPES
        // ══════════════════════════════════════════════════════════════════════════

        private sealed class ConnectionStringCache
        {
            public ConcurrentDictionary<DatabaseEngine, CacheEntry> Entries { get; } = new();
        }

        private sealed class CacheEntry
        {
            private long _expiresAt = long.MaxValue; // "never" until the build completes

            public CacheEntry(Task<string> value) => Value = value;

            public Task<string> Value { get; }

            public bool IsExpired(long now) => now >= Volatile.Read(ref _expiresAt);

            public void SetExpiry(long expiresAt) => Volatile.Write(ref _expiresAt, expiresAt);

        }

    }

}
