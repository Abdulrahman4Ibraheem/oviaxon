
namespace OVIAXON.Infrastructure.Persistence
{
    /*internal interface IConnectionStringBuilderFactory<in TOptions> where TOptions : class
    {
        string BuildConnectionString(TOptions options);

        object BuildBuilder(TOptions options);
    }*/


    internal interface IConnectionStringBuilderFactory<in TOptions, out TBuilder> where TOptions : class where TBuilder : class
    {
        string BuildConnectionString(TOptions options);

        TBuilder BuildBuilder(TOptions options);
    }


}
