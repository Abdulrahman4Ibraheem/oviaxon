
namespace OVIAXON.Infrastructure.Persistence.ADO
{ 
    internal interface IDbCommandFactory
    {
        IDbCommand CreateCommand(
            string commandText, 
            DbConnection connection, 
            IEnumerable parameters,
            CommandType commandType = CommandType.Text);

    }
}
