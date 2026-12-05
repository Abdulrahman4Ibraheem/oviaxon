
namespace OVIAXON.Infrastructure.Persistence.ADO
{
    public sealed class OracleDialect : ISqlDialect
    {
        public DatabaseEngine Engine => DatabaseEngine.Oracle;
        public string Name => "Oracle";
        public string GetParameterName(string name)
            => ":" + name.TrimStart(':');

    }

}
