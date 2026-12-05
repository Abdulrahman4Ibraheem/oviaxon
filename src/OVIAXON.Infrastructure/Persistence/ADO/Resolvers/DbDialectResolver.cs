
namespace OVIAXON.Infrastructure.Persistence.ADO
{
    public static class DbDialectResolver
    {

        private static readonly ISqlDialect SqlServer = new SqlServerDialect();
        private static readonly ISqlDialect Oracle = new OracleDialect();
        private static readonly ISqlDialect PostgreSql = new PostgreSqlDialect();
        private static readonly ISqlDialect MySql = new MySqlDialect();
        private static readonly ISqlDialect Sqlite = new SqliteDialect();

        public static ISqlDialect GetDialect(DatabaseEngine engine)
            => engine switch
            {
                DatabaseEngine.SqlServer => SqlServer,
                DatabaseEngine.Oracle => Oracle,
                DatabaseEngine.PostgreSql => PostgreSql,
                DatabaseEngine.MySql => MySql,
                DatabaseEngine.Sqlite => Sqlite,
                _ => throw new NotSupportedException($"Unsupported database engine: {engine}")
            };

        public static ISqlDialect GetDialect(DbConnection connection)
        {
            if (connection is null)
                throw new ArgumentNullException(nameof(connection));

            return connection switch
            {
                SqlConnection => SqlServer,
                OracleConnection => Oracle,
                NpgsqlConnection => PostgreSql,
                MySqlConnection => MySql,
                SqliteConnection => Sqlite,
                _ => throw new NotSupportedException(
                    $"Cannot resolve dialect for connection type: {connection.GetType().FullName}")
            };

        }

    }

}
