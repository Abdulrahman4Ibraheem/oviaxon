
namespace OVIAXON.Infrastructure.Configurations.Options.Database.SqliteOptions
{
    internal enum SqliteJournalMode
    {
        Delete = 5,
        Truncate = 1,
        Persist = 2,
        Memory = 3,
        Wal = 4,
        Off = 0
    }
}
