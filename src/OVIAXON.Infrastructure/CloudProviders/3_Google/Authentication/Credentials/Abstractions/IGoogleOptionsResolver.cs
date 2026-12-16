
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal interface IGoogleOptionsResolver
    {
        GoogleCredentialFileSecurityOptions ResolveFileSecurity(
            GoogleCloudOptions root,
            GoogleCredentialFileSecurityOptions? serviceLevel);

    }


}
