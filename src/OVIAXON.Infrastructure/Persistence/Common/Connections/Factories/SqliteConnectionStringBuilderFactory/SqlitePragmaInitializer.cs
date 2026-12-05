using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Persistence
{


    internal static class SqlitePragmaInitializer
    {
        public static void InitializeDatabase(
            SqliteConnection connection,
            SqlitePragmaOptions options,
            bool isInMemory)
        {
            
            ArgumentNullException.ThrowIfNull(connection);
            ArgumentNullException.ThrowIfNull(options);
            EnsureOpen(connection);

            // journal_mode لا معنى له في :memory:
            if (isInMemory)
                return;

            string expectedMode = options.JournalMode switch
            {
                SqliteJournalMode.Delete => "DELETE",
                SqliteJournalMode.Truncate => "TRUNCATE",
                SqliteJournalMode.Persist => "PERSIST",
                SqliteJournalMode.Memory => "MEMORY",
                SqliteJournalMode.Wal => "WAL",
                SqliteJournalMode.Off => "OFF",

                _ => throw new ArgumentOutOfRangeException(
                    nameof(options.JournalMode))
            };

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText =
                $"PRAGMA journal_mode = {expectedMode};";

            object? result = command.ExecuteScalar();

            if (result is not string actualMode ||
                !string.Equals(
                    actualMode,
                    expectedMode,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"SQLite journal mode mismatch. " +
                    $"Expected: {expectedMode}; Actual: {result ?? "NULL"}.");
            }
        }


        public static void InitializeConnection(
            SqliteConnection connection,
            SqlitePragmaOptions options)
        {

            ArgumentNullException.ThrowIfNull(connection);
            ArgumentNullException.ThrowIfNull(options);
            EnsureOpen(connection);

            // ---- 2.1 busy_timeout (الأهم — كان مفقوداً) ----
            if (options.BusyTimeoutMs < 0)
                throw new ArgumentOutOfRangeException(nameof(options.BusyTimeoutMs));

            Execute(connection, $"PRAGMA busy_timeout = {options.BusyTimeoutMs};");

            // ---- 2.2 foreign_keys ----
            Execute(connection, $"PRAGMA foreign_keys = {(options.EnableForeignKeys ? "ON" : "OFF")};");

            // ---- 2.3 recursive_triggers ----
            Execute(connection, $"PRAGMA recursive_triggers = {(options.EnableRecursiveTriggers ? "ON" : "OFF")};");

            // ---- 2.4 synchronous ----
            string syncName = options.Synchronous switch
            {
                SqliteSynchronous.Off => "OFF",
                SqliteSynchronous.Normal => "NORMAL",
                SqliteSynchronous.Full => "FULL",
                SqliteSynchronous.Extra => "EXTRA",
                _ => throw new ArgumentOutOfRangeException(nameof(options.Synchronous))
            };

            Execute(connection, $"PRAGMA synchronous = {syncName};");

            // ---- 2.5 cache_size (أداء) ----
            if (options.CacheSizePages != 0)
                Execute(connection, $"PRAGMA cache_size = {options.CacheSizePages};");

            // ---- 2.6 temp_store (أداء) ----
            string tempStore = options.TempStore switch
            {
                SqliteTempStore.Default => "DEFAULT",
                SqliteTempStore.File => "FILE",
                SqliteTempStore.Memory => "MEMORY",
                _ => throw new ArgumentOutOfRangeException(nameof(options.TempStore))
            };

            Execute(connection, $"PRAGMA temp_store = {tempStore};");

            // ---- 2.7 mmap_size (أداء كبير) ----
            if (options.MmapSizeBytes > 0)
                Execute(connection, $"PRAGMA mmap_size = {options.MmapSizeBytes};");

            // ---- 2.8 journal_size_limit (يمنع تضخم -wal) ----
            if (options.JournalSizeLimitBytes > 0)
                Execute(connection, $"PRAGMA journal_size_limit = {options.JournalSizeLimitBytes};");

            // ---- 2.9 wal_autocheckpoint ----
            if (options.WalAutoCheckpointPages > 0)
                Execute(connection, $"PRAGMA wal_autocheckpoint = {options.WalAutoCheckpointPages};");

            // ---- 2.10 secure_delete (أمان) ----
            Execute(connection, $"PRAGMA secure_delete = {(options.SecureDelete ? "ON" : "OFF")};");

            // ---- 2.11 trusted_schema (أمان) ----
            Execute(connection, $"PRAGMA trusted_schema = {(options.TrustedSchema ? "ON" : "OFF")};");

            // ---- 2.12 query_only (للقراءة فقط) ----
            if (options.QueryOnly)
                Execute(connection, "PRAGMA query_only = ON;");
        }

        private static void Execute(SqliteConnection connection, string sql)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        private static void EnsureOpen(SqliteConnection connection)
        {
            if (connection.State != ConnectionState.Open)
                throw new InvalidOperationException(
                    "SQLite connection must be open.");
        }

        
    }

}
