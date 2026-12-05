using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public sealed record SecretCreateRequest
    {
        public required string Name { get; init; }

        public required ReadOnlyMemory<byte> InitialValue { get; init; }

        public string? Description { get; init; }

        public string? ContentType { get; init; }

        public IReadOnlyDictionary<string, string> Tags { get; init; }
            = new Dictionary<string, string>();
    }

}
