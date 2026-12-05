namespace OVIAXON.Infrastructure.Persistence
{
    internal interface IDbTransactionFactory
    {
        IDbTransaction CreateTransaction(DbConnection connection, DatabaseEngine? provider = null);
    }
}