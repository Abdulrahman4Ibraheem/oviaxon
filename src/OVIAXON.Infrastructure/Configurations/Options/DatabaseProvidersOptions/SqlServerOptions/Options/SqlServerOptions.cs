
// ============================================================================
// NAMESPACE: Enterprise.Data.Options.DatabaseProviders.SqlServerOptions
// ============================================================================
namespace OVIAXON.Infrastructure.Configurations.Options.Database.SqlServerOptions
{

    /// <summary>
    /// يُمثّل كل خاصية قابلة للضبط في <see cref="Microsoft.Data.SqlClient.SqlConnectionStringBuilder"/>.
    /// جميع الخصائص المُدرجة هنا تتوافق مع أحدث إصدار من Microsoft.Data.SqlClient.
    /// </summary>
    internal sealed class SqlServerOptions
    {
        // ---- Data Source ----
        public string Server { get; set; } = string.Empty;
        public int? Port { get; set; }
        public string? InitialCatalog { get; set; }
        public string? FailoverPartner { get; set; }
        public string? AttachDbFilename { get; set; }


        // ---- AuthenticationOptions ----
        public bool IntegratedSecurity { get; set; } = false;
        public string? UserID { get; set; }
        public string? Password { get; set; }
        public SqlAuthenticationMethod Authentication { get; set; } = SqlAuthenticationMethod.NotSpecified;
        public bool PersistSecurityInfo { get; set; } = false;

        // ---- Encryption / TLS ----
        public SqlConnectionEncryptOption Encrypt { get; set; } = SqlConnectionEncryptOption.Mandatory;
        public bool TrustServerCertificate { get; set; } = false;
        public string? HostNameInCertificate { get; set; }
        public string? ServerCertificate { get; set; }
        public SqlConnectionAttestationProtocol AttestationProtocol { get; set; } = SqlConnectionAttestationProtocol.NotSpecified;
        public string? EnclaveAttestationUrl { get; set; }
        public SqlConnectionColumnEncryptionSetting ColumnEncryptionSetting { get; set; } = SqlConnectionColumnEncryptionSetting.Disabled;

        // ---- Pooling ----
        public bool Pooling { get; set; } = true;
        public int MinPoolSize { get; set; } = 0;
        public int MaxPoolSize { get; set; } = 100;
        public int LoadBalanceTimeoutSeconds { get; set; } = 0;
        public PoolBlockingPeriod PoolBlockingPeriod { get; set; } = PoolBlockingPeriod.Auto;
        public int ConnectRetryCount { get; set; } = 1;
        public int ConnectRetryIntervalSeconds { get; set; } = 10;

        // ---- Availability / HA ----
        public bool MultiSubnetFailover { get; set; } = false;
        public ApplicationIntent ApplicationIntent { get; set; } = ApplicationIntent.ReadWrite;

        public SqlConnectionIPAddressPreference IPAddressPreference { get; set; }
        public string? ServerSPN { get; set; }
        public string? FailoverPartnerSPN { get; set; }

        // ---- Performance / behavior ----
        public bool MultipleActiveResultSets { get; set; } = false;
        public int PacketSize { get; set; } = 8000;
        public string? TypeSystemVersion { get; set; }
        public bool Replication { get; set; } = false;
        public bool UserInstance { get; set; } = false;
        public string? TransactionBinding { get; set; }
        public bool Enlist { get; set; } = true;

        // ---- Identity / diagnostics ----
        public string? WorkstationID { get; set; }
        public string? CurrentLanguage { get; set; }
        public string? ApplicationName { get; set; }

        // ---- TimeoutsOptions ----
        public int ConnectTimeoutSeconds { get; set; } = 15;
        public int CommandTimeoutSeconds { get; set; } = 30;

        // ---- DateTime Kind (stored via ExtraProperties if not natively supported) ----
        public DateTimeKind DateTimeKind { get; set; } = DateTimeKind.Utc;

        // ---- Escape hatch ----
        public IDictionary<string, object?> ExtraProperties { get; } =
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        public SecretReference SecretReference { get; set; }

    }

    
    
}
