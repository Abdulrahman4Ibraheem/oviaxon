
namespace OVIAXON.Infrastructure.Persistence.ADO
{
    internal static class SqlitePragmaApplier
    {
        public static void Apply(SqliteConnection connection, SqlitePragmaOptions pragmas)
        {
            ArgumentNullException.ThrowIfNull(connection);
            ArgumentNullException.ThrowIfNull(pragmas);

            if (connection.State != ConnectionState.Open)
                connection.Open();

            string requestedJournalMode = ToSqliteToken(pragmas.JournalMode);
            string actualJournalMode = ExecuteScalarPragma(connection, "journal_mode", requestedJournalMode);

            if (!string.Equals(actualJournalMode, requestedJournalMode, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Failed to set PRAGMA journal_mode to '{requestedJournalMode}'. Actual mode returned by SQLite was '{actualJournalMode}'.");
            }

            ExecuteNonQueryPragma(connection, "synchronous", ToSqliteToken(pragmas.Synchronous));

            if (pragmas.BusyTimeoutMs < 0)
                throw new ArgumentOutOfRangeException(nameof(pragmas.BusyTimeoutMs), "BusyTimeoutMs must be greater than or equal to zero.");

            ExecuteNonQueryPragma(connection, "busy_timeout",
                pragmas.BusyTimeoutMs.ToString(CultureInfo.InvariantCulture));

            if (pragmas.CacheSizeKiB <= 0)
                throw new ArgumentOutOfRangeException(nameof(pragmas.CacheSizeKiB), "CacheSizeKiB must be greater than zero.");

            ExecuteNonQueryPragma(connection, "cache_size",
                "-" + pragmas.CacheSizeKiB.ToString(CultureInfo.InvariantCulture));

            ExecuteNonQueryPragma(connection, "foreign_keys",
                pragmas.EnableForeignKeys ? "ON" : "OFF");

            if (pragmas.TempStore is { } tempStore)
            {
                ExecuteNonQueryPragma(connection, "temp_store",
                    ((int)tempStore).ToString(CultureInfo.InvariantCulture));
            }

        }

        private static void ExecuteNonQueryPragma(SqliteConnection connection, string name, string value)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $"PRAGMA {name} = {value};";
            cmd.ExecuteNonQuery();
        }

        private static string ExecuteScalarPragma(SqliteConnection connection, string name, string value)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $"PRAGMA {name} = {value};";
            var f = cmd.CreateParameter();
            SqlCommandBuilder builder = new SqlCommandBuilder();

            object? result = cmd.ExecuteScalar();

            return Convert.ToString(result, CultureInfo.InvariantCulture)?.Trim()
                ?? throw new InvalidOperationException($"PRAGMA {name} returned null.");
        }

        private static string ToSqliteToken(SqliteJournalMode mode)
            => mode switch
            {
                SqliteJournalMode.Delete => "DELETE",
                SqliteJournalMode.Truncate => "TRUNCATE",
                SqliteJournalMode.Persist => "PERSIST",
                SqliteJournalMode.Memory => "MEMORY",
                SqliteJournalMode.Wal => "WAL",
                SqliteJournalMode.Off => "OFF",
                _ => throw new ArgumentOutOfRangeException(nameof(mode))
            };

        private static string ToSqliteToken(SqliteSynchronous value)
            => value switch
            {
                SqliteSynchronous.Off => "OFF",
                SqliteSynchronous.Normal => "NORMAL",
                SqliteSynchronous.Full => "FULL",
                SqliteSynchronous.Extra => "EXTRA",
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };

    }
}
