namespace OVIAXON.Infrastructure.Persistence
{


    internal sealed class CommandTimeoutPolicy
    {


        public async Task TestDbConnectionFactory(CancellationToken cancellationToken = default)
        {

            DbConnectionFactory dbConnectionFactory = new DbConnectionFactory(,,,,,,,,,,,,,,,,,,,,,);

            var sqlServerConnection = await dbConnectionFactory.CreateAndOpenConnectionAsync(
                DatabaseEngine.SqlServer,
                cancellationToken);

            sqlServerConnection.


        }
    }





}