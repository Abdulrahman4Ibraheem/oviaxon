
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed record SecretContainerCreateRequest
    {
        public required string Name { get; init; }
        public string? Description { get; init; }
        public string? ContentType { get; init; }
        public DateTimeOffset? ExpiresAt { get; init; }
        public IReadOnlyDictionary<string, string> Tags { get; init; } = new Dictionary<string, string>();

    }


}
