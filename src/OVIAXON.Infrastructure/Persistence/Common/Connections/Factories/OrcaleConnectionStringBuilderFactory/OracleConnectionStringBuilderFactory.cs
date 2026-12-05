namespace OVIAXON.Infrastructure.Persistence
{
    internal sealed class OracleConnectionStringBuilderFactory : IConnectionStringBuilderFactory<OracleOptions, OracleConnectionStringBuilder>
    {
        public static readonly string[] ModeledKeywords =
        {
            "ConnectionLifeTime", "ConnectionTimeout", "ContextConnection", "DataSource", "DBAPrivilege",
            "DecrPoolSize", "Enlist", "HAEvents", "IncrPoolSize", "LoadBalancing", "MaxPoolSize",
            "MetadataPooling", "MinPoolSize", "PasswordSecretReference", "PersistSecurityInfo", "Pooling", "ProxyPassword",
            "ProxyUserId", "SelfTuning", "StatementCachePurge", "StatementCacheSize", "TnsAdmin",
            "TokenAuthentication", "TokenLocation", "UserID", "ValidateConnection", "WalletLocation", "WalletPassword",
        };

        public static readonly string[] ExclusiveKeywords =
        {
            "DataSource", "DBAPrivilege", "WalletLocation", "TnsAdmin",
            "WalletPassword", "ProxyUserId", "ProxyPassword",
            "StatementCacheSize", "StatementCachePurge", "SelfTuning",
            "MetadataPooling", "HAEvents", "LoadBalancing",
            "IncrPoolSize", "DecrPoolSize", "ValidateConnection",
            "TokenAuthentication", "TokenLocation",
        };

        // 1. تعريف قائمة الكلمات المفتاحية الحساسة كـ HashSet ثابت (Static) لضمان البحث الفوري O(1)
        //    استخدام StringComparer.OrdinalIgnoreCase يغنينا عن ToLower() ويوفر أداءً أعلى.
        private static readonly HashSet<string> SecuritySensitiveKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "PersistSecurityInfo",
            "Encrypt",
            "SslMode"
            // أضف أي كلمات مفتاحية أخرى حساسة هنا
        };

        public string BuildConnectionString(OracleOptions o)
        {
            return BuildBuilder(o).ConnectionString;
        }


        public OracleConnectionStringBuilder BuildBuilder(OracleOptions o)
        {

            ArgumentNullException.ThrowIfNull(o);

            var builder = new OracleConnectionStringBuilder
            {
                DataSource = o.DataSource,
                Pooling = o.Pooling,
                MinPoolSize = o.MinPoolSize,
                MaxPoolSize = o.MaxPoolSize,
                IncrPoolSize = o.IncrPoolSize,
                DecrPoolSize = o.DecrPoolSize,
                ConnectionLifeTime = o.ConnectionLifetimeSeconds,
                ConnectionTimeout = o.ConnectionTimeoutSeconds,
                ValidateConnection = o.ValidateConnection,
                HAEvents = o.HaEvents,
                LoadBalancing = o.LoadBalancing,
                StatementCacheSize = o.StatementCacheSize,
                StatementCachePurge = o.StatementCachePurge,
                SelfTuning = o.SelfTuning,
                MetadataPooling = o.MetadataPooling,
                Enlist = o.Enlist,
                PersistSecurityInfo = o.PersistSecurityInfo,
                ContextConnection = o.ContextConnection,
            };

            if (o.DbaPrivilege != OracleDbaPrivilege.None)
                builder.DBAPrivilege = o.DbaPrivilege.ToString().ToUpperInvariant();

            if (!string.IsNullOrWhiteSpace(o.UserID))
                builder.UserID = o.UserID;

            if (!string.IsNullOrWhiteSpace(o.Password))
                builder.Password = o.Password;

            if (!string.IsNullOrWhiteSpace(o.ProxyUserId))
                builder.ProxyUserId = o.ProxyUserId;

            if (!string.IsNullOrWhiteSpace(o.ProxyPassword))
                builder.ProxyPassword = o.ProxyPassword;

            if (!string.IsNullOrWhiteSpace(o.WalletLocation))
                builder.WalletLocation = o.WalletLocation;

            if (!string.IsNullOrWhiteSpace(o.TnsAdmin))
                builder.TnsAdmin = o.TnsAdmin;

            if (!string.IsNullOrWhiteSpace(o.WalletPassword))
                builder.WalletPassword = o.WalletPassword;

            if (o.TokenAuthentication != OracleTokenAuth.Disabled)  // ufgjhkhbu
                builder.TokenAuthentication = o.TokenAuthentication;

            if (!string.IsNullOrWhiteSpace(o.TokenLocation))
                builder.TokenLocation = o.TokenLocation;
            
            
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