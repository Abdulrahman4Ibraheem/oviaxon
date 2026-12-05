namespace OVIAXON.Infrastructure.Persistence
{
    internal sealed class SqliteConnectionStringBuilderFactory : IConnectionStringBuilderFactory<SqliteOptions, SqliteConnectionStringBuilder>
    {
        public static readonly string[] ModeledKeywords =
        {
            "CachingOptions", "DataSource", "DefaultTimeout", "ForeignKeys", "Mode", "PasswordSecretReference", "Pooling", "RecursiveTriggers", "Vfs",
        };

        public static readonly string[] ExclusiveKeywords =
        {
            "Data Source", "Mode", "Cache", "Password", "Foreign Keys",
            "Recursive Triggers", "Default Timeout", "Pooling", "Vfs",
        };

        private static readonly HashSet<string> SecuritySensitiveKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "PersistSecurityInfo",
            "Encrypt",
            "SslMode"
            // أضف أي كلمات مفتاحية أخرى حساسة هنا
        };

        public string BuildConnectionString(SqliteOptions o)
        {

            return BuildBuilder(o).ConnectionString;

        }


        public SqliteConnectionStringBuilder BuildBuilder(SqliteOptions o)
        {

            ArgumentNullException.ThrowIfNull(o);

            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = o.EffectiveDataSource,
                Mode = o.Mode,
                Cache = o.Cache,
                ForeignKeys = o.ForeignKeys,
                RecursiveTriggers = o.RecursiveTriggers,
                DefaultTimeout = o.DefaultTimeoutSeconds,
                Pooling = o.Pooling,
            };

            if (!string.IsNullOrWhiteSpace(o.Password))
                builder.Password = o.Password;

            if (!string.IsNullOrWhiteSpace(o.Vfs))
                builder.Vfs = o.Vfs;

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