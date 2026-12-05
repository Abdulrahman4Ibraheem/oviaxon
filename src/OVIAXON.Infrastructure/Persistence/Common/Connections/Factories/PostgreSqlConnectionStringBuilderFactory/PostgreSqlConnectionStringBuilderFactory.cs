namespace OVIAXON.Infrastructure.Persistence
{
    internal sealed class PostgreSqlConnectionStringBuilderFactory : IConnectionStringBuilderFactory<PostgreSqlOptions, NpgsqlConnectionStringBuilder>
    {
        public static readonly string[] ModeledKeywords =
        {
            "ApplicationName", "ArrayNullabilityMode", "AutoPrepareMinUsages", "CancellationTimeout",
            "ChannelBinding", "CheckCertificateRevocation", "ClientEncoding", "CommandTimeout",
            "ConnectionIdleLifetime", "ConnectionLifetime", "ConnectionPruningInterval", "Database",
            "Encoding", "Enlist", "GssEncryptionMode", "Host", "HostRecheckSeconds", "IncludeErrorDetail",
            "IncludeFailedBatchedCommand", "IncludeRealm", "KeepAlive",
            "KerberosServiceName", "LoadBalanceHosts", "LogParameters",
            "MaxAutoPrepare", "MaxPoolSize", "MinPoolSize", "Multiplexing", "NoResetOnClose",
            "Options", "Passfile", "PasswordSecretReference", "PersistSecurityInfo", "Pooling", "Port",
            "ReadBufferSize", "RequireAuth", "RootCertificate", "SearchPath",
            "SocketReceiveBufferSize", "SocketSendBufferSize", "SslCertificate", "SslKey", "SslMode",
            "SslNegotiation", "SslPassword", "TargetSessionAttributes", "TcpKeepAlive", "TcpKeepAliveInterval",
            "TcpKeepAliveTime", "Timeout", "Timezone", "Username",
            "WriteBufferSize", "WriteCoalescingBufferThresholdBytes",
        };

        public static readonly string[] ExclusiveKeywords =
        {
            "Host", "SearchPath", "ChannelBinding", "TargetSessionAttributes",
            "Passfile", "GssEncryptionMode", "KerberosServiceName",
            "SslNegotiation", "LoadBalanceHosts", "HostRecheckSeconds",
            "Multiplexing", "MaxAutoPrepare", "AutoPrepareMinUsages",
            "ReadBufferSize", "WriteBufferSize", "WriteCoalescingBufferThresholdBytes",
            "TcpKeepAlive", "TcpKeepAliveTime", "TcpKeepAliveInterval",
            "SocketReceiveBufferSize", "SocketSendBufferSize",
            "ArrayNullabilityMode", "IncludeErrorDetail", "IncludeFailedBatchedCommand",
        };

        private static readonly HashSet<string> SecuritySensitiveKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "PersistSecurityInfo",
            "Encrypt",
            "SslMode"
            // أضف أي كلمات مفتاحية أخرى حساسة هنا
        };

        public string BuildConnectionString(PostgreSqlOptions o)
        {

            return BuildBuilder(o).ConnectionString;

        }


        public NpgsqlConnectionStringBuilder BuildBuilder(PostgreSqlOptions o)
        {

            ArgumentNullException.ThrowIfNull(o);

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = o.Host,
                Port = o.Port,
                Database = o.Database,
                Timeout = o.ConnectTimeoutSeconds,
                CommandTimeout = o.CommandTimeoutSeconds,
                CancellationTimeout = o.CancellationTimeoutMs,
                Pooling = o.Pooling,
                MinPoolSize = o.MinPoolSize,
                MaxPoolSize = o.MaxPoolSize,
                ConnectionIdleLifetime = o.ConnectionIdleLifetimeSeconds,
                ConnectionPruningInterval = o.ConnectionPruningIntervalSeconds,
                ConnectionLifetime = o.ConnectionLifetimeSeconds,
                NoResetOnClose = o.NoResetOnClose,
                SslMode = o.SslMode,
                CheckCertificateRevocation = o.CheckCertificateRevocation,
                KeepAlive = o.KeepAliveSeconds,
                TcpKeepAlive = o.TcpKeepAlive,
                Multiplexing = o.Multiplexing,
                ReadBufferSize = o.ReadBufferSize,
                WriteBufferSize = o.WriteBufferSize,
                MaxAutoPrepare = o.MaxAutoPrepare,
                AutoPrepareMinUsages = o.AutoPrepareMinUsages,
                LoadBalanceHosts = o.LoadBalanceHosts,
                HostRecheckSeconds = o.HostRecheckSeconds,
                IncludeRealm = o.IncludeRealm,
                PersistSecurityInfo = o.PersistSecurityInfo,
                Enlist = o.Enlist,
                SslNegotiation = o.SslNegotiation,
                GssEncryptionMode = o.GssEncryptionMode,
                ChannelBinding = o.ChannelBinding,
                ArrayNullabilityMode = o.ArrayNullabilityMode,
                IncludeErrorDetail = o.IncludeErrorDetail,
                IncludeFailedBatchedCommand = o.IncludeFailedBatchedCommand,
                LogParameters = o.LogParameters,
                WriteCoalescingBufferThresholdBytes = o.WriteCoalescingBufferThresholdBytes,
            };

            if (!string.IsNullOrWhiteSpace(o.Username))
                builder.Username = o.Username;

            if (!string.IsNullOrWhiteSpace(o.Password))
                builder.Password = o.Password;

            if (!string.IsNullOrWhiteSpace(o.Passfile))
                builder.Passfile = o.Passfile;

            if (!string.IsNullOrWhiteSpace(o.KerberosServiceName))
                builder.KerberosServiceName = o.KerberosServiceName;

            if (!string.IsNullOrWhiteSpace(o.RootCertificate))
                builder.RootCertificate = o.RootCertificate;

            if (!string.IsNullOrWhiteSpace(o.SslCertificate))
                builder.SslCertificate = o.SslCertificate;

            if (!string.IsNullOrWhiteSpace(o.SslKey))
                builder.SslKey = o.SslKey;

            if (!string.IsNullOrWhiteSpace(o.SslPassword))
                builder.SslPassword = o.SslPassword;

            if (o.TcpKeepAliveTimeSeconds > 0)
                builder.TcpKeepAliveTime = o.TcpKeepAliveTimeSeconds;

            if (o.TcpKeepAliveIntervalSeconds > 0)
                builder.TcpKeepAliveInterval = o.TcpKeepAliveIntervalSeconds;

            if (o.SocketReceiveBufferSize > 0)
                builder.SocketReceiveBufferSize = o.SocketReceiveBufferSize;

            if (o.SocketSendBufferSize > 0)
                builder.SocketSendBufferSize = o.SocketSendBufferSize;

            if (!string.IsNullOrWhiteSpace(o.TargetSessionAttributes))
                builder.TargetSessionAttributes = o.TargetSessionAttributes;

            if (!string.IsNullOrWhiteSpace(o.SearchPath))
                builder.SearchPath = o.SearchPath;

            if (!string.IsNullOrWhiteSpace(o.Options))
                builder.Options = o.Options;

            if (!string.IsNullOrWhiteSpace(o.Timezone))
                builder.Timezone = o.Timezone;

            if (!string.IsNullOrWhiteSpace(o.ClientEncoding))
                builder.ClientEncoding = o.ClientEncoding;

            if (!string.IsNullOrWhiteSpace(o.Encoding))
                builder.Encoding = o.Encoding;

            if (!string.IsNullOrWhiteSpace(o.ApplicationName))
                builder.ApplicationName = o.ApplicationName;

            if (!string.IsNullOrWhiteSpace(o.RequireAuth))
                builder.RequireAuth = o.RequireAuth;

            foreach (var (rawKey, value) in o.ExtraProperties)
            {
                // 2. التطبيع: إزالة المسافات الزائدة من البداية والنهاية.
                //    هذا يغلق الثغرة التي تسمح بتمرير " Encrypt" أو "Encrypt ".
                string key = rawKey?.Trim() ?? string.Empty;

                // 3. التحقق: استخدام HashSet.Contains للبحث السريع.
                //    هذا يمنع أي محاولة لتجاوز الكلمات المفتاحية الحساسة.
                if (SecuritySensitiveKeywords.Contains(key))
                {
                    throw new InvalidOperationException(
                        $"ExtraProperties cannot override security-sensitive keyword '{key}'.");
                }

                if (!ModeledKeywords.Contains(key, StringComparer.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        $"The keyword '{key}' is not supported.",
                        nameof(o.ExtraProperties));
                }

                builder[key] = value;
            }

            return builder;

        }


    }

}