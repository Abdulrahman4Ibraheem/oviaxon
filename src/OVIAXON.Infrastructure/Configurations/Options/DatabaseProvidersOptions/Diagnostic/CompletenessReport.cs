
namespace OVIAXON.Infrastructure.Configurations.Options.Database
{

    internal sealed record CompletenessReport(
            System.Type BuilderType,
            ReadOnlyCollection<string> AllBuilderProperties,
            ReadOnlyCollection<string> ModeledProperties,
            ReadOnlyCollection<string> UnmappedProperties)
    {
        public bool IsComplete => UnmappedProperties.Count == 0;
    }

}