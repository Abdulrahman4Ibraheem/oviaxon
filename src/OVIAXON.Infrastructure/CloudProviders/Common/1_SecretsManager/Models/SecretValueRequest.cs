
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed record SecretValueRequest(
    SecretId SecretId,
    SecretVersionSelector? Selector = null);


}
