#nullable enable

using Microsoft.Extensions.Configuration;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal sealed class GoogleSecretAccessOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SecretAccessOptions";

        public SecretReferenceOptions? SecretReference { get; set; }
        public bool Optional { get; set; }
        protected override void InitializeChildren(string fullSectionName)
        {
            SecretReference?.Initialize($"{fullSectionName}:{nameof(SecretReference)}");
        }
    }

}
