
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed record SecretBatchReadOptions
    {
        /// <summary>Requested parallelism, 1..64 (further capped by the manager's own limits).</summary>
        public int MaxDegreeOfParallelism { get; init; } = 8;

        /// <summary>When true the first failure cancels the rest and is thrown. Default: collect per-item errors.</summary>
        public bool FailFast { get; init; }

    }


}
