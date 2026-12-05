namespace OVIAXON.Infrastructure.Persistence.ADO
{

    public sealed class SqliteDialect : ISqlDialect
    {
        public DatabaseEngine Engine => DatabaseEngine.Sqlite;
        public string Name => "Sqlite";
        public string GetParameterName(string name)
            => "@" + name.TrimStart('@', ':', '$');

    }


}