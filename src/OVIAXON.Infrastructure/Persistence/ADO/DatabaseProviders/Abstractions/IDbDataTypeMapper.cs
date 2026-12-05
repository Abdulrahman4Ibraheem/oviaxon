
namespace OVIAXON.Infrastructure.Persistence.ADO
{
    internal interface IDbDataTypeMapper<TDbEngineDataTypes>
    {
        System.Type MapToSystemDataType(TDbEngineDataTypes dbType);
        TDbEngineDataTypes MapToDbDataType(System.Type systemType);
    }

}
