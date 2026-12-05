namespace OVIAXON.Infrastructure.Persistence
{
    internal sealed class MySqlConnectionStringBuilderFactory : IConnectionStringBuilderFactory<MySqlOptions, MySqlConnectionStringBuilder>
    {
        /// <summary>
        /// كل كلمة مفتاحية تتوافق مع خاصية عامة قابلة للضبط في
        /// <see cref="MySqlConnector.MySqlConnectionStringBuilder"/>.
        /// </summary>
        public static readonly string[] ModeledKeywords =
        {
            "AllowLoadLocalInfile", "AllowPublicKeyRetrieval", "AllowUserVariables", "AllowZeroDateTime",
            "ApplicationName", "AutoEnlist", "CancellationTimeout", "CertificateFile", "CertificatePassword",
            "CertificateStoreLocation", "CertificateThumbprint", "CharacterSet", "ConnectionIdleTimeout",
            "ConnectionLifeTime", "ConnectionProtocol", "ConnectionReset", "ConnectionTimeout",
            "ConvertZeroDateTime", "Database", "DateTimeKind", "DefaultCommandTimeout", "DnsCheckInterval",
            "ForceSynchronous", "GuidFormat", "IgnoreCommandTransaction", "IgnorePrepare", "InteractiveSession",
            "Keepalive", "LoadBalance", "MaximumPoolSize", "MinimumPoolSize", "NoBackslashEscapes", "OldGuids",
            "PasswordSecretReference", "PersistSecurityInfo", "Pipelining", "PipeName", "Pooling", "Port", "Server",
            "ServerRedirectionMode", "ServerRsaPublicKeyFile", "ServerSPN", "SslCa", "SslCert", "SslKey",
            "SslMode", "TlsCipherSuites", "TlsVersion", "TreatTinyAsBoolean", "UseAffectedRows", "UseCompression",
            "UserID", "UseXaTransactions",
        };

        public static readonly string[] ExclusiveKeywords =
        {
            "ConnectionProtocol", "SslCa", "SslCert", "SslKey",
            "ServerRsaPublicKeyFile", "ServerSPN", "PipeName",
            "CertificateFile", "CertificatePassword", "CertificateStoreLocation",
            "CertificateThumbprint", "TlsCipherSuites", "TlsVersion",
            "AllowPublicKeyRetrieval", "AllowLoadLocalInfile", "AllowUserVariables",
            "GuidFormat", "OldGuids", "TreatTinyAsBoolean", "AllowZeroDateTime",
            "ConvertZeroDateTime", "IgnoreCommandTransaction", "IgnorePrepare",
            "ForceSynchronous", "NoBackslashEscapes", "Pipelining",
            "InteractiveSession", "UseXaTransactions", "UseAffectedRows",
            "UseCompression", "LoadBalance", "ServerRedirectionMode",
            "ConnectionReset", "ConnectionIdleTimeout", "DnsCheckInterval",
        };


        private static readonly HashSet<string> SecuritySensitiveKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "PersistSecurityInfo",
            "Encrypt",
            "SslMode"
            // أضف أي كلمات مفتاحية أخرى حساسة هنا
        };

        public string BuildConnectionString(MySqlOptions o)
        {

            return BuildBuilder(o).ConnectionString;

        }


        public MySqlConnectionStringBuilder BuildBuilder(MySqlOptions o)
        {

            ArgumentNullException.ThrowIfNull(o);

            var builder = new MySqlConnectionStringBuilder
            {
                Server = o.Server,
                Port = o.Port,
                Database = o.Database,
                ConnectionTimeout = o.ConnectionTimeout,
                DefaultCommandTimeout = o.DefaultCommandTimeout,
                CancellationTimeout = o.CancellationTimeout,
                Pooling = o.Pooling,
                MinimumPoolSize = o.MinPoolSize,
                MaximumPoolSize = o.MaxPoolSize,
                ConnectionLifeTime = o.ConnectionLifeTime,
                ConnectionIdleTimeout = o.ConnectionIdleTimeout,
                ConnectionReset = o.ConnectionReset,
                SslMode = o.SslMode,
                PersistSecurityInfo = o.PersistSecurityInfo,
                AllowPublicKeyRetrieval = o.AllowPublicKeyRetrieval,
                ConnectionProtocol = o.ConnectionProtocol,
                UseCompression = o.UseCompression,
                UseAffectedRows = o.UseAffectedRows,
                OldGuids = o.OldGuids,
                GuidFormat = o.GuidFormat,
                TreatTinyAsBoolean = o.TreatTinyAsBoolean,
                AllowZeroDateTime = o.AllowZeroDateTime,
                ConvertZeroDateTime = o.ConvertZeroDateTime,
                AllowUserVariables = o.AllowUserVariables,
                InteractiveSession = o.InteractiveSession,
                AutoEnlist = o.AutoEnlist,
                IgnoreCommandTransaction = o.IgnoreCommandTransaction,
                IgnorePrepare = o.IgnorePrepare,
                ForceSynchronous = o.ForceSynchronous,
                NoBackslashEscapes = o.NoBackslashEscapes,
                Pipelining = o.Pipelining,
                LoadBalance = o.LoadBalance,
                ServerRedirectionMode = o.ServerRedirectionMode,
                DateTimeKind = o.DateTimeKind,
                DnsCheckInterval = o.DnsCheckInterval,
                Keepalive = o.Keepalive,
                AllowLoadLocalInfile = o.AllowLoadLocalInfile,
                UseXaTransactions = o.UseXaTransactions,
            };


            if (!string.IsNullOrWhiteSpace(o.UserID))
                builder.UserID = o.UserID;

            if (!string.IsNullOrWhiteSpace(o.Password))
                builder.Password = o.Password;

            if (!string.IsNullOrWhiteSpace(o.CertificateFile))
                builder.CertificateFile = o.CertificateFile;

            if (!string.IsNullOrWhiteSpace(o.CertificatePassword))
                builder.CertificatePassword = o.CertificatePassword;

            if (!string.IsNullOrWhiteSpace(o.SslCa))
                builder.SslCa = o.SslCa;

            if (!string.IsNullOrWhiteSpace(o.SslCert))
                builder.SslCert = o.SslCert;

            if (!string.IsNullOrWhiteSpace(o.SslKey))
                builder.SslKey = o.SslKey;

            if (!string.IsNullOrWhiteSpace(o.PipeName))
                builder.PipeName = o.PipeName;

            if (!string.IsNullOrWhiteSpace(o.ServerRsaPublicKeyFile))
                builder.ServerRsaPublicKeyFile = o.ServerRsaPublicKeyFile;

            if (!string.IsNullOrWhiteSpace(o.ServerSPN))
                builder.ServerSPN = o.ServerSPN;

            if (!string.IsNullOrWhiteSpace(o.ApplicationName))
                builder.ApplicationName = o.ApplicationName;

            if (!string.IsNullOrWhiteSpace(o.CharacterSet))
                builder.CharacterSet = o.CharacterSet;

            if (!string.IsNullOrWhiteSpace(o.CertificateThumbprint))
                builder.CertificateThumbprint = o.CertificateThumbprint;

            if (!string.IsNullOrWhiteSpace(o.TlsCipherSuites))
                builder.TlsCipherSuites = o.TlsCipherSuites;

            if (!string.IsNullOrWhiteSpace(o.TlsVersion))
                builder.TlsVersion = o.TlsVersion;
            
            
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