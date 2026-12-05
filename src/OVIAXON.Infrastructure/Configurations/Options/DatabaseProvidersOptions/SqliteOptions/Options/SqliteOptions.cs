

namespace OVIAXON.Infrastructure.Configurations.Options.Database.SqliteOptions
{

    /// <summary>
    /// يُمثّل كل خاصية قابلة للضبط في <see cref="Microsoft.Data.Sqlite.SqliteConnectionStringBuilder"/>.
    /// </summary>
    internal sealed class SqliteOptions
    {
        public string DataSource { get; set; } = string.Empty;
        public bool UseInMemoryDatabase { get; set; } = false;
        public SqliteOpenMode Mode { get; set; } = SqliteOpenMode.ReadWriteCreate;
        public SqliteCacheMode Cache { get; set; } = SqliteCacheMode.Default;
        public string? Password { get; set; }
        public bool ForeignKeys { get; set; } = true;
        public bool RecursiveTriggers { get; set; } = false;
        public int DefaultTimeoutSeconds { get; set; } = 30;
        public bool Pooling { get; set; } = true;
        public string? Vfs { get; set; }

        public string EffectiveDataSource => UseInMemoryDatabase ? ":memory:" : DataSource;

        // ---- DateTime Kind ----
        public DateTimeKind DateTimeKind { get; set; } = DateTimeKind.Utc;

        // ---- Escape hatch ----
        public IDictionary<string, object?> ExtraProperties { get; } =
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        public SqlitePragmaOptions PragmaOptions { get; set; } = new SqlitePragmaOptions();

        public SecretReference SecretReference { get; set; }

    }

}
