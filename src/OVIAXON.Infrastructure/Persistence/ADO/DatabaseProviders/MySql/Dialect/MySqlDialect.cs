
namespace OVIAXON.Infrastructure.Persistence.ADO
{
    
    public sealed class MySqlDialect : ISqlDialect
    {
        public DatabaseEngine Engine => DatabaseEngine.MySql;
        public string Name => "MySQL";
        public string GetParameterName(string name)
            => "@" + name.TrimStart('@');

    }
}
