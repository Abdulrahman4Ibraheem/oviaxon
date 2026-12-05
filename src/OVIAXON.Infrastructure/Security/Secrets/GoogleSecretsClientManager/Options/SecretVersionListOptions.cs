
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed record SecretVersionListOptions
    {
        public int? PageSize { get; init; }
        public string? Filter { get; init; }
        /// <summary>Convenience server-side filter. Cannot be combined with <see cref="Filter"/>.</summary>
        public SecretVersionState? State { get; init; }
        public int? MaxItems { get; init; }
    }


}
