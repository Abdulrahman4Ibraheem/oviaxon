namespace OVIAXON.Infrastructure.Persistence.ADO
{

    public sealed class SqlServerDialect : ISqlDialect
    {
        public DatabaseEngine Engine => DatabaseEngine.SqlServer;
        public string Name => "SqlServerOptions";
        public string GetParameterName(string name)
            => "@" + name.TrimStart('@');

    }


}