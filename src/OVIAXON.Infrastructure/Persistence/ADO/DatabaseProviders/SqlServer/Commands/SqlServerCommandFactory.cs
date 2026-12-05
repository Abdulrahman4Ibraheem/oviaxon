namespace OVIAXON.Infrastructure.Persistence.ADO
{
    internal class SqlServerCommandFactory : IDbCommandFactory
    {
        public IDbCommand CreateCommand(
            string commandText,
            DbConnection connection,
            IEnumerable parameters,
            CommandType commandType = CommandType.Text)
        {
            var command = connection.CreateCommand();
            command.CommandText = commandText;
            command.CommandType = commandType;
            return command;
        }
    }
}