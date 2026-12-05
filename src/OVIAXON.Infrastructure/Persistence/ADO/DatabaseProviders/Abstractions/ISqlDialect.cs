
namespace OVIAXON.Infrastructure.Persistence.ADO
{
    public interface ISqlDialect
    {
        DatabaseEngine Engine { get; }
        string Name { get; }

        string GetParameterName(string name);

    }

}
