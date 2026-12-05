using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public sealed record SecretVersionCreateOptions
    {
        public string? IdempotencyToken { get; init; }

        public IReadOnlyDictionary<string, string>? Metadata { get; init; }

    }

}
