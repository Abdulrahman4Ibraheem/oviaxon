using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Persistence
{

    internal static class ConnectionStringProviderGuard
    {
        // لكل محرك: مجموعة الكلمات المفتاحية التي تنتمي لمزودين آخرين فقط
        // (لا تنتمي للمحرك المتوقع). تُبنى مرة واحدة عند تحميل النوع.
        private static readonly IReadOnlyDictionary<DatabaseEngine, HashSet<string>> ForeignKeywords
            = BuildForeignKeywordSets();

        private static IReadOnlyDictionary<DatabaseEngine, HashSet<string>> BuildForeignKeywordSets()
        {
            // كل مصنع يعلن كلماته الحصرية فقط (وليس كل كلماته)
            var exclusiveKeywords = new Dictionary<DatabaseEngine, string[]>
            {
                [DatabaseEngine.SqlServer] = SqlServerConnectionStringBuilderFactory.ExclusiveKeywords,
                [DatabaseEngine.PostgreSql] = PostgreSqlConnectionStringBuilderFactory.ExclusiveKeywords,
                [DatabaseEngine.Oracle] = OracleConnectionStringBuilderFactory.ExclusiveKeywords,
                [DatabaseEngine.MySql] = MySqlConnectionStringBuilderFactory.ExclusiveKeywords,
                [DatabaseEngine.Sqlite] = SqliteConnectionStringBuilderFactory.ExclusiveKeywords,
            };

            var result = new Dictionary<DatabaseEngine, HashSet<string>>();

            foreach (var (engine, ownKeywords) in exclusiveKeywords)
            {
                var ownSet = new HashSet<string>(ownKeywords, StringComparer.OrdinalIgnoreCase);
                var foreign = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var (otherEngine, otherKeywords) in exclusiveKeywords)
                {
                    if (otherEngine == engine) 
                        continue;
                    foreach (var kw in otherKeywords)
                    {
                        if (!ownSet.Contains(kw))
                            foreign.Add(kw);
                    }
                }

                result[engine] = foreign;
            }

            return result;
        }

        /// <summary>
        /// يتحقق أن سلسلة الاتصال لا تحتوي على أي كلمة مفتاحية حصرية لمزود آخر.
        /// التعقيد: O(n + m) حيث n طول السلسلة، m عدد المفاتيح (ثابت صغير ~10).
        /// </summary>
        public static string EnsureProviderMatch(string connectionString, DatabaseEngine expectedEngine)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            if (!ForeignKeywords.TryGetValue(expectedEngine, out var foreignSet))
                throw new NotSupportedException($"Database engine '{expectedEngine}' is not supported.");

            // تحليل السلسلة مرة واحدة — O(n)
            DbConnectionStringBuilder parsed;
            try
            {
                parsed = new DbConnectionStringBuilder(useOdbcRules: false)
                {
                    ConnectionString = connectionString
                };
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException(
                    $"Malformed connection string for '{expectedEngine}': {ex.Message}", ex);
            }

            // فحص المفاتيح فقط (وليس القيم) — O(m) مع O(1) hash lookup لكل مفتاح
            foreach (string key in parsed.Keys)
            {
                if (foreignSet.Contains(key))
                {
                    throw new InvalidOperationException(
                        $"Provider mismatch: requested '{expectedEngine}', " +
                        $"but connection string contains keyword '{key}', " +
                        $"which belongs exclusively to a different provider.");
                }
            }

            return connectionString;
        }
    
    }

}
