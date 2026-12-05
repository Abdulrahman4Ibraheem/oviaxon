using OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions;
using OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions;
using OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal sealed class CloudOptions
    {
        public const string SectionName = "Cloud";
        public AwsCloudOptions AWS { get; init; } = new();
        public AzureCloudOptions Azure { get; init; } = new();
        public GoogleCloudOptions Google { get; init; } = new();
    }

}