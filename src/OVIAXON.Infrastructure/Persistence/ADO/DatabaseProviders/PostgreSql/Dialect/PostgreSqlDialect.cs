
namespace OVIAXON.Infrastructure.Persistence.ADO
{
    public sealed class PostgreSqlDialect : ISqlDialect
    {
        public DatabaseEngine Engine => DatabaseEngine.PostgreSql;
        public string Name => "PostgreSQL";
        public string GetParameterName(string name)
            => "@" + name.TrimStart('@', ':', '$');


    }

}
