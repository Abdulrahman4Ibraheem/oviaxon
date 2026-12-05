using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Persistence
{

    internal sealed class SqliteDatabaseInitializer : IHostedService
    {
        private readonly IOptionsMonitor<DatabaseOptions> _optionsMonitor;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<SqliteDatabaseInitializer> _logger;

        public SqliteDatabaseInitializer(
            IOptionsMonitor<DatabaseOptions> optionsMonitor,
            IDbConnectionFactory connectionFactory,
            ILogger<SqliteDatabaseInitializer> logger)
        {
            _optionsMonitor = optionsMonitor;
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var options = _optionsMonitor.CurrentValue;

            // لا معنى لـ journal_mode في :memory:
            if (options.ActiveDbEngineProvider != DatabaseEngine.Sqlite)
                return;

            if (options.SqliteOptions.UseInMemoryDatabase)
            {
                _logger.LogInformation(
                    "SQLite in-memory database detected; skipping database-level PRAGMA initialization.");
                return;
            }

            // افتح اتصالاً مخصصاً، طبّق database-level pragmas، ثم أغلق.
            await using var connection = await _connectionFactory
                .CreateAndOpenConnectionAsync(DatabaseEngine.Sqlite, cancellationToken)
                .ConfigureAwait(false);

            SqlitePragmaInitializer.InitializeDatabase(
                (SqliteConnection)connection,
                options.SqliteOptions.PragmaOptions,
                isInMemory: false);

            _logger.LogInformation(
                "SQLite database-level PRAGMA initialization completed successfully.");
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

}
