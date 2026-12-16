using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public sealed record SecretVersionCreateOptions
    {

        /// <summary>
        /// 
        /// </summary>
        public string? IdempotencyToken { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public IReadOnlyDictionary<string, string>? Metadata { get; init; }

    }

}
