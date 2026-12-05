
namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal sealed class GoogleAccessTokenOptions : OptionsNodeBase
    {
        public const string SectionName = GoogleConfigurationPaths.AccessToken;

        public override string SectionKeyName => "AccessTokenOptions";

        public SecretReferenceOptions TokenSecretReference { get; set; } = new();
        public DateTimeOffset? ExpiresAt { get; set; }
        public bool RequireExplicitReference { get; set; } = true;
        protected override void InitializeChildren(string fullSectionName)
        {
            TokenSecretReference.Initialize($"{fullSectionName}:{nameof(TokenSecretReference)}");
        }
    }

}
