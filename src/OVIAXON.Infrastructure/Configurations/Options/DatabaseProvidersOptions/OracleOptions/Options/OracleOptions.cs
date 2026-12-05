
namespace OVIAXON.Infrastructure.Configurations.Options.Database.OracleOptions
{
    
    /// <summary>
    /// يُمثّل كل خاصية قابلة للضبط في <see cref="Oracle.ManagedDataAccess.Client.OracleConnectionStringBuilder"/>.
    /// </summary>
    internal sealed class OracleOptions
    {
        // ---- Data Source ----
        public string DataSource { get; set; } = string.Empty;

        // ---- AuthenticationOptions ----
        public string? UserID { get; set; }
        public string? Password { get; set; }
        public OracleDbaPrivilege DbaPrivilege { get; set; } = OracleDbaPrivilege.None;
        public string? ProxyUserId { get; set; }
        public string? ProxyPassword { get; set; }
        public bool PersistSecurityInfo { get; set; } = false;

        // ---- Pooling ----
        public bool Pooling { get; set; } = true;
        public int MinPoolSize { get; set; } = 1;
        public int MaxPoolSize { get; set; } = 100;
        public int IncrPoolSize { get; set; } = 5;
        public int DecrPoolSize { get; set; } = 5;
        public int ConnectionLifetimeSeconds { get; set; } = 0;
        public bool ValidateConnection { get; set; } = false;

        // ---- HA / failover ----
        public bool HaEvents { get; set; } = false;
        public bool LoadBalancing { get; set; } = true;
        public int ConnectionTimeoutSeconds { get; set; } = 15;

        // ---- Statement / metadata caching ----
        public int StatementCacheSize { get; set; } = 20;
        public bool StatementCachePurge { get; set; } = false;
        public bool SelfTuning { get; set; } = true;
        public bool MetadataPooling { get; set; } = true;

        // ---- Transactions ----
        public string? Enlist { get; set; }

        // ---- SecurityOptions wallet / SSL ----
        public string? WalletLocation { get; set; }
        public string? TnsAdmin { get; set; }
        public string? WalletPassword { get; set; }

        // ---- Token AuthenticationOptions (Managed ODP.NET) ----
        public OracleTokenAuth TokenAuthentication { get; set; }
        public string? TokenLocation { get; set; }

        // ---- Context Connection ----
        public bool ContextConnection { get; set; } = false;

        // ---- DateTime Kind ----
        public DateTimeKind DateTimeKind { get; set; } = DateTimeKind.Utc;

        // ---- Escape hatch ----
        public IDictionary<string, object?> ExtraProperties { get; } =
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        public SecretReference SecretReference { get; set; }

    }

    
}
