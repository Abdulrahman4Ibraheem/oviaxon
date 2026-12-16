
namespace OVIAXON.Infrastructure.Cloud.Amazon
{

    internal class AwsCertificatesManagerClientConfigurationException : Exception
    {
        public AwsCertificatesManagerClientConfigurationException(string message) : base(message)
        {

        }
        public AwsCertificatesManagerClientConfigurationException(string message, Exception innerException) : base(message, innerException)
        {

        }
    }

}