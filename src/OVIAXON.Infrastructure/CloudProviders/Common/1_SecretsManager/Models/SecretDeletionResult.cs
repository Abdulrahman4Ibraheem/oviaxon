
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed record SecretDeletionResult
    {
        public required SecretId SecretId { get; init; }
        public required SecretDeletionMode Mode { get; init; }
        public required SecretDeletionOutcome Outcome { get; init; }
        public DateTimeOffset CompletedAt { get; init; } = DateTimeOffset.UtcNow;
    }


}
