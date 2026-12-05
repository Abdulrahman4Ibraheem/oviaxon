
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed record SecretListOptions
    {
        /// <summary>"projects/{p}" or "projects/{p}/locations/{l}". Null = configured defaults.</summary>
        public string? Parent { get; init; }
        public int? PageSize { get; init; }
        /// <summary>Provider filter expression. Passed through verbatim: never build it from untrusted input.</summary>
        public string? Filter { get; init; }
        /// <summary>Hard cap on items yielded (defensive upper bound).</summary>
        public int? MaxItems { get; init; }
    }


}
