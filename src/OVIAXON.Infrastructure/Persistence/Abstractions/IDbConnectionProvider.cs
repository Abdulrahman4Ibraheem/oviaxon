using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Persistence
{
    
    internal interface IDbConnectionProvider
    {
        DatabaseEngine Engine { get; }

        Task<DbConnection> CreateAndOpenConnectionAsync(
            DatabaseOptions options,
            CancellationToken cancellationToken = default);

    }

}
