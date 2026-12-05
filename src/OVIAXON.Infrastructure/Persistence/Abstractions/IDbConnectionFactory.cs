
namespace OVIAXON.Infrastructure.Persistence
{
    public interface IDbConnectionFactory
    {

        DatabaseEngine Engine { get; }

        Task<string> GetConnectionStringAsync(
            DatabaseEngine? engine = null,
            CancellationToken cancellationToken = default);


        Task<DbConnection> CreateAndOpenConnectionAsync(
            DatabaseEngine? engine,
            CancellationToken cancellationToken = default);

    }

}
