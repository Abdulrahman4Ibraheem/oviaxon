namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class SecretReferenceOptions : OptionsNodeBase
    {
        public const string SectionName = "PasswordSecretReference";
        /// <summary>
        /// Logical reference understood by ISecretResolver.
        /// Example: "azure://kv/prod/app/client-secret" or an internal URI.
        /// This is NOT the secret va
        /// lue.
        /// </summary>
        public override string SectionKeyName => "SecretReferenceOptions";

        public string? Reference { get; init; }

        /// <summary>هل هذا المرجع إلزامي عند اختيار طريقة المصادقة التي تستخدمه.</summary>
        public bool Required { get; init; } = true;

        /// <summary>Optional immutable/versioned secret identifier.</summary>
        public string? Version { get; init; }

        public string? Description { get; init; }

        public bool Equals(SecretReferenceOptions? other) =>
            other is not null &&
            string.Equals(Reference, other.Reference, StringComparison.Ordinal) &&
            string.Equals(Version, other.Version, StringComparison.Ordinal);

    }

}