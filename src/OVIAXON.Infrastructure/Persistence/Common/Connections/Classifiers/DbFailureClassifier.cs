
namespace OVIAXON.Infrastructure.Persistence
{

    
    /// <summary>
    /// Classifies failures raised while OPENING a connection. Opening is idempotent, so retrying it is safe
    /// (unlike retrying commands). Authentication failures are deliberately NOT transient.
    /// </summary>
    internal static class DbFailureClassifier
    {
        // Azure SQL / SQL Server transient numbers relevant to connection establishment (-2 = timeout).
        private static readonly HashSet<int> SqlServerTransient =
            [-2, 20, 64, 233, 997, 10053, 10054, 10060, 10928, 10929, 40197, 40501, 40613, 49918, 49919, 49920];

        // 1040 too many connections, 1042 unable to connect, 1053 shutdown in progress,
        // 2002/2003 can't connect, 2006 server gone away, 2013 lost connection.
        private static readonly HashSet<int> MySqlTransient = [1040, 1042, 1053, 2002, 2003, 2006, 2013];

        // 12170 connect timeout, 12537/12541/12545 listener/connection problems, 3113/3114 lost connection, 1033 starting up.
        private static readonly HashSet<int> OracleTransient = [1033, 3113, 3114, 12170, 12537, 12541, 12545];

        // 53300 too_many_connections, 57P01 admin_shutdown, 57P02 crash_shutdown, 57P03 cannot_connect_now.
        private static readonly HashSet<string> PostgresTransient = ["53300", "57P01", "57P02", "57P03"];

        public static bool IsTransient(Exception exception)
        {
            // Polly's own attempt timeout surfaces as TimeoutRejectedException (NOT TimeoutException).
            if (exception is TimeoutRejectedException or TimeoutException)
                return true;

            // The caller cancelled: never retry.
            if (exception is OperationCanceledException)
                return false;

            for (Exception? e = exception; e is not null; e = e.InnerException)
            {
                switch (e)
                {
                    case DbException { IsTransient: true }:
                        return true;
                    case SqlException sql when SqlServerTransient.Contains(sql.Number):
                        return true;
                    case PostgresException pg when PostgresTransient.Contains(pg.SqlState):
                        return true;
                    case MySqlException my when MySqlTransient.Contains(my.Number):
                        return true;
                    case OracleException ora when OracleTransient.Contains(ora.Number):
                        return true;
                    case SqliteException { SqliteErrorCode: 5 or 6 }: // BUSY / LOCKED
                        return true;
                    case SocketException:
                        return true;
                    case IOException when e is not (FileNotFoundException or DirectoryNotFoundException):
                        return true;
                }
            }

            return false;
        }

        /// <summary>True when the server rejected the credentials (typically after a password rotation).</summary>
        public static bool IsAuthenticationFailure(Exception exception)
        {
            for (Exception? e = exception; e is not null; e = e.InnerException)
            {
                switch (e)
                {
                    case SqlException { Number: 18456 }:                       // Login failed
                    
                    case PostgresException { SqlState: "28P01" or "28000" }:   // invalid_password / invalid_authorization
                    
                    case MySqlException { Number: 1045 }:                      // Access denied
                   
                    case OracleException { Number: 1017 }:                     // ORA-01017
                        return true;
                }
            }

            return false;
        }

    }

}
