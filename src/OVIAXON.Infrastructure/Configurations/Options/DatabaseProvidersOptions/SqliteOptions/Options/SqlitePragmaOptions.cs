
namespace OVIAXON.Infrastructure.Configurations.Options.Database.SqliteOptions
{

    internal sealed class SqlitePragmaOptions
    {
        public SqliteJournalMode JournalMode = SqliteJournalMode.Wal;
        public SqliteSynchronous Synchronous = SqliteSynchronous.Normal;
        public bool EnableRecursiveTriggers = true;
        public bool EnableForeignKeys = true;

        // ---- Per-connection pragmas (كانت مفقودة) ---
        public int BusyTimeoutMs { get; set; } = 5000;          // حرج
        public long CacheSizePages { get; set; } = -2000;       // سالب = KiB (2MB)
        public SqliteTempStore TempStore { get; set; } = SqliteTempStore.Memory;
        public long MmapSizeBytes { get; set; } = 268_435_456;  // 256MB
        public long JournalSizeLimitBytes { get; set; } = 16_777_216; // 16MB
        public int WalAutoCheckpointPages { get; set; } = 1000;
        public bool SecureDelete { get; set; } = true;
        public bool TrustedSchema { get; set; } = false;        // أمان
        public bool QueryOnly { get; set; } = false;

    }
}
