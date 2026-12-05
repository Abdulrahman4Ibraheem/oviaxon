namespace OVIAXON.Infrastructure.Persistence
{

    internal sealed class SqlServerConnectionStringBuilderFactory : IConnectionStringBuilderFactory<SqlServerOptions, SqlConnectionStringBuilder>
    {
        /// <summary>
        /// كل كلمة مفتاحية مُصمَّمة تتوافق مع خاصية عامة قابلة للضبط في
        /// <see cref="Microsoft.Data.SqlClient.SqlConnectionStringBuilder"/>.
        /// </summary>
        public static readonly string[] ModeledKeywords =
        {
            "ApplicationIntent", "ApplicationName", "AttachDBFilename",
            "AttestationProtocol", "AuthenticationOptions", "ColumnEncryptionSetting", "CommandTimeout",
            "ConnectRetryCount", "ConnectRetryInterval", "ConnectTimeout",
            "CurrentLanguage", "DataSource", "Encrypt", "EnclaveAttestationUrl",
            "Enlist", "FailoverPartner", "FailoverPartnerSPN", "HostNameInCertificate", "InitialCatalog",
            "IntegratedSecurity", "IPAddressPreference", "LoadBalanceTimeout", "MaxPoolSize", "MinPoolSize",
            "MultipleActiveResultSets", "MultiSubnetFailover", "PacketSize", "PasswordSecretReference",
            "PersistSecurityInfo", "PoolBlockingPeriod", "Pooling", "Replication", "ServerCertificate",
            "ServerSPN", "TransactionBinding", "TrustServerCertificate",
            "TypeSystemVersion", "UserID", "UserInstance", "WorkstationID",
        };

        public static readonly string[] ExclusiveKeywords =
        {
            "InitialCatalog", "IntegratedSecurity", "TrustServerCertificate",
            "MultipleActiveResultSets", "Encrypt", "Authentication",
            "ApplicationIntent", "MultiSubnetFailover", "ColumnEncryptionSetting",
            "AttachDbFilename", "UserInstance", "ContextConnection",
        };

        private static readonly HashSet<string> SecuritySensitiveKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "PersistSecurityInfo",
            "Encrypt",
            "SslMode"
            // أضف أي كلمات مفتاحية أخرى حساسة هنا
        };

        public string BuildConnectionString(SqlServerOptions o)
        {

            return BuildBuilder(o).ConnectionString;

        }


        public SqlConnectionStringBuilder BuildBuilder(SqlServerOptions o)
        {

            ArgumentNullException.ThrowIfNull(o);

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = o.Port is int p ? $"{o.Server},{p}" : o.Server,
                ConnectTimeout = o.ConnectTimeoutSeconds,
                CommandTimeout = o.CommandTimeoutSeconds,
                Pooling = o.Pooling,
                MinPoolSize = o.MinPoolSize,
                MaxPoolSize = o.MaxPoolSize,
                LoadBalanceTimeout = o.LoadBalanceTimeoutSeconds,
                ConnectRetryCount = o.ConnectRetryCount,
                ConnectRetryInterval = o.ConnectRetryIntervalSeconds,
                Encrypt = o.Encrypt,
                TrustServerCertificate = o.TrustServerCertificate,
                MultipleActiveResultSets = o.MultipleActiveResultSets,
                MultiSubnetFailover = o.MultiSubnetFailover,
                PacketSize = o.PacketSize,
                Replication = o.Replication,
                UserInstance = o.UserInstance,
                Enlist = o.Enlist,
                PersistSecurityInfo = o.PersistSecurityInfo,
                PoolBlockingPeriod = o.PoolBlockingPeriod,
                ApplicationIntent = o.ApplicationIntent,
                IPAddressPreference = o.IPAddressPreference,
            };

            if (!string.IsNullOrWhiteSpace(o.InitialCatalog))
                builder.InitialCatalog = o.InitialCatalog;

            if (!string.IsNullOrWhiteSpace(o.FailoverPartner))
                builder.FailoverPartner = o.FailoverPartner;

            if (!string.IsNullOrWhiteSpace(o.AttachDbFilename))
                builder.AttachDBFilename = o.AttachDbFilename;

            if (!string.IsNullOrWhiteSpace(o.ApplicationName))
                builder.ApplicationName = o.ApplicationName;

            if (!string.IsNullOrWhiteSpace(o.HostNameInCertificate))
                builder.HostNameInCertificate = o.HostNameInCertificate;

            if (!string.IsNullOrWhiteSpace(o.ServerCertificate))
                builder.ServerCertificate = o.ServerCertificate;

            if (!string.IsNullOrWhiteSpace(o.WorkstationID))
                builder.WorkstationID = o.WorkstationID;

            if (!string.IsNullOrWhiteSpace(o.CurrentLanguage))
                builder.CurrentLanguage = o.CurrentLanguage;

            if (!string.IsNullOrWhiteSpace(o.ServerSPN))
                builder.ServerSPN = o.ServerSPN;

            if (!string.IsNullOrWhiteSpace(o.FailoverPartnerSPN))
                builder.FailoverPartnerSPN = o.FailoverPartnerSPN;

            if (!string.IsNullOrWhiteSpace(o.TypeSystemVersion))
                builder.TypeSystemVersion = o.TypeSystemVersion;

            if (!string.IsNullOrWhiteSpace(o.EnclaveAttestationUrl))
                builder.EnclaveAttestationUrl = o.EnclaveAttestationUrl;

            if (!string.IsNullOrWhiteSpace(o.TransactionBinding))
                builder.TransactionBinding = o.TransactionBinding;

            if (o.AttestationProtocol != SqlConnectionAttestationProtocol.NotSpecified)
                builder.AttestationProtocol = o.AttestationProtocol;

            if (o.ColumnEncryptionSetting != SqlConnectionColumnEncryptionSetting.Disabled)
                builder.ColumnEncryptionSetting = o.ColumnEncryptionSetting;

            if (o.Authentication != SqlAuthenticationMethod.NotSpecified)
                builder.Authentication = o.Authentication;

            if (o.IntegratedSecurity)
                builder.IntegratedSecurity = true;
            else
            {
                if (!string.IsNullOrWhiteSpace(o.UserID))
                    builder.UserID = o.UserID;

                if (!string.IsNullOrWhiteSpace(o.Password))
                    builder.Password = o.Password;
            }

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