
namespace OVIAXON.Infrastructure.Configurations.Options.Database.PostgreSqlOptions
{

    /// <summary>
    /// يُمثّل كل خاصية قابلة للضبط في <see cref="Npgsql.NpgsqlConnectionStringBuilder"/> (Npgsql 8+).
    /// </summary>
    internal sealed class PostgreSqlOptions
    {
        // ---- Data Source ----
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 5432;
        public string Database { get; set; } = string.Empty;

        // ---- AuthenticationOptions ----
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Passfile { get; set; }
        public string? KerberosServiceName { get; set; }
        public bool IncludeRealm { get; set; } = true;
        public bool PersistSecurityInfo { get; set; } = false;

        // ---- SSL / TLS ----
        public SslMode SslMode { get; set; } = SslMode.Prefer;
        public string? RootCertificate { get; set; }
        public string? SslCertificate { get; set; }
        public string? SslKey { get; set; }
        public string? SslPassword { get; set; }
        public bool CheckCertificateRevocation { get; set; } = false;
        public SslNegotiation SslNegotiation { get; set; } = SslNegotiation.Direct;
        public GssEncryptionMode GssEncryptionMode { get; set; } = GssEncryptionMode.Prefer;
        public Npgsql.ChannelBinding ChannelBinding { get; set; } = Npgsql.ChannelBinding.Prefer;

        // ---- Pooling ----
        public bool Pooling { get; set; } = true;
        public int MinPoolSize { get; set; } = 0;
        public int MaxPoolSize { get; set; } = 100;
        public int ConnectionIdleLifetimeSeconds { get; set; } = 300;
        public int ConnectionPruningIntervalSeconds { get; set; } = 10;
        public int ConnectionLifetimeSeconds { get; set; } = 0;
        public bool NoResetOnClose { get; set; } = false;

        // ---- TimeoutsOptions / keepalive ----
        public int ConnectTimeoutSeconds { get; set; } = 15;
        public int CommandTimeoutSeconds { get; set; } = 30;
        public int CancellationTimeoutMs { get; set; } = 2000;
        public int KeepAliveSeconds { get; set; } = 0;
        public bool TcpKeepAlive { get; set; } = false;
        public int TcpKeepAliveTimeSeconds { get; set; }
        public int TcpKeepAliveIntervalSeconds { get; set; }

        // ---- Performance / buffers ----
        public bool Multiplexing { get; set; } = false;
        public int ReadBufferSize { get; set; } = 8192;
        public int WriteBufferSize { get; set; } = 8192;
        public int SocketReceiveBufferSize { get; set; }
        public int SocketSendBufferSize { get; set; }
        public int MaxAutoPrepare { get; set; } = 0;
        public int AutoPrepareMinUsages { get; set; } = 5;
        public int WriteCoalescingBufferThresholdBytes { get; set; } = 0;


        // ---- Replication / routing / topology ----
        public bool LoadBalanceHosts { get; set; } = false;
        public string? TargetSessionAttributes { get; set; }
        public int HostRecheckSeconds { get; set; } = 10;

        // ---- Session / compatibility ----
        public string? SearchPath { get; set; }
        public string? Options { get; set; }
        public string? Timezone { get; set; }
        public string? ClientEncoding { get; set; }
        public string? Encoding { get; set; }
        public bool Enlist { get; set; } = false;
        public string? ApplicationName { get; set; }
        // ---- Diagnostic / advanced ----
        public ArrayNullabilityMode ArrayNullabilityMode { get; set; } = ArrayNullabilityMode.Never;
        public bool IncludeErrorDetail { get; set; } = false;
        public bool IncludeFailedBatchedCommand { get; set; } = false;
        public bool LogParameters { get; set; } = false;
        public string? RequireAuth { get; set; }

        // ---- DateTime Kind ----
        public DateTimeKind DateTimeKind { get; set; } = DateTimeKind.Utc;

        // ---- Escape hatch ----
        public IDictionary<string, object?> ExtraProperties { get; } =
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        public SecretReference SecretReference { get; set; }

    }

    
}
