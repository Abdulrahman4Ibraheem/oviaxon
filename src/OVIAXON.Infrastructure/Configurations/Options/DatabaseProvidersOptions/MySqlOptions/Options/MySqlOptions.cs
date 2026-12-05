
// ============================================================================
// NAMESPACE: Enterprise.Data.Options.DatabaseProviders.MySql
// ============================================================================
namespace OVIAXON.Infrastructure.Configurations.Options.Database.MySqlOptions
{
    /// <summary>
    /// يستهدف MySqlConnector (البديل المجتمعي الحديث) — لا يستهدف MySql.Data القديم.
    /// يُمثّل كل خاصية قابلة للضبط في <see cref="MySqlConnector.MySqlConnectionStringBuilder"/>.
    /// </summary>
    internal sealed class MySqlOptions
    {
        // ---- Data Source ----
        public string Server { get; set; } = string.Empty;
        public uint Port { get; set; } = 3306;
        public string Database { get; set; } = string.Empty;

        // ---- AuthenticationOptions ----
        public string? UserID { get; set; }
        public string? Password { get; set; }
        public bool PersistSecurityInfo { get; set; } = false;
        public bool AllowPublicKeyRetrieval { get; set; } = false;

        // ---- SSL / TLS ----
        public MySqlSslMode SslMode { get; set; } = MySqlSslMode.Preferred;
        public string? CertificateFile { get; set; }
        public string? CertificatePassword { get; set; }
        public MySqlCertificateStoreLocation CertificateStoreLocation { get; set; } = MySqlCertificateStoreLocation.None;
        public string? CertificateThumbprint { get; set; }
        public string? SslCa { get; set; }
        public string? SslCert { get; set; }
        public string? SslKey { get; set; }
        public string? TlsCipherSuites { get; set; }
        public string? TlsVersion { get; set; }

        // ---- Pooling ----
        public bool Pooling { get; set; } = true;
        public uint MinPoolSize { get; set; } = 0;
        public uint MaxPoolSize { get; set; } = 100;
        public uint ConnectionLifeTime { get; set; } = 0;
        public uint ConnectionIdleTimeout { get; set; } = 0;
        public bool ConnectionReset { get; set; } = true;

        // ---- TimeoutsOptions ----
        public uint ConnectionTimeout { get; set; } = 15;
        public uint DefaultCommandTimeout { get; set; } = 30;
        public int CancellationTimeout { get; set; } = 2;

        // ---- NetworkOptions ----
        public MySqlConnectionProtocol ConnectionProtocol { get; set; } = MySqlConnectionProtocol.Sockets;
        public string? PipeName { get; set; }
        public uint Keepalive { get; set; } = 0;

        // ---- Performance / behavior ----
        public bool UseCompression { get; set; } = false;
        public bool UseAffectedRows { get; set; } = false;
        public bool OldGuids { get; set; } = false;
        public MySqlGuidFormat GuidFormat { get; set; } = MySqlGuidFormat.Default;
        public bool TreatTinyAsBoolean { get; set; } = true;
        public bool AllowZeroDateTime { get; set; } = false;
        public bool ConvertZeroDateTime { get; set; } = false;
        public bool AllowUserVariables { get; set; } = false;
        public bool InteractiveSession { get; set; } = false;
        public bool AutoEnlist { get; set; } = true;
        public bool IgnoreCommandTransaction { get; set; } = false;
        public bool IgnorePrepare { get; set; } = false;
        public bool ForceSynchronous { get; set; } = false;
        public bool NoBackslashEscapes { get; set; } = false;
        public bool Pipelining { get; set; } = false;
        public bool AllowLoadLocalInfile { get; set; } = false;
        public bool UseXaTransactions { get; set; } = true;

        // ---- Load Balance / Routing ----
        public MySqlLoadBalance LoadBalance { get; set; } = MySqlLoadBalance.RoundRobin;
        public MySqlServerRedirectionMode ServerRedirectionMode { get; set; } = MySqlServerRedirectionMode.Disabled;
        public string? ServerRsaPublicKeyFile { get; set; }
        public string? ServerSPN { get; set; }

        // ---- DateTime / Misc ----
        public MySqlDateTimeKind DateTimeKind { get; set; } = MySqlDateTimeKind.Utc;
        public uint DnsCheckInterval { get; set; } = 0;

        // ---- Application ----
        public string? ApplicationName { get; set; }
        public string? CharacterSet { get; set; }

        // ---- Escape hatch ----
        public IDictionary<string, object?> ExtraProperties { get; } =
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        public SecretReference SecretReference { get; set; }

    }

    
}
